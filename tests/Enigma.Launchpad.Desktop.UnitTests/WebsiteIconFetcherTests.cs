using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Enigma.Launchpad.Desktop.Services;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

public sealed class WebsiteIconFetcherTests
{
    private const string Site = "https://example.com/";

    private readonly StubHttpHandler _http = new();
    private readonly ManualTimeProvider _time = new();
    private readonly RecordingLogger<WebsiteIconFetcher> _logger = new();
    private readonly WebsiteIconFetcher _fetcher;

    public WebsiteIconFetcherTests() => _fetcher = new WebsiteIconFetcher(() => _http, _time, _logger);

    [Fact]
    public async Task TheBestLinkedIcon_IsDownloaded()
    {
        byte[] large = ImageBytes.Png(64);
        _http.Html(Site, """<link rel="icon" sizes="16x16" href="/16.png"><link rel="icon" sizes="64x64" href="/64.png">""");
        _http.Answer("https://example.com/16.png", ImageBytes.Png(16), "image/png");
        _http.Answer("https://example.com/64.png", large, "image/png");

        Assert.Equal(large, await FetchAsync());
        Assert.Equal([Site, "https://example.com/64.png"], RequestedAddresses());
    }

    [Fact]
    public async Task ALinkThatFails_GivesWayToTheNext_ThenToFaviconIco()
    {
        byte[] favicon = ImageBytes.Ico(1);
        _http.Html(Site, """<link rel="icon" href="/missing.png"><link rel="icon" href="/broken.png">""");
        _http.Answer("https://example.com/broken.png", Encoding.UTF8.GetBytes("<html>"), "image/png");
        _http.Answer("https://example.com/favicon.ico", favicon, "image/x-icon");

        Assert.Equal(favicon, await FetchAsync());
        Assert.Equal(
            [Site, "https://example.com/missing.png", "https://example.com/broken.png", "https://example.com/favicon.ico"],
            RequestedAddresses());
    }

    [Theory]
    [InlineData("<html><head><title>No icon</title></head></html>", "text/html", HttpStatusCode.OK)]
    [InlineData("{}", "application/json", HttpStatusCode.OK)]
    [InlineData("Not found", "text/html", HttpStatusCode.NotFound)]
    public async Task WithoutALink_FaviconIcoIsTried(string page, string mediaType, HttpStatusCode status)
    {
        byte[] favicon = ImageBytes.Ico(1);
        _http.Answer(Site, Encoding.UTF8.GetBytes(page), mediaType, status);
        _http.Answer("https://example.com/favicon.ico", favicon, "image/vnd.microsoft.icon");

        Assert.Equal(favicon, await FetchAsync());
    }

    [Fact]
    public async Task AnHtmlPageServedAsTheFavicon_IsNoIcon()
    {
        _http.Html(Site, "<html></html>");
        _http.Html("https://example.com/favicon.ico", "<html>Page not found</html>");

        Assert.Null(await FetchAsync());
        Assert.DoesNotContain(_logger.Entries, entry => entry.Level >= LogLevel.Warning);
    }

    [Fact]
    public async Task OnlyTheFirstThreeLinks_AreTried_BeforeFaviconIco()
    {
        _http.Html(Site, string.Concat(Enumerable.Range(1, 5).Select(index => $"""<link rel="icon" href="/{index}.png">""")));

        Assert.Null(await FetchAsync());
        Assert.Equal(
            [Site, "https://example.com/1.png", "https://example.com/2.png", "https://example.com/3.png", "https://example.com/favicon.ico"],
            RequestedAddresses());
    }

    [Fact]
    public async Task AnAnnouncedOversizedIcon_IsRefused()
    {
        _http.Html(Site, "<html></html>");
        _http.Answer("https://example.com/favicon.ico", ImageBytes.Ico(new byte[WebsiteIconFetcher.MaxIconBytes]), "image/x-icon");

        Assert.Null(await FetchAsync());
    }

