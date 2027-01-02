using System;

namespace Enigma.Launchpad.Desktop.Services;

/// <summary>
/// Says which of the two themes is on screen, and brings the other one.
/// </summary>
public interface IThemeSwitcher
{
    /// <summary>
    /// Occurs when the theme on screen has gone from light to dark or back, whatever changed it: the user, here or on
    /// the settings page, or the operating system while the application follows it.
    /// </summary>
    event EventHandler? IsDarkChanged;

    /// <summary>
    /// Gets a value indicating whether the dark theme is on screen.
    /// </summary>
    bool IsDark { get; }

    /// <summary>
    /// Brings the theme that is not on screen, and keeps it as the user's preference: an application that followed
    /// the system no longer does.
    /// </summary>
    void Switch();
}
