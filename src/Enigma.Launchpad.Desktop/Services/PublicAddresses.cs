using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace Enigma.Launchpad.Desktop.Services;

/// <summary>
/// Tells the addresses of the internet from those of the user's own computer and network.
/// </summary>
internal static class PublicAddresses
{
    // IPv4 addresses as an IPv6-only network shows them (NAT64): the last four bytes are the address.
    private static readonly IPNetwork TranslatedIpv4 = IPNetwork.Parse("64:ff9b::/96");

    private static readonly IPNetwork GlobalIpv6 = IPNetwork.Parse("2000::/3");

    private static readonly IPNetwork[] NotPublic =
    [
        IPNetwork.Parse("0.0.0.0/8"),       // this computer
        IPNetwork.Parse("10.0.0.0/8"),      // private
        IPNetwork.Parse("100.64.0.0/10"),   // behind a provider's own translation
        IPNetwork.Parse("127.0.0.0/8"),     // this computer
        IPNetwork.Parse("169.254.0.0/16"),  // this link
        IPNetwork.Parse("172.16.0.0/12"),   // private
        IPNetwork.Parse("192.0.0.0/24"),    // protocol assignments
        IPNetwork.Parse("192.168.0.0/16"),  // private
        IPNetwork.Parse("198.18.0.0/15"),   // test networks
        IPNetwork.Parse("224.0.0.0/3"),     // multicast, reserved, broadcast
        IPNetwork.Parse("2001::/32"),       // tunnels that carry an IPv4 address (Teredo)
        IPNetwork.Parse("2002::/16"),       // likewise (6to4)
    ];

    /// <summary>
    /// Whether an address is one of the internet's.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <returns><see langword="false"/> for this computer, private and local networks, and ranges no website has.</returns>
    internal static bool IsPublic(IPAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);

        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }
        else if (TranslatedIpv4.Contains(address))
        {
            address = new IPAddress(address.GetAddressBytes().AsSpan(12));
        }

        if ((address.AddressFamily == AddressFamily.InterNetworkV6) && !GlobalIpv6.Contains(address))
        {
            return false;
        }

        return !NotPublic.Any(network => network.Contains(address));
    }
}