    [Fact]
    public async Task AnUnannouncedOversizedIcon_IsRefused()
    {
        _http.Html(Site, "<html></html>");
        _http.Answer(
            "https://example.com/favicon.ico",
            _ => StubHttpHandler.UnannouncedResponse(ImageBytes.Ico(new byte[WebsiteIconFetcher.MaxIconBytes]), "image/x-icon"));

        Assert.Null(await FetchAsync());
    }

    [Fact]
    public async Task AnIconLinkedFarIntoALongPage_IsBeyondWhatIsRead()
    {
        string filler = new(' ', WebsiteIconFetcher.MaxPageBytes);
        _http.Html(Site, $"""<html>{filler}<link rel="icon" href="/late.png"></html>""");
        _http.Answer("https://example.com/late.png", ImageBytes.Png(1), "image/png");

        Assert.Null(await FetchAsync());
        Assert.DoesNotContain("https://example.com/late.png", RequestedAddresses());
    }

    [Fact]
    public async Task ASiteThatAnsweredEverything_WithoutAnIcon_HasNone()
    {
        _http.Html(Site, """<link rel="icon" href="/gone.png"><link rel="manifest" href="/gone.json">""");

        Assert.Equal(WebsiteIconAnswer.None, await AnswerAsync());
    }

    [Theory]
    [InlineData(Site)]
    [InlineData("https://example.com/icon.png")]
    [InlineData("https://example.com/site.json")]
    [InlineData("https://example.com/favicon.ico")]
    public async Task ASiteThatFailedAtAnyStep_MayHaveOne(string failing)
    {
        _http.Html(Site, """<link rel="icon" href="/icon.png"><link rel="manifest" href="/site.json">""");
        _http.Fail(failing, new HttpRequestException("Connection reset."));

        Assert.Equal(WebsiteIconAnswer.Unknown, await AnswerAsync());
    }

    [Theory]
    [InlineData(HttpStatusCode.ServiceUnavailable, false)]
    [InlineData(HttpStatusCode.InternalServerError, false)]
    [InlineData(HttpStatusCode.TooManyRequests, false)]
    [InlineData(HttpStatusCode.RequestTimeout, false)]
    [InlineData(HttpStatusCode.NotFound, true)]
    [InlineData(HttpStatusCode.Forbidden, true)]
    public async Task ASiteInTrouble_MayHaveOneLater(HttpStatusCode status, bool isSettled)
    {
        _http.Html(Site, "<html></html>");
        _http.Answer("https://example.com/favicon.ico", [], "text/plain", status);

        Assert.Equal(new WebsiteIconAnswer(null, isSettled), await AnswerAsync());
    }

    [Fact]
    public async Task AnIcon_SettlesTheAnswer_WhateverFailedBeforeIt()
    {
        byte[] favicon = ImageBytes.Ico(1);
        _http.Html(Site, """<link rel="icon" href="/icon.png">""");
        _http.Fail("https://example.com/icon.png", new HttpRequestException("Connection reset."));
        _http.Answer("https://example.com/favicon.ico", favicon, "image/x-icon");

        WebsiteIconAnswer answer = await AnswerAsync();

        Assert.Equal(favicon, answer.Icon);
        Assert.True(answer.IsSettled);
    }

    [Fact]
    public async Task AnUnreachableSite_IsAskedOnce()
    {
        _http.Fail(Site, new HttpRequestException("No such host is known."));

        Assert.Null(await FetchAsync());
        Assert.Equal([Site], RequestedAddresses());
        Assert.Equal(LogLevel.Debug, Assert.Single(_logger.Entries).Level);
    }

    [Fact]
    public async Task ASiteThatTimesOut_IsAskedOnce()
    {
        _http.Fail(Site, new TaskCanceledException("The request timed out."));

        Assert.Null(await FetchAsync());
        Assert.Equal([Site], RequestedAddresses());
    }

    [Fact]
    public async Task APageThatNeverEnds_IsGivenUpAtTheLimit()
    {
        TaskCompletionSource stalled = new(TaskCreationOptions.RunContinuationsAsynchronously);
        _http.Answer(Site, _ => StubHttpHandler.EndlessResponse(Encoding.UTF8.GetBytes("<html>"), "text/html", stalled));

        Task<byte[]?> fetch = FetchAsync();
        await stalled.Task;
        _time.Advance(WebsiteIconFetcher.RequestTimeout - TimeSpan.FromSeconds(1));
        Assert.False(fetch.IsCompleted);
        _time.Advance(TimeSpan.FromSeconds(1));

        Assert.Null(await fetch);
        Assert.Equal([Site], RequestedAddresses());
    }

