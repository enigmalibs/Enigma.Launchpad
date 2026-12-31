using System;
using Enigma.Launchpad.Core.Shortcuts;

namespace Enigma.Launchpad.Desktop.ViewModels;

/// <summary>
/// How a shortcut is put into words, the same wherever it is shown.
/// </summary>
internal static class ShortcutTexts
{
    /// <summary>
    /// What opening the shortcut starts: its whole target, followed by its arguments when it has any.
    /// </summary>
    /// <param name="shortcut">The shortcut.</param>
    /// <returns>The text, on one line unless the arguments hold a line break.</returns>
    internal static string Command(Shortcut shortcut)
        => string.IsNullOrWhiteSpace(shortcut.Arguments) ? shortcut.Target : $"{shortcut.Target} {shortcut.Arguments}";

    /// <summary>
    /// What a tooltip says of the shortcut: what it starts, and its whole description on a line of its own.
    /// </summary>
    /// <param name="shortcut">The shortcut.</param>
    /// <returns>The text.</returns>
    internal static string ToolTip(Shortcut shortcut)
        => string.IsNullOrWhiteSpace(shortcut.Description)
            ? Command(shortcut)
            : $"{Command(shortcut)}{Environment.NewLine}{shortcut.Description}";
}
