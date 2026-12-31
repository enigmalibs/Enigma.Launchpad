using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Enigma.Launchpad.Desktop.Services;

/// <summary>
/// What asking a website for its icon brought.
/// </summary>
/// <param name="Icon">The icon file's bytes — PNG, ICO, GIF, JPEG, WebP or BMP — or <see langword="null"/>.</param>
/// <param name="IsSettled">Whether asking again soon would bring the same: <see langword="true"/> with an icon, or when
/// the site answered every question and has none; <see langword="false"/> when it could not be reached, or something went
/// wrong on the way.</param>
public sealed record WebsiteIconAnswer(byte[]? Icon, bool IsSettled)
{
    /// <summary>
    /// The answer of a site that could not be asked, or not to the end.
    /// </summary>
    public static readonly WebsiteIconAnswer Unknown = new(null, IsSettled: false);

    /// <summary>
    /// The answer of a site that has no icon.
    /// </summary>
    public static readonly WebsiteIconAnswer None = new(null, IsSettled: true);
}

/// <summary>
/// Downloads a website's icon. A seam of its own so the policy around it — which sites are asked, caching,
/// decoding — can be tested without the network.
/// </summary>
public interface IWebsiteIconFetcher
{
    /// <summary>
    /// Downloads the best icon a website offers.
    /// </summary>
    /// <param name="site">The site's root address (<c>https://host/</c>); nothing else of a shortcut is ever sent.</param>
    /// <param name="cancellationToken">Stops the download.</param>
    /// <returns>The icon, or whether the site has none or could not be asked.</returns>
    Task<WebsiteIconAnswer> FetchAsync(Uri site, CancellationToken cancellationToken = default);
}

/// <summary>
/// Default <see cref="IWebsiteIconFetcher"/>: asks the site itself, the way a browser finds a favicon.
/// </summary>
/// <remarks>
/// <para>
/// The site's home page is read for the icons it links, and for those of the web app manifest it links; failing
/// those, <c>/favicon.ico</c> is tried. The first candidate that is really an image wins: servers often answer a
/// missing icon with an HTML page and a success status, so the bytes' signature is checked rather than the declared
/// content type.
/// </para>
/// <para>
/// Every request is bounded — in time, its body included, in size, in redirects — and carries no cookie and no
/// credential. A site
/// that cannot be reached at all is not asked again for <c>/favicon.ico</c>.
/// </para>
/// <para>
/// Each fetch has connections of its own: a site on the internet cannot lead one to the user's network
/// (<see cref="SiteConnections"/>).
/// </para>
/// </remarks>
public sealed class WebsiteIconFetcher : IWebsiteIconFetcher
{
    /// <summary>
    /// How much of the home page is read; icon links sit in its head.
    /// </summary>
    internal const int MaxPageBytes = 256 * 1024;

    /// <summary>
    /// The largest icon file accepted.
    /// </summary>
    internal const int MaxIconBytes = 1024 * 1024;

    /// <summary>
    /// The largest web app manifest read; a real one is a few kilobytes.
    /// </summary>
    internal const int MaxManifestBytes = 64 * 1024;

    /// <summary>
    /// How many of the icons the page and its manifest declare are tried before <c>/favicon.ico</c>.
    /// </summary>
    internal const int MaxLinkedIcons = 3;

    /// <summary>
    /// What the home page is asked for: a page, as a browser asks for it, since some servers answer a bare
    /// <c>text/html</c> differently or not at all.
    /// </summary>
    internal const string PageAccept = "text/html,application/xhtml+xml;q=0.9,*/*;q=0.8";

    /// <summary>
    /// How long one request may take, from asking to the last byte read.
    /// </summary>
    internal static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(10);

    private readonly Func<HttpMessageHandler> _createHandler;
    private readonly TimeProvider _time;
    private readonly ILogger<WebsiteIconFetcher> _logger;

    /// <summary>
    /// Initialises a new instance over the network.
    /// </summary>
    /// <param name="time">The clock requests are timed with.</param>
    /// <param name="logger">Where failures are reported.</param>
    public WebsiteIconFetcher(TimeProvider time, ILogger<WebsiteIconFetcher> logger)
        : this(() => CreateHandler(new SiteConnections()), time, logger)
    {
    }

