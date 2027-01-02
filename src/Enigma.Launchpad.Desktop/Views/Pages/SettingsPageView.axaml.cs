using Avalonia.Controls;
using Avalonia.Interactivity;
using Enigma.Launchpad.Desktop.ViewModels.Pages;

namespace Enigma.Launchpad.Desktop.Views.Pages;

/// <summary>
/// The settings page.
/// </summary>
public partial class SettingsPageView : UserControl
{
    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    public SettingsPageView()
    {
        InitializeComponent();
        CornerRadiusField.LostFocus += OnCornerRadiusLostFocus;
    }

    // Left empty, the field would show nothing for a setting that still has its value.
    private void OnCornerRadiusLostFocus(object? sender, RoutedEventArgs e)
    {
        if (CornerRadiusField.Value is null && DataContext is SettingsPageViewModel page)
        {
            CornerRadiusField.Value = page.Shell.CornerRadiusNumber;
        }
    }
}
