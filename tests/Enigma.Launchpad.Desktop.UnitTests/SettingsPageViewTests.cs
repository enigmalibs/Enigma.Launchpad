using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Launchpad.Core.Settings;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Enigma.Launchpad.Desktop.ViewModels;
using Enigma.Launchpad.Desktop.ViewModels.Pages;
using Enigma.Launchpad.Desktop.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

[Collection(HeadlessCollection.Name)]
public sealed class SettingsPageViewTests
{
    private readonly HeadlessAvaloniaFixture _fixture;

    public SettingsPageViewTests(HeadlessAvaloniaFixture fixture) => _fixture = fixture;

    [Fact]
    public void TheRail_EndsWithSettings()
        => _fixture.Run(() =>
        {
            using WindowHarness harness = new();

            NavigationItem settings = harness.ViewModel.Navigation.FooterItems[^1];
            Assert.Equal("Settings", settings.Header);
            Assert.Equal(typeof(SettingsPageView), settings.PageType);
            Assert.Equal(typeof(SettingsPageViewModel), settings.PageViewModelType);
        });

    [Fact]
    public void SelectingSettings_ShowsItsCards()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            SettingsPageView view = await OpenSettingsAsync(harness);

            string?[] headers = view.GetVisualDescendants().OfType<SettingsCard>().Select(card => card.Header).ToArray();
            Assert.Equal(
                [
                    "Theme",
                    "Navigation bar", "Navigation bar entries", "Application icon", "Title",
                    "Theme button", "About button", "Settings button", "Rounded corners",
                    "Minimize after opening a shortcut", "Data folder", "Enigma Launchpad",
                ],
                headers);
            Assert.StartsWith("Version ", view.FindControl<TextBlock>("VersionText")?.Text, StringComparison.Ordinal);
        });

    [Fact]
    public void ChoosingATheme_InTheList_ReThemesTheApplication_AndIsSaved()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            SettingsPageView view = await OpenSettingsAsync(harness);
            ComboBox themes = view.FindControl<ComboBox>("ThemeChoice") ?? throw new InvalidOperationException("No theme list.");

            themes.SelectedIndex = 1;
            Assert.Equal(ThemeVariant.Light, Application.Current?.RequestedThemeVariant);

            themes.SelectedIndex = 2;
            Assert.Equal(ThemeVariant.Dark, Application.Current?.RequestedThemeVariant);

            ISettingsService settings = harness.Provider.GetRequiredService<ISettingsService>();
            Assert.Equal(ThemePreference.Dark, settings.Current.Theme);
        });

    [Fact]
    public void TheMinimizeSwitch_FollowsTheSetting()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            SettingsPageView view = await OpenSettingsAsync(harness);
            ToggleSwitch toggle = view.FindControl<ToggleSwitch>("MinimizeSwitch") ?? throw new InvalidOperationException("No switch.");

            Assert.False(toggle.IsChecked);

            toggle.IsChecked = true;

            Assert.True(harness.Provider.GetRequiredService<ISettingsService>().Current.MinimizeAfterLaunch);
        });

    [Fact]
    public void EveryShellSetting_ShowsItsEffectAtOnce_AndIsThereAtTheNextStart()
        => _fixture.RunAsync(async () =>
        {
            string stored;

            using (WindowHarness harness = new())
            {
                SettingsPageView view = await OpenSettingsAsync(harness);

                Find<ComboBox>(view, "NavigationSideChoice").SelectedIndex = 2;
                Assert.Equal(Dock.Top, harness.Window.NavigationBarPlacement);

                Find<ComboBox>(view, "NavigationDisplayChoice").SelectedIndex = 1;
                Assert.Equal(NavigationDisplayMode.SmallIconWithTitleBeside, ((NavigationView)harness.Window.NavigationBar!).DisplayMode);

                Find<ToggleSwitch>(view, "IconSwitch").IsChecked = false;
                Assert.Contains("iconless", harness.Window.Classes);

                Find<ToggleSwitch>(view, "TitleSwitch").IsChecked = false;
                Assert.False(harness.Window.IsTitleVisible);

                foreach (string button in new[] { "ThemeButton", "AboutButton", "SettingsButton" })
                {
                    Find<ToggleSwitch>(view, button + "Switch").IsChecked = false;
                    Assert.False(harness.Window.FindControl<ShellTitleBarButton>(button)?.IsVisible);
                }

                Find<NumericUpDown>(view, "CornerRadiusField").Value = 10;
                Assert.Equal(new CornerRadius(10), harness.Window.CornerRadius);

                // The page is still the one that was open: the bar moved around it.
                Assert.Same(view, harness.ViewModel.Navigation.CurrentPage);

                ISettingsService settings = harness.Provider.GetRequiredService<ISettingsService>();
                await settings.FlushAsync();
                stored = await File.ReadAllTextAsync(settings.FilePath, TestContext.Current.CancellationToken);
            }

            using WindowHarness next = new(settings: stored);
            SettingsPageView page = await OpenSettingsAsync(next);

            Assert.Equal(Dock.Top, next.Window.NavigationBarPlacement);
            Assert.Equal("Top", Assert.IsType<NavigationSideOption>(Find<ComboBox>(page, "NavigationSideChoice").SelectedItem).Label);
            Assert.Equal("Small icons and names", Assert.IsType<NavigationDisplayOption>(Find<ComboBox>(page, "NavigationDisplayChoice").SelectedItem).Label);
            Assert.All(
                ["IconSwitch", "TitleSwitch", "ThemeButtonSwitch", "AboutButtonSwitch", "SettingsButtonSwitch"],
                name => Assert.False(Find<ToggleSwitch>(page, name).IsChecked));
            Assert.Equal(10, Find<NumericUpDown>(page, "CornerRadiusField").Value);
        });

    [Fact]
    public void TheCornersCard_ShowsOnLinuxOnly()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            SettingsPageView view = await OpenSettingsAsync(harness);

            SettingsCard card = view.GetVisualDescendants().OfType<SettingsCard>().Single(candidate => candidate.Header == "Rounded corners");
            Assert.Equal(OperatingSystem.IsLinux(), card.IsVisible);
        });

    [Theory]
    [InlineData("12", 12)]
    [InlineData("99", 16)]
    [InlineData("", 6)]
    public void ACornerRadius_TypedInItsField_IsBroughtIntoItsRange_AndAnEmptyFieldKeepsTheOneBefore(string typed, int expected)
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "The field shows on Linux only.");

        _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            SettingsPageView view = await OpenSettingsAsync(harness);
            NumericUpDown field = Find<NumericUpDown>(view, "CornerRadiusField");
            TextBox text = field.GetVisualDescendants().OfType<TextBox>().Single();

            text.Focus();
            text.Text = typed;
            await WindowHarness.SettleAsync();
            Find<ToggleSwitch>(view, "IconSwitch").Focus();
            await WindowHarness.SettleAsync();

            Assert.Equal(expected, harness.Provider.GetRequiredService<ISettingsService>().Current.Shell.CornerRadius);
            Assert.Equal(expected.ToString(CultureInfo.InvariantCulture), text.Text);
        });
    }

    private static T Find<T>(SettingsPageView view, string name)
        where T : Control
        => view.FindControl<T>(name) ?? throw new InvalidOperationException($"No {name}.");

    private static async Task<SettingsPageView> OpenSettingsAsync(WindowHarness harness)
    {
        harness.ViewModel.Navigation.SelectedItem = harness.ViewModel.Navigation.FooterItems[^1];
        await WindowHarness.WaitUntilAsync(() => harness.ViewModel.Navigation.CurrentPage is SettingsPageView);

        await WindowHarness.SettleAsync();
        harness.Window.UpdateLayout();

        return (SettingsPageView)(harness.ViewModel.Navigation.CurrentPage ?? throw new InvalidOperationException("No page."));
    }
}
