using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Launchpad.Core.Settings;

namespace Enigma.Launchpad.Desktop.ViewModels;

/// <summary>
/// One choice in the list of sides: the side, and the word the list shows for it.
/// </summary>
/// <param name="Value">The side.</param>
/// <param name="Label">What the list says.</param>
public sealed record NavigationSideOption(NavigationSide Value, string Label);

/// <summary>
/// One choice in the list of displays: the display, and the words the list shows for it.
/// </summary>
/// <param name="Value">The display.</param>
/// <param name="Label">What the list says.</param>
public sealed record NavigationDisplayOption(NavigationDisplay Value, string Label);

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
    /// Gets the sides the user can choose from, in the order the list shows them.
    /// </summary>
    public IReadOnlyList<NavigationSideOption> NavigationSides { get; } =
    [
        new(NavigationSide.Left, "Left"),
        new(NavigationSide.Right, "Right"),
        new(NavigationSide.Top, "Top"),
        new(NavigationSide.Bottom, "Bottom"),
    ];

    /// <summary>
    /// Gets or sets the choice that stands for <see cref="NavigationSide"/>.
    /// </summary>
    public NavigationSideOption SelectedNavigationSide
    {
        get => NavigationSides.First(option => option.Value == NavigationSide);
        set
        {
            // A list being torn down hands its binding a null; that is not a choice.
            if (value is not null)
            {
                NavigationSide = value.Value;
            }
        }
    }

    /// <summary>
    /// Gets the displays the user can choose from, in the order the list shows them.
    /// </summary>
    public IReadOnlyList<NavigationDisplayOption> NavigationDisplays { get; } =
    [
        new(NavigationDisplay.SmallIcon, "Small icons"),
        new(NavigationDisplay.SmallIconAndTitle, "Small icons and names"),
        new(NavigationDisplay.LargeIcon, "Large icons"),
        new(NavigationDisplay.LargeIconAndTitle, "Large icons and names"),
    ];

    /// <summary>
    /// Gets or sets the choice that stands for <see cref="NavigationDisplay"/>.
    /// </summary>
    public NavigationDisplayOption SelectedNavigationDisplay
    {
        get => NavigationDisplays.First(option => option.Value == NavigationDisplay);
        set
        {
            if (value is not null)
            {
                NavigationDisplay = value.Value;
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether <see cref="CornerRadius"/> changes anything here: the application draws the frame
    /// of its window on Linux, and the system does elsewhere.
    /// </summary>
    public bool OffersCornerRadius { get; } = OperatingSystem.IsLinux();

    /// <summary>
    /// Gets the largest number the field of the corners takes.
    /// </summary>
    public decimal MaxCornerRadius => ShellSettings.MaxCornerRadius;

    /// <summary>
    /// Gets or sets <see cref="CornerRadius"/> as a number field takes it.
    /// </summary>
    public decimal? CornerRadiusNumber
    {
        get => CornerRadius;
        set
        {
            // The field is empty while a number is typed over the one before: that is not a choice.
            if (value is { } number)
            {
                CornerRadius = (int)number;
            }
        }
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
