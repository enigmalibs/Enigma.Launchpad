using System;
using Avalonia.Automation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Icons.Avalonia;
using Enigma.Icons.Phosphor;
using Enigma.Launchpad.Desktop.Navigation;
using Enigma.Launchpad.Desktop.Services;
using Enigma.Launchpad.Desktop.ViewModels.Pages;
using Enigma.Launchpad.Desktop.Views.Pages;
using Microsoft.Extensions.Logging;

namespace Enigma.Launchpad.Desktop.ViewModels;

/// <summary>
/// The main window: the navigation bar over the workspaces, the profiles and the settings, the page it shows, the
/// profile list above it, and the buttons of the title bar.
/// </summary>
public sealed class MainWindowViewModel : ObservableObject
{
    private readonly ILogger<MainWindowViewModel> _logger;
    private readonly IThemeSwitcher _theme;
    private readonly NavigationItem _profilesItem;
    private readonly NavigationItem _settingsItem;

    /// <summary>
    /// Initialises a new instance and builds the navigation bar, selecting the workspaces.
    /// </summary>
    /// <param name="navigation">The navigation service the navigation bar is bound to.</param>
    /// <param name="pageFactory">Builds pages out of the container.</param>
    /// <param name="profileSwitcher">The profile list at the top of the window.</param>
    /// <param name="shell">What the window has around the pages.</param>
    /// <param name="theme">The theme on screen, and the way to the other one.</param>
    /// <param name="about">Shows the About dialog from the title bar.</param>
    /// <param name="logger">Where navigation failures are reported.</param>
    public MainWindowViewModel(
        INavigationService navigation,
        ContainerPageFactory pageFactory,
        ProfileSwitcherViewModel profileSwitcher,
        ShellSettingsViewModel shell,
        IThemeSwitcher theme,
        IAboutDialogService about,
        ILogger<MainWindowViewModel> logger)
    {
        ArgumentNullException.ThrowIfNull(navigation);
        ArgumentNullException.ThrowIfNull(pageFactory);
        ArgumentNullException.ThrowIfNull(profileSwitcher);
        ArgumentNullException.ThrowIfNull(shell);
        ArgumentNullException.ThrowIfNull(theme);
        ArgumentNullException.ThrowIfNull(about);
        ArgumentNullException.ThrowIfNull(logger);

        _logger = logger;
        _theme = theme;
        _theme.IsDarkChanged += OnIsDarkChanged;
        ProfileSwitcher = profileSwitcher;
        Shell = shell;
        Navigation = navigation;
        Navigation.PageFactory = pageFactory.Create;

        // Nothing on the navigation service throws: a page that cannot be built is reported here, and
        // not subscribing would make such a failure invisible.
        Navigation.NavigationFailed += OnNavigationFailed;

        Navigation.Items.Add(Item("Workspaces", PhosphorIcon.SquaresFour, typeof(WorkspacesPageView), typeof(WorkspacesPageViewModel)));

        _profilesItem = Item("Profiles", PhosphorIcon.UsersThree, typeof(ProfilesPageView), typeof(ProfilesPageViewModel));
        Navigation.FooterItems.Add(_profilesItem);

        _settingsItem = Item("Settings", PhosphorIcon.Gear, typeof(SettingsPageView), typeof(SettingsPageViewModel));
        Navigation.FooterItems.Add(_settingsItem);

        ManageProfilesCommand = new RelayCommand(OnManageProfiles);
        SwitchThemeCommand = new RelayCommand(_theme.Switch);
        OpenAboutCommand = new AsyncRelayCommand(about.ShowAsync);
        ShowSettingsCommand = new RelayCommand(OnShowSettings);

        Navigation.SelectedItem = Navigation.Items[0];
    }

    /// <summary>
    /// Gets the navigation service the navigation bar and the page area are bound to.
    /// </summary>
    public INavigationService Navigation { get; }

    /// <summary>
    /// Gets the profile list at the top of the window.
    /// </summary>
    public ProfileSwitcherViewModel ProfileSwitcher { get; }

    /// <summary>
    /// Gets what the window has around the pages, and where.
    /// </summary>
    public ShellSettingsViewModel Shell { get; }

    /// <summary>
    /// Gets the command opening the Profiles page, from beside the profile list.
    /// </summary>
    public RelayCommand ManageProfilesCommand { get; }

    /// <summary>
    /// Gets a value indicating whether the dark theme is on screen.
    /// </summary>
    public bool IsDarkTheme => _theme.IsDark;

    /// <summary>
    /// Gets what <see cref="SwitchThemeCommand"/> does now, in words.
    /// </summary>
    public string SwitchThemeText => IsDarkTheme ? "Switch to the light theme" : "Switch to the dark theme";

    /// <summary>
    /// Gets the command bringing the theme that is not on screen, and keeping it.
    /// </summary>
    public RelayCommand SwitchThemeCommand { get; }

    /// <summary>
    /// Gets the command opening the About dialog.
    /// </summary>
    public AsyncRelayCommand OpenAboutCommand { get; }

    /// <summary>
    /// Gets the command opening the Settings page, the one the navigation bar opens.
    /// </summary>
    public RelayCommand ShowSettingsCommand { get; }

    private static NavigationItem Item(string header, PhosphorIcon icon, Type pageType, Type viewModelType)
    {
        NavigationItem item = new()
        {
            Header = header,
            IconData = PhosphorIconSet.Instance.GetGlyph(icon, PhosphorWeight.Regular).ToGeometry(),
            PageType = pageType,
            PageViewModelType = viewModelType,
        };

        // The navigation bar can show the name as a tooltip only, which a screen reader does not take for a name.
        AutomationProperties.SetName(item, header);

        return item;
    }

    private void OnManageProfiles() => Navigation.SelectedItem = _profilesItem;

    private void OnShowSettings() => Navigation.SelectedItem = _settingsItem;

    private void OnIsDarkChanged(object? sender, EventArgs e)
    {
        OnPropertyChanged(nameof(IsDarkTheme));
        OnPropertyChanged(nameof(SwitchThemeText));
    }

    private void OnNavigationFailed(object? sender, NavigationFailedEventArgs e)
        => _logger.LogError(e.Exception, "Navigation failed in phase {Phase}", e.Phase);
}
