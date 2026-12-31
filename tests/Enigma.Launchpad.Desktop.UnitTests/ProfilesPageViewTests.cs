using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Core.Validation;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Enigma.Launchpad.Desktop.ViewModels.Pages;
using Enigma.Launchpad.Desktop.Views.Pages;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

[Collection(HeadlessCollection.Name)]
public sealed class ProfilesPageViewTests
{
    private readonly HeadlessAvaloniaFixture _fixture;

    public ProfilesPageViewTests(HeadlessAvaloniaFixture fixture) => _fixture = fixture;

    [Fact]
    public void TheRailFooter_HoldsProfiles_ThenSettings()
        => _fixture.Run(() =>
        {
            using WindowHarness harness = new();

            Assert.Equal(["Profiles", "Settings"], harness.ViewModel.Navigation.FooterItems.Select(item => item.Header));
            Assert.Equal(typeof(ProfilesPageView), harness.ViewModel.Navigation.FooterItems[0].PageType);
            Assert.Equal(typeof(ProfilesPageViewModel), harness.ViewModel.Navigation.FooterItems[0].PageViewModelType);
        });

    [Fact]
    public void TheManageButton_OpensTheProfilesPage_WithACardPerProfile()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(PageHarness.WorkAndHome());
            await harness.LoadedPageAsync();
            Button manage = harness.Window.FindControl<Button>("ManageProfilesButton") ?? throw new InvalidOperationException("No manage button.");

            manage.Command?.Execute(manage.CommandParameter);
            await WindowHarness.WaitUntilAsync(() => harness.ViewModel.Navigation.CurrentPage is ProfilesPageView { DataContext: ProfilesPageViewModel { Profiles.Count: 2 } });
            await WindowHarness.SettleAsync();
            harness.Window.UpdateLayout();

            ProfilesPageView view = (ProfilesPageView)(harness.ViewModel.Navigation.CurrentPage ?? throw new InvalidOperationException("No page."));
            Assert.Same(harness.ViewModel.Navigation.FooterItems[0], harness.ViewModel.Navigation.SelectedItem);

            Border[] cards = view.GetVisualDescendants().OfType<Border>().Where(border => border.Classes.Contains("profileCard")).ToArray();
            Assert.Equal(2, cards.Length);
            Assert.Contains("active", cards[0].Classes);
            Assert.DoesNotContain("active", cards[1].Classes);

            Border[] badges = view.GetVisualDescendants().OfType<Border>().Where(border => border.Classes.Contains("activeBadge")).ToArray();
            Assert.Equal([true, false], badges.Select(badge => badge.IsVisible));
            Assert.Equal(Colors.White, Assert.IsAssignableFrom<ISolidColorBrush>(Assert.IsType<TextBlock>(badges[0].Child).Foreground).Color);
        });

    [Fact]
    public void ALongName_IsShortened_AndLeavesTheBadgeAndTheMenuInsideTheCard()
        => _fixture.RunAsync(async () =>
        {
            string name = new('W', ShortcutValidator.MaxNameLength);
            Profile profile = Profile.Create(name);
            using WindowHarness harness = new(new LaunchpadData(LaunchpadData.CurrentVersion, profile.Id, [profile, Profile.Create("Home")]));
            harness.Window.Width = harness.Window.MinWidth;
            await harness.LoadedPageAsync();
            harness.ViewModel.Navigation.SelectedItem = harness.ViewModel.Navigation.FooterItems[0];
            await WindowHarness.WaitUntilAsync(() => harness.ViewModel.Navigation.CurrentPage is ProfilesPageView { DataContext: ProfilesPageViewModel { Profiles.Count: 2 } });
            await WindowHarness.SettleAsync();
            harness.Window.UpdateLayout();

            ProfilesPageView view = (ProfilesPageView)(harness.ViewModel.Navigation.CurrentPage ?? throw new InvalidOperationException("No page."));
            Border card = view.GetVisualDescendants().OfType<Border>().First(border => border.Classes.Contains("profileCard"));
            TextBlock text = card.GetVisualDescendants().OfType<TextBlock>().Single(block => block.Text == name);
            Border badge = card.GetVisualDescendants().OfType<Border>().Single(border => border.Classes.Contains("activeBadge"));
            Button actions = card.GetVisualDescendants().OfType<Button>().Single(button => AutomationProperties.GetName(button) == "Profile actions");

            Assert.True(badge.Bounds.Width > 0);
            Assert.True(RightOf(text, card) <= LeftOf(badge, card), "The badge is over the name.");
            Assert.True(RightOf(badge, card) <= LeftOf(actions, card), "The badge is under the menu button.");
            Assert.True(RightOf(actions, card) <= card.Bounds.Width, "The menu button is outside the card.");
            Assert.Equal(name, ToolTip.GetTip(text));
        });

    [Fact]
    public void AShortName_HasItsBadgeRightAfterIt()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(PageHarness.WorkAndHome());
            await harness.LoadedPageAsync();
            harness.ViewModel.Navigation.SelectedItem = harness.ViewModel.Navigation.FooterItems[0];
            await WindowHarness.WaitUntilAsync(() => harness.ViewModel.Navigation.CurrentPage is ProfilesPageView { DataContext: ProfilesPageViewModel { Profiles.Count: 2 } });
            await WindowHarness.SettleAsync();
            harness.Window.UpdateLayout();

            ProfilesPageView view = (ProfilesPageView)(harness.ViewModel.Navigation.CurrentPage ?? throw new InvalidOperationException("No page."));
            Border card = view.GetVisualDescendants().OfType<Border>().First(border => border.Classes.Contains("profileCard"));
            TextBlock text = card.GetVisualDescendants().OfType<TextBlock>().Single(block => block.Text == "Work");
            Border badge = card.GetVisualDescendants().OfType<Border>().Single(border => border.Classes.Contains("activeBadge"));

            Assert.Equal(RightOf(text, card) + 8, LeftOf(badge, card), 1);
        });

    [Fact]
    public void ACardsMenu_OffersExportAndImport_BetweenTheCopyAndTheMoves()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(PageHarness.WorkAndHome());
            await harness.LoadedPageAsync();
            harness.ViewModel.Navigation.SelectedItem = harness.ViewModel.Navigation.FooterItems[0];
            await WindowHarness.WaitUntilAsync(() => harness.ViewModel.Navigation.CurrentPage is ProfilesPageView { DataContext: ProfilesPageViewModel { Profiles.Count: 2 } });
            await WindowHarness.SettleAsync();
            harness.Window.UpdateLayout();

            ProfilesPageView view = (ProfilesPageView)(harness.ViewModel.Navigation.CurrentPage ?? throw new InvalidOperationException("No page."));
            Button actions = view.GetVisualDescendants().OfType<Button>().First(button => AutomationProperties.GetName(button) == "Profile actions");
            MenuFlyout menu = Assert.IsType<MenuFlyout>(actions.Flyout);

            string[] entries = menu.Items.Select(item => item is MenuItem entry ? entry.Header?.ToString() ?? string.Empty : "—").ToArray();
            Assert.Equal(["Rename…", "Duplicate…", "—", "Export…", "Import…", "—", "Move up", "Move down", "—", "Delete…"], entries);
        });

    private static double LeftOf(Visual control, Visual card) => EdgeOf(control, card, 0);

    private static double RightOf(Visual control, Visual card) => EdgeOf(control, card, control.Bounds.Width);

    private static double EdgeOf(Visual control, Visual card, double x)
        => control.TranslatePoint(new Point(x, 0), card)?.X ?? throw new InvalidOperationException("Not in the card.");
}
