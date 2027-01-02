using System;

namespace Enigma.Launchpad.Core.Settings;

/// <summary>
/// What the window has around the pages, and where. The defaults are what a user who has chosen nothing sees.
/// </summary>
/// <remarks>
/// The sides and the displays are the application's own names rather than the control library's: what a user's file
/// says must not change with a package.
/// </remarks>
public sealed record ShellSettings
{
    /// <summary>
    /// The largest <see cref="CornerRadius"/>. The smallest is 0, a square corner.
    /// </summary>
    public const int MaxCornerRadius = 16;

    /// <summary>
    /// Gets the window of a user who has not chosen anything yet.
    /// </summary>
    public static ShellSettings Defaults { get; } = new();

    /// <summary>
    /// Gets a value indicating whether the title bar shows the application's icon.
    /// </summary>
    public bool ShowIcon { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether the title bar shows the title.
    /// </summary>
    public bool ShowTitle { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether the title bar has the button switching between the light and the dark theme.
    /// </summary>
    public bool ShowThemeButton { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether the title bar has the button opening the About dialog.
    /// </summary>
    public bool ShowAboutButton { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether the title bar has the button opening the settings.
    /// </summary>
    public bool ShowSettingsButton { get; init; } = true;

    /// <summary>
    /// Gets the side of the window the navigation bar is on.
    /// </summary>
    public NavigationSide NavigationSide { get; init; } = NavigationSide.Left;

    /// <summary>
    /// Gets how the navigation bar shows its entries.
    /// </summary>
    public NavigationDisplay NavigationDisplay { get; init; } = NavigationDisplay.SmallIcon;

    /// <summary>
    /// Gets the radius of the window's corners, from 0 to <see cref="MaxCornerRadius"/>. Used where the application
    /// draws the frame of its window, which is on Linux.
    /// </summary>
    public int CornerRadius { get; init; } = 6;

    /// <summary>
    /// Returns these settings with every value this build cannot act on put back to its default.
    /// </summary>
    /// <returns>The settings, usable as they are.</returns>
    public ShellSettings Normalised()
        => this with
        {
            NavigationSide = Enum.IsDefined(NavigationSide) ? NavigationSide : Defaults.NavigationSide,
            NavigationDisplay = Enum.IsDefined(NavigationDisplay) ? NavigationDisplay : Defaults.NavigationDisplay,
            CornerRadius = CornerRadius is >= 0 and <= MaxCornerRadius ? CornerRadius : Defaults.CornerRadius,
        };
}
