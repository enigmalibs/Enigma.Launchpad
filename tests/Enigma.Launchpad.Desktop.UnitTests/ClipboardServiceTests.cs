using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Enigma.Launchpad.Desktop.Services;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

public sealed class ClipboardServiceTests
{
    private readonly RecordingLogger<ClipboardService> _logger = new();

    [Fact]
    public async Task TrySetText_WritesTheText()
    {
        string? written = null;
        ClipboardService clipboard = new(
            text =>
            {
                written = text;
                return Task.CompletedTask;
            },
            _logger);

        Assert.True(await clipboard.TrySetTextAsync("text"));

        Assert.Equal("text", written);
        Assert.Empty(_logger.Entries);
    }

    [Fact]
    public async Task ABusyClipboard_IsAnAnswer_AndIsLogged()
    {
        // What Windows says while another program has the clipboard open.
        COMException busy = new("CLIPBRD_E_CANT_OPEN", unchecked((int)0x800401D0));
        ClipboardService clipboard = new(_ => Task.FromException(busy), _logger);

        Assert.False(await clipboard.TrySetTextAsync("text"));

        (LogLevel level, _, Exception? exception) = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Warning, level);
        Assert.Same(busy, exception);
    }

    [Fact]
    public async Task ACancellation_IsNotSwallowed()
    {
        ClipboardService clipboard = new(_ => Task.FromException(new OperationCanceledException()), _logger);

        await Assert.ThrowsAsync<OperationCanceledException>(() => clipboard.TrySetTextAsync("text"));
    }
}
