using System;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Launchpad.Core.Settings;

namespace Enigma.Launchpad.Desktop.ViewModels;

/// <summary>
/// What the window has around the pages: each setting as the user chooses it, and as the window takes it.
/// </summary>
/// <remarks>
/// Nothing is kept here: every property reads the settings service and every change goes straight back to it. The window
/// is bound to this object, so it follows a change at once, wherever it was made.
/// </remarks>
public sealed class ShellSettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settings;

    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="settings">The preferences.</param>
    public ShellSettingsViewModel(ISettingsService settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        _settings = settings;
        _settings.Changed += OnSettingsChanged;
    }

    /// <summary>
    /// Gets or sets a value indicating whether the title bar shows the application's icon.
    /// </summary>
    public bool ShowIcon
    {
        get => Current.ShowIcon;
        set => Update(shell => shell with { ShowIcon = value });
    }

    /// <summary>
    /// Gets or sets a value indicating whether the title bar shows the title.
    /// </summary>
    public bool ShowTitle
    {
        get => Current.ShowTitle;
        set => Update(shell => shell with { ShowTitle = value });
    }

    /// <summary>
    /// Gets or sets a value indicating whether the title bar has the theme button.
    /// </summary>
    public bool ShowThemeButton
    {
        get => Current.ShowThemeButton;
        set => Update(shell => shell with { ShowThemeButton = value });
    }

    /// <summary>
    /// Gets or sets a value indicating whether the title bar has the About button.
    /// </summary>
    public bool ShowAboutButton
    {
        get => Current.ShowAboutButton;
        set => Update(shell => shell with { ShowAboutButton = value });
    }

    /// <summary>
    /// Gets or sets a value indicating whether the title bar has the settings button.
    /// </summary>
    public bool ShowSettingsButton
    {
        get => Current.ShowSettingsButton;
        set => Update(shell => shell with { ShowSettingsButton = value });
    }

    /// <summary>
    /// Gets or sets the side of the window the navigation bar is on.
    /// </summary>
    public NavigationSide NavigationSide
    {
        get => Current.NavigationSide;
        set => Update(shell => shell with { NavigationSide = value });
    }

    /// <summary>
    /// Gets or sets how the navigation bar shows its entries.
    /// </summary>
    public NavigationDisplay NavigationDisplay
    {
        get => Current.NavigationDisplay;
        set => Update(shell => shell with { NavigationDisplay = value });
    }

    /// <summary>
    /// Gets or sets the radius of the window's corners.
    /// </summary>
    public int CornerRadius
    {
        get => Current.CornerRadius;
        set => Update(shell => shell with { CornerRadius = value });
    }

    /// <summary>
    /// Gets <see cref="NavigationSide"/> as the window takes it.
    /// </summary>
    public Dock NavigationBarPlacement => NavigationSide switch
    {
        NavigationSide.Right => Dock.Right,
        NavigationSide.Top => Dock.Top,
        NavigationSide.Bottom => Dock.Bottom,
        _ => Dock.Left,
    };

    /// <summary>
    /// Gets <see cref="NavigationDisplay"/> as the navigation bar takes it.
    /// </summary>
    public NavigationDisplayMode NavigationBarDisplayMode => NavigationDisplay switch
    {
        NavigationDisplay.SmallIconAndTitle => NavigationDisplayMode.SmallIconWithTitleBeside,
        NavigationDisplay.LargeIcon => NavigationDisplayMode.LargeIconWithTooltip,
        NavigationDisplay.LargeIconAndTitle => NavigationDisplayMode.LargeIconWithTitleBelow,
        _ => NavigationDisplayMode.SmallIconWithTooltip,
    };

    /// <summary>
    /// Gets <see cref="CornerRadius"/> as the window takes it.
    /// </summary>
    public CornerRadius WindowCornerRadius => new(CornerRadius);

    private ShellSettings Current => _settings.Current.Shell;

    private void Update(Func<ShellSettings, ShellSettings> change)
        => _settings.Update(current => current with { Shell = change(current.Shell) });

    // No name: any of them may have changed, and a binding that reads the value it already had does nothing.
    private void OnSettingsChanged(object? sender, SettingsChangedEventArgs e) => OnPropertyChanged(string.Empty);
}
