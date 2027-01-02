using System;
using Avalonia.Data;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Launchpad.Desktop.ViewModels;

namespace Enigma.Launchpad.Desktop.Views;

/// <summary>
/// The main window: the title bar, the navigation bar and the page area. The dialogs, the overlay and the banners show
/// on the hosts the shell window owns.
/// </summary>
public partial class MainWindow : ShellWindow
{
    /// <summary>
    /// The room the shell keeps for the window's shadow on each side, where it draws one: on Linux.
    /// </summary>
    private const double ShadowRoom = 40;

    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        // The bounds belong to the host and are not reset between dialogs: they suit the widest form.
        DialogHost.DialogMinWidth = 380;
        DialogHost.DialogMaxWidth = 640;
        DialogHost.DialogMaxHeight = 640;

        if (OperatingSystem.IsLinux())
        {
            // The shadow is part of the window there, and every size counts it: the pages would lose as much.
            Width += 2 * ShadowRoom;
            Height += 2 * ShadowRoom;
            MinWidth += 2 * ShadowRoom;
            MinHeight += 2 * ShadowRoom;
        }

        // Bound here rather than given the navigation service: the service's page would be the window's whole content,
        // without the profile list above it.
        this.AddNavigationBar(bar =>
        {
            bar.View.Bind(
                NavigationView.DisplayModeProperty,
                CompiledBinding.Create((MainWindowViewModel window) => window.Shell.NavigationBarDisplayMode));
            bar.View.Bind(
                NavigationView.ItemsProperty,
                CompiledBinding.Create((MainWindowViewModel window) => window.Navigation.Items));
            bar.View.Bind(
                NavigationView.FooterItemsProperty,
                CompiledBinding.Create((MainWindowViewModel window) => window.Navigation.FooterItems));
            bar.View.Bind(
                NavigationView.SelectedItemProperty,
                CompiledBinding.Create((MainWindowViewModel window) => window.Navigation.SelectedItem, mode: BindingMode.TwoWay));
        });

        // After the bar: adding it sets the side.
        Bind(
            NavigationBarPlacementProperty,
            CompiledBinding.Create((MainWindowViewModel window) => window.Shell.NavigationBarPlacement));
    }
}