    [Fact]
    public async Task AnIconThatNeverEnds_GivesWayToTheNext()
    {
        TaskCompletionSource stalled = new(TaskCreationOptions.RunContinuationsAsynchronously);
        byte[] favicon = ImageBytes.Ico(1);
        _http.Html(Site, """<link rel="icon" href="/slow.png">""");
        _http.Answer("https://example.com/slow.png", _ => StubHttpHandler.EndlessResponse(ImageBytes.Png(1), "image/png", stalled));
        _http.Answer("https://example.com/favicon.ico", favicon, "image/x-icon");

        Task<byte[]?> fetch = FetchAsync();
        await stalled.Task;
        _time.Advance(WebsiteIconFetcher.RequestTimeout);

        Assert.Equal(favicon, await fetch);
    }

    [Fact]
    public async Task TheCallersCancellation_WhileABodyIsRead_IsNotAnAnswer()
    {
        TaskCompletionSource stalled = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using CancellationTokenSource caller = new();
        _http.Answer(Site, _ => StubHttpHandler.EndlessResponse(Encoding.UTF8.GetBytes("<html>"), "text/html", stalled));

        Task<WebsiteIconAnswer> fetch = _fetcher.FetchAsync(new Uri(Site), caller.Token);
        await stalled.Task;
        await caller.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fetch);
    }

    [Fact]
    public async Task TheCallersCancellation_IsHonoured()
    {
        using CancellationTokenSource cancellation = new();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _fetcher.FetchAsync(new Uri(Site), cancellation.Token));
    }

    [Fact]
    public async Task LinksAndFaviconIco_ResolveAgainstWhereTheRedirectsEnded()
    {
        byte[] favicon = ImageBytes.Ico(1);
        _http.Answer("http://example.com/", request =>
        {
            // What the redirect handler leaves behind once it has followed the site to its new address.
            request.RequestUri = new Uri("https://www.example.com/");
            return StubHttpHandler.Response(Encoding.UTF8.GetBytes("<html></html>"), "text/html");
        });
        _http.Answer("https://www.example.com/favicon.ico", favicon, "image/x-icon");

        Assert.Equal(favicon, (await _fetcher.FetchAsync(new Uri("http://example.com/"), TestContext.Current.CancellationToken)).Icon);
        Assert.Equal("https://www.example.com/favicon.ico", RequestedAddresses().Last());
    }

    [Fact]
    public async Task AnIconDeclaredOnlyInTheManifest_IsDownloaded()
    {
        byte[] icon = ImageBytes.Png(192);
        _http.Html(Site, """<head><link rel="manifest" href="/site.webmanifest"></head>""");
        _http.Answer(
            "https://example.com/site.webmanifest",
            Encoding.UTF8.GetBytes("""{ "icons": [ { "src": "/icons/192.png", "sizes": "192x192", "type": "image/png" } ] }"""),
            "application/manifest+json");
        _http.Answer("https://example.com/icons/192.png", icon, "image/png");

        Assert.Equal(icon, await FetchAsync());
        Assert.Equal([Site, "https://example.com/site.webmanifest", "https://example.com/icons/192.png"], RequestedAddresses());
    }

    [Fact]
    public async Task AManifestThatCannotBeHad_LeavesFaviconIco()
    {
        byte[] favicon = ImageBytes.Ico(1);
        _http.Html(Site, """<link rel="manifest" href="/missing.webmanifest">""");
        _http.Answer("https://example.com/favicon.ico", favicon, "image/x-icon");

        Assert.Equal(favicon, await FetchAsync());
    }

    [Fact]
    public async Task AnOversizedManifest_IsNotRead()
    {
        string padding = new(' ', WebsiteIconFetcher.MaxManifestBytes);
        _http.Html(Site, """<link rel="manifest" href="/site.webmanifest">""");
        _http.Answer(
            "https://example.com/site.webmanifest",
            _ => StubHttpHandler.UnannouncedResponse(Encoding.UTF8.GetBytes($$"""{ "icons": [ { "src": "/big.png" } ] }{{padding}}"""), "application/json"));

        Assert.Null(await FetchAsync());
        Assert.DoesNotContain("https://example.com/big.png", RequestedAddresses());
    }

    [Fact]
    public async Task ASiteIsNeverAskedMoreThanItsPage_ItsManifest_ThreeIcons_AndFaviconIco()
    {
        _http.Html(Site, string.Concat(Enumerable.Range(1, 4).Select(index => $"""<link rel="icon" href="/{index}.png">""")) + """<link rel="manifest" href="/m.json">""");
        _http.Answer(
            "https://example.com/m.json",
            Encoding.UTF8.GetBytes("""{ "icons": [ { "src": "/m1.png", "sizes": "48x48" }, { "src": "/m2.png", "sizes": "96x96" } ] }"""),
            "application/json");

        Assert.Null(await FetchAsync());
        Assert.Equal(
            [Site, "https://example.com/m.json", "https://example.com/m1.png", "https://example.com/m2.png", "https://example.com/1.png", "https://example.com/favicon.ico"],
            RequestedAddresses());
    }

    [Fact]
    public async Task Requests_SayWhoIsAsking_AndWhatTheyWant()
    {
        _http.Html(Site, """<link rel="icon" href="/a.png">""");
        _http.Answer("https://example.com/a.png", ImageBytes.Png(1), "image/png");

        await FetchAsync();

        (Uri _, string pageAccept, string userAgent) = _http.Requests.First();
        (Uri _, string iconAccept, _) = _http.Requests.Last();
        Assert.Equal(WebsiteIconFetcher.PageAccept, pageAccept.Replace(" ", string.Empty, StringComparison.Ordinal));
        Assert.Equal("image/*", iconAccept);
        Assert.Equal($"Enigma.Launchpad/{WebsiteIconFetcher.ProductVersion}", userAgent);
    }

    [Fact]
    public void TheConnection_SendsNoCookie_AndGivesUpQuickly()
    {
        using SocketsHttpHandler handler = WebsiteIconFetcher.CreateHandler(new SiteConnections());

        Assert.False(handler.UseCookies);
        Assert.Null(handler.Credentials);
        Assert.Equal(5, handler.MaxAutomaticRedirections);
        Assert.Equal(TimeSpan.FromSeconds(5), handler.ConnectTimeout);
    }

    [Theory]
    [InlineData(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00 }, true)]
    [InlineData(new byte[] { 0x00, 0x00, 0x01, 0x00, 0x01 }, true)]
    [InlineData(new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 }, true)]
    [InlineData(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, true)]
    [InlineData(new byte[] { 0x52, 0x49, 0x46, 0x46, 0x00, 0x00, 0x00, 0x00, 0x57, 0x45, 0x42, 0x50 }, true)]
    [InlineData(new byte[] { 0x42, 0x4D, 0x00 }, true)]
    [InlineData(new byte[] { 0x52, 0x49, 0x46, 0x46, 0x00, 0x00, 0x00, 0x00, 0x57, 0x41, 0x56, 0x45 }, false)]
    [InlineData(new byte[] { 0x3C, 0x73, 0x76, 0x67 }, false)]
    [InlineData(new byte[] { 0x3C, 0x68, 0x74, 0x6D, 0x6C }, false)]
    [InlineData(new byte[0], false)]
    public void OnlyTheSignaturesOfDecodableImages_AreAccepted(byte[] bytes, bool expected)
        => Assert.Equal(expected, WebsiteIconFetcher.IsImage(bytes));

    private Task<WebsiteIconAnswer> AnswerAsync() => _fetcher.FetchAsync(new Uri(Site), TestContext.Current.CancellationToken);

    private async Task<byte[]?> FetchAsync() => (await AnswerAsync()).Icon;

    private string[] RequestedAddresses() => _http.Requests.Select(request => request.Address.AbsoluteUri).ToArray();
}
