using System;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Enigma.Launchpad.Desktop.ViewModels.Pages;
using Enigma.Launchpad.Desktop.Views;
using Enigma.Launchpad.Desktop.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

[Collection(HeadlessCollection.Name)]
public sealed class MainWindowTests
{
    private readonly HeadlessAvaloniaFixture _fixture;

    public MainWindowTests(HeadlessAvaloniaFixture fixture) => _fixture = fixture;

    [Fact]
    public void TheContainer_KeepsOneMainWindow()
        => _fixture.Run(() =>
        {
            using WindowHarness harness = new();

            Assert.Same(harness.Window, harness.Provider.GetRequiredService<MainWindow>());
        });

    [Fact]
    public void MainWindow_ShowsOnlyTheWorkspaces_AndOpensThem()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();

            NavigationItem item = Assert.Single(harness.ViewModel.Navigation.Items);
            Assert.Equal(("Workspaces", typeof(WorkspacesPageView), typeof(WorkspacesPageViewModel)), (item.Header, item.PageType, item.PageViewModelType));

            NavigationView rail = harness.Window.GetVisualDescendants().OfType<NavigationView>().Single();
            Assert.Equal(1, rail.Items?.Count);
            Assert.Equal(["Profiles", "Settings"], harness.ViewModel.Navigation.FooterItems.Select(footer => footer.Header));

            await WindowHarness.WaitUntilAsync(() => harness.ViewModel.Navigation.CurrentPage is not null);
            WorkspacesPageView page = Assert.IsType<WorkspacesPageView>(harness.ViewModel.Navigation.CurrentPage);
            Assert.IsType<WorkspacesPageViewModel>(page.DataContext);
        });

    [Fact]
    public void AnOpenWorkspace_StaysOpen_WhileAnotherPageIsShown()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(PageHarness.Data("Dev tools"));
            await harness.LoadedPageAsync();

            harness.ViewModel.Navigation.SelectedItem = harness.ViewModel.Navigation.FooterItems[1];
            await WindowHarness.WaitUntilAsync(() => harness.ViewModel.Navigation.CurrentPage is SettingsPageView);
            harness.ViewModel.Navigation.SelectedItem = harness.ViewModel.Navigation.Items[0];
            await WindowHarness.WaitUntilAsync(() => harness.OpenPage is not null);

            Assert.Equal("Dev tools", Assert.Single(Assert.IsType<WorkspacePageViewModel>(harness.OpenPage!.DataContext).Groups).Name);
        });

    [Fact]
    public void TheTitleBar_ShowsTheIconAndTheTitle()
        => _fixture.Run(() =>
        {
            using WindowHarness harness = new();
            harness.Window.UpdateLayout();

            Assert.True(Part<Control>(harness, "PART_TitleBarIcon").IsEffectivelyVisible);
            Assert.NotNull(Assert.IsType<Image>(harness.Window.TitleBarIcon).Source);

            TextBlock title = Part<TextBlock>(harness, "PART_Title");
            Assert.True(title.IsEffectivelyVisible);
            Assert.Equal("Enigma Launchpad", title.Text);
        });

    [Fact]
    public void TheShell_HasTheNavigationBarOnTheLeft_AndNoOtherRegion()
        => _fixture.Run(() =>
        {
            using WindowHarness harness = new();

            NavigationView bar = Assert.IsType<NavigationView>(harness.Window.NavigationBar);
            Assert.Equal(Dock.Left, harness.Window.NavigationBarPlacement);
            Assert.Equal(NavigationDisplayMode.SmallIconWithTooltip, bar.DisplayMode);

            Assert.Null(harness.Window.MenuBar);
            Assert.Null(harness.Window.StatusBar);
            Assert.Null(harness.Window.RightPanel);
            Assert.False(Part<Control>(harness, "PART_RightPanelToggleButton").IsVisible);
        });

    [Fact]
    public void EveryEntryOfTheNavigationBar_HasItsNameForAScreenReader()
        => _fixture.Run(() =>
        {
            using WindowHarness harness = new();

            NavigationItem[] entries = [.. harness.ViewModel.Navigation.Items, .. harness.ViewModel.Navigation.FooterItems];

            Assert.Equal(["Workspaces", "Profiles", "Settings"], entries.Select(AutomationProperties.GetName));
        });

    [Fact]
    public void AnEntryChosenInTheNavigationBar_OpensItsPage_UnderTheProfileList()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            NavigationView bar = Assert.IsType<NavigationView>(harness.Window.NavigationBar);

            bar.SelectedItem = harness.ViewModel.Navigation.FooterItems[1];
            await WindowHarness.WaitUntilAsync(() => harness.ViewModel.Navigation.CurrentPage is SettingsPageView);
            await WindowHarness.SettleAsync();
            harness.Window.UpdateLayout();

            SettingsPageView page = harness.Window.GetVisualDescendants().OfType<SettingsPageView>().Single();
            ComboBox profiles = harness.Window.FindControl<ComboBox>("ProfileChoice") ?? throw new InvalidOperationException("No profile list.");
            Assert.True(profiles.IsEffectivelyVisible);
            Assert.True(Top(profiles, harness) + profiles.Bounds.Height <= Top(page, harness));
        });

    [Fact]
    public void AnOpenDialog_CoversTheNavigationBarAndTheProfileList()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            harness.Window.DialogHost.IsOpen = true;
            await WindowHarness.SettleAsync();
            harness.Window.UpdateLayout();

            foreach (Control? covered in new[] { harness.Window.NavigationBar as Control, harness.Window.FindControl<ComboBox>("ProfileChoice") })
            {
                Assert.NotNull(covered);
                Point centre = covered.TranslatePoint(new Point(covered.Bounds.Width / 2, covered.Bounds.Height / 2), harness.Window)
                    ?? throw new InvalidOperationException("Not in the window.");

                Visual hit = Assert.IsAssignableFrom<Visual>(harness.Window.InputHitTest(centre));
                Assert.Contains(harness.Window.DialogHost, hit.GetSelfAndVisualAncestors());
            }
        });

    private static T Part<T>(WindowHarness harness, string name)
        where T : Control
        => harness.Window.GetVisualDescendants().OfType<T>().Single(part => part.Name == name);

    private static double Top(Visual visual, WindowHarness harness)
        => visual.TranslatePoint(default, harness.Window)?.Y ?? throw new InvalidOperationException("Not in the window.");
}
