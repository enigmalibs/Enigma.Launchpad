using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Enigma.Launchpad.Desktop.Services;

namespace Enigma.Launchpad.Desktop.UnitTests.Infrastructure;

/// <summary>
/// Answers icon downloads from a script, recording the sites asked; offline — no icon anywhere — by default.
/// </summary>
internal sealed class FakeWebsiteIconFetcher : IWebsiteIconFetcher
{
    /// <summary>
    /// The icon of a site; <see langword="null"/> when it cannot be reached — or, with <see cref="IsOnline"/>, has none.
    /// </summary>
    public Func<Uri, byte[]?> Answer { get; set; } = _ => null;

    /// <summary>
    /// Whether a site without an icon says so, rather than not answering.
    /// </summary>
    public bool IsOnline { get; set; }

    public ConcurrentQueue<Uri> Requests { get; } = new();

    public Task<WebsiteIconAnswer> FetchAsync(Uri site, CancellationToken cancellationToken = default)
    {
        Requests.Enqueue(site);
        byte[]? icon = Answer(site);
        return Task.FromResult(new WebsiteIconAnswer(icon, IsSettled: IsOnline || (icon is not null)));
    }
}
