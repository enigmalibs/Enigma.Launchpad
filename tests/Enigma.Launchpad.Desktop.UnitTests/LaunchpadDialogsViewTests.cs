using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Controls.Editors;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Desktop.Services;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

/// <summary>
/// The dialogs on the real window's host: where the focus goes, and what happens when two are asked for at once.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class LaunchpadDialogsViewTests(HeadlessAvaloniaFixture fixture)
{
    [Theory]
    [InlineData("name")]
    [InlineData("shortcut")]
    [InlineData("workspace")]
    [InlineData("arguments")]
    public void AForm_OpensWithTheFocusInItsFirstField_NotOnItsButton(string form)
        => fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            ContentDialog host = harness.Window.DialogHost;
            Task answer = Show(form, harness.Provider.GetRequiredService<ILaunchpadDialogs>());

            await WindowHarness.WaitUntilAsync(() => Focused(harness) is TextEditor);

            TextEditor field = Assert.IsType<TextEditor>(Focused(harness));
            Assert.Same(((Control)host.Content!).FindDescendantOfType<TextEditor>(), field);

            await host.HideAsync();
            await answer;
        });

    [Fact]
    public void ADeleteQuestion_OpensWithTheFocusOnCancel()
        => fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            ContentDialog host = harness.Window.DialogHost;
            Task<bool> answer = harness.Provider.GetRequiredService<ILaunchpadDialogs>().ConfirmDeleteAsync("Delete?", "For good.", "Delete");

            await WindowHarness.WaitUntilAsync(() => host.IsOpen && Focused(harness) is Button);

            Assert.Equal("Cancel", Assert.IsType<Button>(Focused(harness)).Content);

            await host.HideAsync();
            Assert.False(await answer);
        });

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TwoQuestionsAtOnce_AreAskedInTurn_AndOnlyTheDeletionIsRed(bool deletionFirst)
        => fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            ContentDialog host = harness.Window.DialogHost;
            ILaunchpadDialogs dialogs = harness.Provider.GetRequiredService<ILaunchpadDialogs>();

            Task<bool> Ask(bool deletion)
                => deletion ? dialogs.ConfirmDeleteAsync("Delete?", "For good.", "Delete") : dialogs.ConfirmAsync("Replace?", "By another.", "Replace");

            Task<bool> first = Ask(deletionFirst);
            Task<bool> second = Ask(!deletionFirst);

            await WindowHarness.WaitUntilAsync(() => host.IsOpen);
            Assert.Equal(deletionFirst ? "Delete?" : "Replace?", host.Title);
            Assert.Equal(deletionFirst, host.Classes.Contains(LaunchpadDialogs.DangerClass));

            await host.HideAsync();
            Assert.False(await first);
            Assert.False(second.IsCompleted);

            await WindowHarness.WaitUntilAsync(() => host.IsOpen && Equals(host.Title, deletionFirst ? "Replace?" : "Delete?"));
            Assert.Equal(!deletionFirst, host.Classes.Contains(LaunchpadDialogs.DangerClass));

            await host.HideAsync();
            Assert.False(await second);
            Assert.DoesNotContain(LaunchpadDialogs.DangerClass, host.Classes);
        });

    private static Task Show(string form, ILaunchpadDialogs dialogs) => form switch
    {
        "name" => dialogs.PromptNameAsync("Rename", "Name", "Rename", "Tools", _ => null),
        "shortcut" => dialogs.EditShortcutAsync(ShortcutKind.Url, null),
        "workspace" => dialogs.EditWorkspaceAsync(null, []),
        _ => dialogs.PromptArgumentsAsync(PageHarness.Shortcut("Tool")),
    };

    private static IInputElement? Focused(WindowHarness harness) => harness.Window.FocusManager?.GetFocusedElement();
}
