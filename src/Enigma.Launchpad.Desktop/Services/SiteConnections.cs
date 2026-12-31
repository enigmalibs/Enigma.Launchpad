using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Launchpad.Desktop.Services;

/// <summary>
/// Opens the connections one website's icon is fetched over, and keeps the internet out of the user's own network.
/// </summary>
/// <remarks>
/// <para>
/// A page chooses the addresses of its icons, and a site where it redirects to. Followed blindly, a public site could
/// make the launchpad send a request to a router or another device only the user's network can reach. So once anything
/// on the internet has been reached, a private address is refused. A shortcut to a site of the user's own network
/// starts there, and keeps its icon.
/// </para>
/// <para>
/// The check is made on the address actually connected to, after the name was resolved: a public name can lead to a
/// private address. One instance serves one fetch, so no site ever uses a connection opened for another.
/// </para>
/// </remarks>
internal sealed class SiteConnections
{
    private readonly Func<string, CancellationToken, Task<IPAddress[]>> _resolve;
    private readonly Func<IPAddress[], int, CancellationToken, Task<(Stream Stream, IPAddress Address)>> _open;

    private volatile bool _internetReached;

    /// <summary>
    /// Initialises a new instance over the system's name resolution, network and proxy.
    /// </summary>
    internal SiteConnections()
        : this(Dns.GetHostAddressesAsync, OpenAsync, HttpClient.DefaultProxy)
    {
    }

    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="resolve">Finds the addresses of a host.</param>
    /// <param name="open">Connects to the first of some addresses that answers, and says which one did.</param>
    /// <param name="proxy">The proxy requests go through, if any.</param>
    internal SiteConnections(
        Func<string, CancellationToken, Task<IPAddress[]>> resolve,
        Func<IPAddress[], int, CancellationToken, Task<(Stream Stream, IPAddress Address)>> open,
        IWebProxy proxy)
    {
        ArgumentNullException.ThrowIfNull(resolve);
        ArgumentNullException.ThrowIfNull(open);
        ArgumentNullException.ThrowIfNull(proxy);

        _resolve = resolve;
        _open = open;
        Proxy = proxy;
    }

    /// <summary>
    /// Gets the proxy requests go through, if any.
    /// </summary>
    internal IWebProxy Proxy { get; }

    /// <summary>
    /// Opens a connection for a request.
    /// </summary>
    /// <param name="context">The request, and the host to connect to: the request's own, or the proxy's.</param>
    /// <param name="cancellationToken">Stops the attempt.</param>
    /// <returns>The connection.</returns>
    /// <exception cref="HttpRequestException">The host is on the user's network and the site is not.</exception>
    internal async ValueTask<Stream> ConnectAsync(SocketsHttpConnectionContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);

        DnsEndPoint host = context.DnsEndPoint;
        IPAddress[] addresses = await _resolve(host.Host, cancellationToken);

        if (IsProxy(host, context.InitialRequestMessage.RequestUri))
        {
            // The user's own proxy, wherever it is; it resolves the site's name itself.
            return (await _open(addresses, host.Port, cancellationToken)).Stream;
        }

        if (_internetReached)
        {
            addresses = [.. addresses.Where(PublicAddresses.IsPublic)];

            if (addresses.Length == 0)
            {
                throw new HttpRequestException($"{host.Host} is on the user's own network, and the site leading there is not.");
            }
        }

        (Stream stream, IPAddress address) = await _open(addresses, host.Port, cancellationToken);
        _internetReached |= PublicAddresses.IsPublic(address);

        return stream;
    }

    /// <summary>
    /// Connects to the first of some addresses that answers.
    /// </summary>
    /// <param name="addresses">The addresses, tried in order.</param>
    /// <param name="port">The port.</param>
    /// <param name="cancellationToken">Stops the attempt.</param>
    /// <returns>The connection, and the address that answered.</returns>
    internal static async Task<(Stream Stream, IPAddress Address)> OpenAsync(IPAddress[] addresses, int port, CancellationToken cancellationToken)
    {
        Socket socket = new(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };

        try
        {
            await socket.ConnectAsync(addresses, port, cancellationToken);
            IPAddress reached = ((IPEndPoint)socket.RemoteEndPoint!).Address;

            return (new NetworkStream(socket, ownsSocket: true), reached);
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Whether a host is the proxy a request goes through rather than the one the request names.
    /// </summary>
    private bool IsProxy(DnsEndPoint host, Uri? address)
        => (address is not null)
            && !Proxy.IsBypassed(address)
            && (Proxy.GetProxy(address) is { } proxy)
            && (proxy.Port == host.Port)
            && string.Equals(proxy.IdnHost, host.Host, StringComparison.OrdinalIgnoreCase);
}