    /// <summary>
    /// Initialises a new instance over given handlers.
    /// </summary>
    /// <param name="createHandler">Creates what sends the requests of one fetch, which disposes it.</param>
    /// <param name="time">The clock requests are timed with.</param>
    /// <param name="logger">Where failures are reported.</param>
    internal WebsiteIconFetcher(Func<HttpMessageHandler> createHandler, TimeProvider time, ILogger<WebsiteIconFetcher> logger)
    {
        ArgumentNullException.ThrowIfNull(createHandler);
        ArgumentNullException.ThrowIfNull(time);
        ArgumentNullException.ThrowIfNull(logger);

        _createHandler = createHandler;
        _time = time;
        _logger = logger;
    }

    /// <summary>
    /// Gets the application's version, as the User-Agent names it.
    /// </summary>
    internal static string ProductVersion
        => typeof(WebsiteIconFetcher).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";

    /// <inheritdoc />
    public async Task<WebsiteIconAnswer> FetchAsync(Uri site, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(site);

        // The client's own limit stops counting once the headers are there; GetAsync times the body as well.
        using HttpClient http = new(_createHandler()) { Timeout = Timeout.InfiniteTimeSpan };
        http.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("Enigma.Launchpad", ProductVersion));

        List<(Uri Address, int Size)> declared = [];
        Uri? manifest = null;
        Uri page = site;
        bool isSettled;

        try
        {
            // Links and /favicon.ico resolve against where the redirects ended, not where they started.
            (page, byte[]? html, isSettled) = await GetAsync(http, site, PageAccept, MaxPageBytes, response => IsHtml(response.Content.Headers.ContentType), cancellationToken);

            if (html is not null)
            {
                string text = Encoding.UTF8.GetString(html, 0, Math.Min(html.Length, MaxPageBytes));
                declared.AddRange(FaviconLinks.FindLinked(text, page));
                manifest = FaviconLinks.FindManifest(text, page);
            }
        }
        catch (Exception exception) when (IsNetworkFailure(exception, cancellationToken))
        {
            _logger.LogDebug(exception, "The site {Site} could not be reached for its icon", site);
            return WebsiteIconAnswer.Unknown;
        }

        if (manifest is not null)
        {
            (IReadOnlyList<(Uri Address, int Size)> icons, bool isManifestSettled) = await ReadManifestIconsAsync(http, manifest, cancellationToken);
            declared.AddRange(icons);
            isSettled &= isManifestSettled;
        }

        List<Uri> candidates = [.. FaviconLinks.Rank(declared).Take(MaxLinkedIcons)];
        Uri favicon = new(page, "/favicon.ico");

        if (!candidates.Contains(favicon))
        {
            candidates.Add(favicon);
        }

        foreach (Uri candidate in candidates)
        {
            WebsiteIconAnswer answer = await TryDownloadIconAsync(http, candidate, cancellationToken);

            if (answer.Icon is not null)
            {
                return answer;
            }

            isSettled &= answer.IsSettled;
        }

