using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Launchpad.Core.Settings;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Enigma.Launchpad.Desktop.ViewModels.Pages;
using Enigma.Launchpad.Desktop.Views.Dialogs;
using Enigma.Launchpad.Desktop.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

/// <summary>
/// The buttons at the right of the title bar, clicked in the real window.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class TitleBarButtonsTests
{
    private readonly HeadlessAvaloniaFixture _fixture;

    public TitleBarButtonsTests(HeadlessAvaloniaFixture fixture) => _fixture = fixture;

    [Fact]
    public void TheButtons_AreTheThemeAboutAndTheSettings_InThisOrder()
        => _fixture.Run(() =>
        {
            using WindowHarness harness = new();
            harness.Window.UpdateLayout();

            ShellTitleBarButton[] buttons =
            [
                .. harness.Window.GetVisualDescendants()
                    .OfType<ShellTitleBarButton>()
                    .Where(button => button.Name is "ThemeButton" or "AboutButton" or "SettingsButton")
                    .OrderBy(button => Centre(harness, button).X),
            ];

            Assert.Equal(["ThemeButton", "AboutButton", "SettingsButton"], buttons.Select(button => button.Name));

            foreach (ShellTitleBarButton button in buttons)
            {
                // Icons only: the words are in the tooltip, and a screen reader has the same ones.
                Assert.False(string.IsNullOrEmpty(AutomationProperties.GetName(button)));
                Assert.Equal(AutomationProperties.GetName(button), ToolTip.GetTip(button));
            }
        });

    [Theory]
    [InlineData(ThemePreference.Dark, ThemePreference.Light)]
    [InlineData(ThemePreference.Light, ThemePreference.Dark)]
    public void TheThemeButton_BringsTheOtherTheme_AndStoresIt(ThemePreference before, ThemePreference after)
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            ISettingsService settings = harness.Provider.GetRequiredService<ISettingsService>();
            SettingsPageViewModel page = harness.Provider.GetRequiredService<SettingsPageViewModel>();
            settings.Update(current => current with { Theme = before });
            await WindowHarness.SettleAsync();

            await ClickAsync(harness, "ThemeButton");

            Assert.Equal(after, settings.Current.Theme);
            Assert.Equal(after, page.SelectedTheme.Value);
            Assert.Equal(after == ThemePreference.Dark ? ThemeVariant.Dark : ThemeVariant.Light, harness.Window.ActualThemeVariant);

            await settings.FlushAsync();
            string stored = await File.ReadAllTextAsync(settings.FilePath, TestContext.Current.CancellationToken);
            Assert.Contains($"\"theme\": \"{after.ToString().ToLowerInvariant()}\"", stored, StringComparison.Ordinal);
        });

    [Fact]
    public void TheThemeButton_LeavesTheSystemsTheme_ForTheOppositeOfWhatIsOnScreen()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            ISettingsService settings = harness.Provider.GetRequiredService<ISettingsService>();
            Assert.Equal(ThemePreference.System, settings.Current.Theme);
            bool wasDark = harness.Window.ActualThemeVariant == ThemeVariant.Dark;

            await ClickAsync(harness, "ThemeButton");

            Assert.Equal(wasDark ? ThemePreference.Light : ThemePreference.Dark, settings.Current.Theme);
            Assert.NotEqual(wasDark, harness.Window.ActualThemeVariant == ThemeVariant.Dark);
        });

    [Fact]
    public void TheThemeButton_SaysWhatItBrings_WhateverChangedTheTheme()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            SettingsPageViewModel page = harness.Provider.GetRequiredService<SettingsPageViewModel>();
            ShellTitleBarButton button = Button(harness, "ThemeButton");

            page.SelectedTheme = page.Themes.Single(option => option.Value == ThemePreference.Light);
            await WindowHarness.SettleAsync();
            Assert.Equal("Switch to the dark theme", ToolTip.GetTip(button));

            page.SelectedTheme = page.Themes.Single(option => option.Value == ThemePreference.Dark);
            await WindowHarness.SettleAsync();
            Assert.Equal("Switch to the light theme", ToolTip.GetTip(button));
        });

    [Fact]
    public void TheAboutButton_OpensTheDialog_AndTheButtonsWaitForItToClose()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();

            await ClickAsync(harness, "AboutButton");
            await WindowHarness.WaitUntilAsync(() => harness.Window.DialogHost.IsOpen);

            Assert.IsType<AboutView>(harness.Window.DialogHost.Content);
            await WindowHarness.SettleAsync();
            Assert.All(["ThemeButton", "AboutButton", "SettingsButton"], name => Assert.False(Button(harness, name).IsEffectivelyEnabled));

            harness.Window.DialogHost.IsOpen = false;
            await WindowHarness.WaitUntilAsync(() => Button(harness, "AboutButton").IsEffectivelyEnabled);
        });

    [Fact]
    public void TheSettingsButton_OpensThePageOfTheNavigationBar()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();

            await ClickAsync(harness, "SettingsButton");

            await WindowHarness.WaitUntilAsync(() => harness.ViewModel.Navigation.CurrentPage is SettingsPageView);
            Assert.Same(harness.ViewModel.Navigation.FooterItems[^1], harness.ViewModel.Navigation.SelectedItem);
        });

    private static async Task ClickAsync(WindowHarness harness, string name)
    {
        harness.Window.UpdateLayout();
        Point centre = Centre(harness, Button(harness, name));

        harness.Window.MouseMove(centre);
        harness.Window.MouseDown(centre, MouseButton.Left);
        harness.Window.MouseUp(centre, MouseButton.Left);
        await WindowHarness.SettleAsync();
    }

    private static ShellTitleBarButton Button(WindowHarness harness, string name)
        => harness.Window.FindControl<ShellTitleBarButton>(name) ?? throw new InvalidOperationException($"No {name}.");

    private static Point Centre(WindowHarness harness, Control control)
        => control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), harness.Window)
            ?? throw new InvalidOperationException("Not in the window.");
}
