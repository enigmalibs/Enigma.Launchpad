using System;
using System.Linq;
using System.Threading.Tasks;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Core.Validation;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Enigma.Launchpad.Desktop.ViewModels.Pages;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

/// <summary>
/// An icon found after its page was closed, or after the workspace changed: it is kept, and nothing else changes.
/// </summary>
public sealed class LateIconTests
{
    private const string Slow = "https://slow.example.com/";

    [Fact]
    public async Task AnIconFoundAfterThePageWasClosed_IsKept_AndUndoesNothingDoneSince()
    {
        PageHarness harness = Harness(PageHarness.Shortcut("Slow", Slow), PageHarness.Shortcut("Old", "https://old.example.com/"));
        WorkspacesPageViewModel page = await OpenAsync(harness);

        page.OpenWorkspace!.BackCommand.Execute(null);
        page.Workspaces[0].OpenCommand.Execute(null);
        GroupViewModel links = page.OpenWorkspace!.Groups[0];
        harness.Dialogs.ConfirmAnswers.Enqueue(true);
        await links.Shortcuts[1].DeleteCommand.ExecuteAsync(null);
        harness.Dialogs.ShortcutAnswers.Enqueue(PageHarness.Shortcut("New", "https://new.example.com/"));
        await links.AddShortcutCommand.ExecuteAsync(null);

        harness.Icons.Release(Slow, new StubImage());

        Shortcut[] saved = await SavedAsync(harness);
        Assert.Equal(["Slow", "New"], saved.Select(shortcut => shortcut.Name));
        Assert.Equal(FakeShortcutIcons.FoundIcon(Slow), saved[0].Icon);
    }

    [Fact]
    public async Task AnIconFoundAfterAnotherProfileWasPutInUse_IsKeptInItsOwn()
    {
        Profile work = Profile.Create("Work").With(ShortcutKind.Url, [new ShortcutGroup(Guid.NewGuid(), "Links", ShortcutKind.Url, [PageHarness.Shortcut("Slow", Slow)])]);
        Profile home = Profile.Create("Home");
        PageHarness harness = new(new LaunchpadData(LaunchpadData.CurrentVersion, work.Id, [work, home]), ShortcutKind.Url);
        await OpenAsync(harness);

        harness.Session.SwitchProfile(home.Id);
        harness.Icons.Release(Slow, new StubImage());
        await harness.Session.FlushAsync();

        LaunchpadData saved = harness.Store.LastSaved!;
        Assert.Equal(home.Id, saved.ActiveProfileId);
        Assert.Equal(FakeShortcutIcons.FoundIcon(Slow), saved.FindProfile(work.Id)!.Workspaces[0].Groups[0].Shortcuts[0].Icon);
    }

    [Fact]
    public async Task AnImageChosenMeanwhile_IsNotReplacedByTheIconFound()
    {
        PageHarness harness = Harness(PageHarness.Shortcut("Slow", Slow));
        WorkspacesPageViewModel page = await OpenAsync(harness);
        page.OpenWorkspace!.BackCommand.Execute(null);
        page.Workspaces[0].OpenCommand.Execute(null);
        ShortcutViewModel tile = page.OpenWorkspace!.Groups[0].Shortcuts[0];
        ShortcutIcon chosen = new("chosen", IsCustom: true);
        harness.Dialogs.ShortcutAnswers.Enqueue(tile.Model with { Icon = chosen });
        await tile.EditCommand.ExecuteAsync(null);

        harness.Icons.Release(Slow, new StubImage());

        Assert.Equal(chosen, Assert.Single(await SavedAsync(harness)).Icon);
        Assert.Equal(chosen, tile.Model.Icon);
    }

    [Fact]
    public async Task AClosedPage_NeverSavesItsGroups()
    {
        PageHarness harness = Harness(PageHarness.Shortcut("Slow", Slow));
        WorkspacesPageViewModel page = await OpenAsync(harness);
        WorkspacePageViewModel closed = page.OpenWorkspace!;

        closed.BackCommand.Execute(null);
        closed.Groups[0].IsExpanded = false;
        await harness.Session.FlushAsync();

        Assert.Empty(harness.Store.Saved);
    }

    [Fact]
    public async Task IconsAnsweredWhileTheGroupsAreRead_AreAllSaved_AndNoGroupIsLost()
    {
        PageHarness harness = new(PageHarness.WithShortcuts(
            ShortcutKind.Url,
            ("First", [PageHarness.Shortcut("A", "https://a.example.com/")]),
            ("Second", [PageHarness.Shortcut("B", "https://b.example.com/")])), ShortcutKind.Url);
        harness.Icons.Answer = _ => new StubImage();

        await harness.LoadAsync();

        ShortcutGroup[] saved = await harness.SavedGroupsAsync();
        Assert.Equal(["First", "Second"], saved.Select(group => group.Name));
        Assert.All(saved, group => Assert.NotNull(Assert.Single(group.Shortcuts).Icon), throwIfEmpty: true);
    }

    private static PageHarness Harness(params Shortcut[] links)
        => new(PageHarness.WithShortcuts(ShortcutKind.Url, ("Links", links)), ShortcutKind.Url);

    /// <summary>
    /// Opens the first workspace through the page holding them all, with every icon still being looked up.
    /// </summary>
    private static async Task<WorkspacesPageViewModel> OpenAsync(PageHarness harness)
    {
        harness.Icons.Hold = true;
        WorkspacesPageViewModel page = new(harness.Session, new ShortcutValidator(), harness.Dialogs, harness.Actions, harness.Icons, harness.Notifications);
        await page.OnAppearingAsync();
        page.Workspaces[0].OpenCommand.Execute(null);
        return page;
    }

    private static async Task<Shortcut[]> SavedAsync(PageHarness harness)
    {
        await harness.Session.FlushAsync();
        return [.. harness.Store.LastSaved!.ActiveProfile.Workspaces[0].Groups[0].Shortcuts];
    }
}