        _logger.LogDebug("The site {Site} offers no icon that can be shown", site);
        return isSettled ? WebsiteIconAnswer.None : WebsiteIconAnswer.Unknown;
    }

    /// <summary>
    /// The connection settings icons are fetched with.
    /// </summary>
    /// <param name="connections">Opens the connections.</param>
    /// <returns>A handler sending no cookie, following few redirects, giving up quickly on a dead host.</returns>
    internal static SocketsHttpHandler CreateHandler(SiteConnections connections)
        => new()
        {
            UseCookies = false,
            AllowAutoRedirect = true,
            MaxAutomaticRedirections = 5,
            AutomaticDecompression = DecompressionMethods.All,
            ConnectTimeout = TimeSpan.FromSeconds(5),
            ConnectCallback = connections.ConnectAsync,
            Proxy = connections.Proxy,
        };

    /// <summary>
    /// Whether bytes start like an image file Avalonia can decode.
    /// </summary>
    /// <param name="bytes">The file's bytes.</param>
    /// <returns><see langword="true"/> for PNG, ICO, GIF, JPEG, WebP and BMP.</returns>
    internal static bool IsImage(ReadOnlySpan<byte> bytes)
        => bytes.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])
            || bytes.StartsWith((ReadOnlySpan<byte>)[0x00, 0x00, 0x01, 0x00])
            || bytes.StartsWith("GIF8"u8)
            || bytes.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF])
            || (bytes.StartsWith("RIFF"u8) && (bytes.Length >= 12) && bytes[8..12].SequenceEqual("WEBP"u8))
            || bytes.StartsWith("BM"u8);

    private static bool IsHtml(MediaTypeHeaderValue? contentType)
        => contentType?.MediaType is { } mediaType
            && (mediaType.Equals("text/html", StringComparison.OrdinalIgnoreCase)
                || mediaType.Equals("application/xhtml+xml", StringComparison.OrdinalIgnoreCase));

    // A timeout surfaces as a cancellation the caller did not ask for.
    private static bool IsNetworkFailure(Exception exception, CancellationToken cancellationToken)
        => exception is HttpRequestException or IOException
            || ((exception is OperationCanceledException) && !cancellationToken.IsCancellationRequested);

    // A server in trouble, or one asking for patience, may answer otherwise in a while.
    private static bool IsSettled(HttpStatusCode status)
        => (status < HttpStatusCode.InternalServerError) && (status is not (HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests));

    // Gets an address under one time limit, headers and body together. There is no body when the answer is an error or
    // one the caller does not want; a body longer than the limit is read just past it, for the caller to tell.
    private async Task<(Uri Address, byte[]? Body, bool IsSettled)> GetAsync(
        HttpClient http,
        Uri address,
        string accept,
        int limit,
        Predicate<HttpResponseMessage> wanted,
        CancellationToken cancellationToken)
    {
        using CancellationTokenSource timeout = new(RequestTimeout, _time);
        using CancellationTokenSource either = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);
        using HttpRequestMessage request = new(HttpMethod.Get, address);
        request.Headers.Accept.ParseAdd(accept);

        using HttpResponseMessage response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, either.Token);

        byte[]? body = response.IsSuccessStatusCode && wanted(response)
            ? await ReadUpToAsync(response.Content, limit, either.Token)
            : null;

        return (response.RequestMessage?.RequestUri ?? address, body, IsSettled(response.StatusCode));
    }

    // Reads until the end or just past a limit, so an oversized body is never held whole.
    private static async Task<byte[]> ReadUpToAsync(HttpContent content, int limit, CancellationToken cancellationToken)
    {
        await using Stream stream = await content.ReadAsStreamAsync(cancellationToken);
        using MemoryStream copy = new();
        byte[] chunk = new byte[16 * 1024];
        int read;

        while ((copy.Length <= limit) && ((read = await stream.ReadAsync(chunk, cancellationToken)) > 0))
        {
            copy.Write(chunk, 0, read);
        }

        return copy.ToArray();
    }

    // A manifest that cannot be had or read only means fewer candidates.
    private async Task<(IReadOnlyList<(Uri Address, int Size)> Icons, bool IsSettled)> ReadManifestIconsAsync(
        HttpClient http,
        Uri manifest,
        CancellationToken cancellationToken)
    {
        try
        {
            (Uri address, byte[]? json, bool isSettled) = await GetAsync(
                http,
                manifest,
                "application/manifest+json,application/json;q=0.9,*/*;q=0.8",
                MaxManifestBytes,
                response => !(response.Content.Headers.ContentLength > MaxManifestBytes),
                cancellationToken);

            return json is { Length: <= MaxManifestBytes }
                ? (FaviconLinks.ReadManifest(Encoding.UTF8.GetString(json), address), isSettled)
                : ([], isSettled);
        }
        catch (Exception exception) when (IsNetworkFailure(exception, cancellationToken))
        {
            _logger.LogDebug(exception, "The manifest {Address} could not be downloaded", manifest);
            return ([], false);
        }
    }

    private async Task<WebsiteIconAnswer> TryDownloadIconAsync(HttpClient http, Uri address, CancellationToken cancellationToken)
    {
        try
        {
            (_, byte[]? icon, bool isSettled) = await GetAsync(
                http,
                address,
                "image/*",
                MaxIconBytes,
                response => !(response.Content.Headers.ContentLength > MaxIconBytes),
                cancellationToken);

            return (icon is { Length: <= MaxIconBytes }) && IsImage(icon)
                ? new WebsiteIconAnswer(icon, IsSettled: true)
                : new WebsiteIconAnswer(null, isSettled);
        }
        catch (Exception exception) when (IsNetworkFailure(exception, cancellationToken))
        {
            _logger.LogDebug(exception, "The icon {Address} could not be downloaded", address);
            return WebsiteIconAnswer.Unknown;
        }
    }
}
