using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input.Platform;
using Microsoft.Extensions.Logging;

namespace Enigma.Launchpad.Desktop.Services;

/// <summary>
/// Puts text on the system clipboard. A seam of its own so a test can assert what was copied.
/// </summary>
public interface IClipboardService
{
    /// <summary>
    /// Copies text to the clipboard. Another program may hold the clipboard for a moment, mostly on Windows: that is
    /// an answer, not an error.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns><see langword="true"/> once the clipboard has it; <see langword="false"/> when it could not be
    /// written.</returns>
    Task<bool> TrySetTextAsync(string text);
}

/// <summary>
/// Default <see cref="IClipboardService"/>: the main window's clipboard.
/// </summary>
public sealed class ClipboardService : IClipboardService
{
    private readonly Func<string, Task> _write;
    private readonly ILogger<ClipboardService> _logger;

    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="logger">Where a clipboard that cannot be written is reported.</param>
    public ClipboardService(ILogger<ClipboardService> logger)
        : this(WriteToMainWindowsClipboardAsync, logger)
    {
    }

    /// <summary>
    /// Initialises a new instance over a given clipboard.
    /// </summary>
    /// <param name="write">Writes text to the clipboard.</param>
    /// <param name="logger">Where a clipboard that cannot be written is reported.</param>
    internal ClipboardService(Func<string, Task> write, ILogger<ClipboardService> logger)
    {
        ArgumentNullException.ThrowIfNull(write);
        ArgumentNullException.ThrowIfNull(logger);

        _write = write;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<bool> TrySetTextAsync(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        try
        {
            await _write(text);
            return true;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Each platform fails in its own way, and none of them is documented; to the user they all mean the same.
            _logger.LogWarning(exception, "The clipboard could not be written");
            return false;
        }
    }

    private static Task WriteToMainWindowsClipboardAsync(string text)
        => Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow.Clipboard: { } clipboard }
            ? clipboard.SetTextAsync(text)
            : throw new InvalidOperationException("The main window has no clipboard.");
}
