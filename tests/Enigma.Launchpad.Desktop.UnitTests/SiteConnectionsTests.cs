using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Enigma.Launchpad.Desktop.Services;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

/// <summary>
/// Whole fetches over the real HTTP handler, on a made-up network: names, addresses and what each host answers.
/// </summary>
public sealed class SiteConnectionsTests
{
    private static readonly byte[] Icon = ImageBytes.Png(1);

    private readonly Dictionary<string, string[]> _names = new()
    {
        ["site.test"] = ["203.0.113.10"],
        ["cdn.test"] = ["203.0.113.20"],
        ["router.test"] = ["192.168.1.1"],
        ["intranet.test"] = ["10.0.0.5"],
        ["both.test"] = ["192.168.1.1", "203.0.113.30"],
        ["192.168.1.1"] = ["192.168.1.1"],
        ["proxy.test"] = ["127.0.0.1"],
    };

    private readonly Dictionary<string, (string Status, string Headers, byte[] Body)> _answers = [];
    private readonly List<string> _connected = [];
    private readonly List<string> _requested = [];

    [Fact]
    public async Task ASitesIcon_MayComeFromAnotherPublicHost()
    {
        Page("http://site.test/", """<link rel="icon" href="http://cdn.test/icon.png">""");
        Image("http://cdn.test/icon.png");

        Assert.Equal(Icon, await FetchAsync("http://site.test/"));
        Assert.Equal(["203.0.113.10", "203.0.113.20"], _connected);
    }

    [Theory]
    [InlineData("http://192.168.1.1/reboot")]
    [InlineData("http://router.test/reboot")]
    public async Task APublicSitesLink_ToThePrivateNetwork_IsNotFollowed(string link)
    {
        Page("http://site.test/", $"""<link rel="icon" href="{link}">""");
        Image(link);

        Assert.Null(await FetchAsync("http://site.test/"));
        Assert.DoesNotContain("192.168.1.1", _connected);
    }

    [Fact]
    public async Task APublicSitesManifest_CannotLeadThereEither()
    {
        Page("http://site.test/", """<link rel="manifest" href="/app.json">""");
        Answer("http://site.test/app.json", "200 OK", "Content-Type: application/json", """{"icons":[{"src":"http://router.test/reboot","sizes":"64x64"}]}"""u8.ToArray());
        Image("http://router.test/reboot");

        Assert.Null(await FetchAsync("http://site.test/"));
        Assert.DoesNotContain("192.168.1.1", _connected);
    }

    [Fact]
    public async Task APublicSitesRedirect_CannotLeadThereEither()
    {
        Answer("http://site.test/", "302 Found", "Location: http://router.test/reboot", []);
        Page("http://router.test/reboot", string.Empty);

        Assert.Null(await FetchAsync("http://site.test/"));
        Assert.Equal(["203.0.113.10"], _connected.Distinct());
    }

    [Fact]
    public async Task ASiteOfTheUsersNetwork_KeepsItsIcon()
    {
        Page("http://intranet.test/", """<link rel="icon" href="http://router.test/icon.png">""");
        Image("http://router.test/icon.png");

        Assert.Equal(Icon, await FetchAsync("http://intranet.test/"));
        Assert.Equal(["10.0.0.5", "192.168.1.1"], _connected);
    }

    [Fact]
    public async Task ASiteOfTheUsersNetwork_ThatRedirectsToTheInternet_IsTrustedNoLonger()
    {
        Answer("http://intranet.test/", "302 Found", "Location: http://site.test/", []);
        Page("http://site.test/", """<link rel="icon" href="http://router.test/reboot">""");
        Image("http://router.test/reboot");

        Assert.Null(await FetchAsync("http://intranet.test/"));
        Assert.DoesNotContain("192.168.1.1", _connected);
    }

    [Fact]
    public async Task ANameWithBothKindsOfAddress_IsReachedByItsPublicOne()
    {
        Page("http://site.test/", """<link rel="icon" href="http://both.test/icon.png">""");
        Image("http://both.test/icon.png");

        Assert.Equal(Icon, await FetchAsync("http://site.test/"));
        Assert.Equal(["203.0.113.10", "203.0.113.30"], _connected);
    }

    [Fact]
    public async Task TheUsersProxy_IsReachedWhereverItIs()
    {
        Page("http://site.test/", """<link rel="icon" href="http://cdn.test/icon.png">""");
        Image("http://cdn.test/icon.png");

        Assert.Equal(Icon, await FetchAsync("http://site.test/", new WebProxy("http://proxy.test:8080")));
        Assert.Equal(["127.0.0.1"], _connected.Distinct());
        Assert.Equal(["http://site.test/", "http://cdn.test/icon.png"], _requested);
    }

    [Fact]
    public async Task ASiteOnThisComputer_IsReachedOverRealSockets()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        using TcpListener server = new(IPAddress.Loopback, 0);
        server.Start();
        string site = $"http://localhost:{((IPEndPoint)server.LocalEndpoint).Port}/";
        Page(site, """<link rel="icon" href="/icon.png">""");
        Image(site + "icon.png");

        Task serving = Task.Run(
            async () =>
            {
                for (int request = 0; request < 2; request++)
                {
                    using TcpClient client = await server.AcceptTcpClientAsync(cancellationToken);
                    byte[] bytes = new byte[4096];
                    int read = await client.GetStream().ReadAsync(bytes, cancellationToken);
                    await client.GetStream().WriteAsync(Respond(Encoding.ASCII.GetString(bytes, 0, read)), cancellationToken);
                }
            },
            cancellationToken);
        WebsiteIconFetcher fetcher = new(
            () => WebsiteIconFetcher.CreateHandler(new SiteConnections(Dns.GetHostAddressesAsync, SiteConnections.OpenAsync, new WebProxy())),
            TimeProvider.System,
            NullLogger<WebsiteIconFetcher>.Instance);

        Assert.Equal(Icon, (await fetcher.FetchAsync(new Uri(site), cancellationToken)).Icon);
        await serving;
    }

    private void Page(string address, string head)
        => Answer(address, "200 OK", "Content-Type: text/html", Encoding.UTF8.GetBytes($"<html><head>{head}</head></html>"));

    private void Image(string address) => Answer(address, "200 OK", "Content-Type: image/png", Icon);

    private void Answer(string address, string status, string headers, byte[] body) => _answers[address] = (status, headers, body);

    private async Task<byte[]?> FetchAsync(string site, WebProxy? proxy = null)
    {
        WebsiteIconFetcher fetcher = new(
            () => WebsiteIconFetcher.CreateHandler(new SiteConnections(ResolveAsync, OpenAsync, proxy ?? new WebProxy())),
            TimeProvider.System,
            NullLogger<WebsiteIconFetcher>.Instance);

        return (await fetcher.FetchAsync(new Uri(site), TestContext.Current.CancellationToken)).Icon;
    }

    private Task<IPAddress[]> ResolveAsync(string host, CancellationToken cancellationToken)
        => Task.FromResult(_names[host].Select(IPAddress.Parse).ToArray());

    private Task<(Stream Stream, IPAddress Address)> OpenAsync(IPAddress[] addresses, int port, CancellationToken cancellationToken)
    {
        _connected.Add(addresses[0].ToString());
        return Task.FromResult(((Stream)new Connection(Respond), addresses[0]));
    }

    private byte[] Respond(string request)
    {
        string path = request.Split(' ')[1];
        string host = request.Split("\r\n").Single(line => line.StartsWith("Host: ", StringComparison.Ordinal))["Host: ".Length..];

        // A proxy is asked for whole addresses, a site for its own paths.
        string address = path.StartsWith('/') ? $"http://{host}{path}" : path;
        _requested.Add(address);

        (string status, string headers, byte[] body) = _answers.GetValueOrDefault(address, ("404 Not Found", "Content-Type: text/plain", []));

        return [.. Encoding.ASCII.GetBytes($"HTTP/1.1 {status}\r\n{headers}\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n"), .. body];
    }

    /// <summary>
    /// One connection that answers one request.
    /// </summary>
    private sealed class Connection(Func<string, byte[]> respond) : Stream
    {
        private readonly MemoryStream _request = new();
        private readonly TaskCompletionSource<MemoryStream> _response = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => true;

        public override long Length => throw new NotSupportedException();

        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            => await (await _response.Task.WaitAsync(cancellationToken)).ReadAsync(buffer, cancellationToken);

        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        {
            _request.Write(buffer.Span);
            string request = Encoding.ASCII.GetString(_request.ToArray());

            if (request.EndsWith("\r\n\r\n", StringComparison.Ordinal))
            {
                _response.TrySetResult(new MemoryStream(respond(request)));
            }

            return ValueTask.CompletedTask;
        }

        public override Task FlushAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();
    }
}
