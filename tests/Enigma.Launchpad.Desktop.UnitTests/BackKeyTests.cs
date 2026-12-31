using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Enigma.Launchpad.Desktop.Views;
using Enigma.Launchpad.Desktop.Views.Pages;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

/// <summary>
/// Alt+Left, which leaves the open workspace from anywhere in the window but a dialog.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class BackKeyTests
{
    private readonly HeadlessAvaloniaFixture _fixture;

    public BackKeyTests(HeadlessAvaloniaFixture fixture) => _fixture = fixture;

    [Fact]
    public void WithADialogOpen_TheWorkspaceStays_AndTheKeyWorksAgainOnceItCloses()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            WorkspacePageView page = await harness.LoadedPageAsync();
            page.FindControl<Button>("BackButton")!.Focus();
            harness.Window.HostDialog.Content = new TextBox();
            harness.Window.HostDialog.IsOpen = true;
            Dispatcher.UIThread.RunJobs();

            PressBack(harness.Window);
            Assert.NotNull(harness.OpenPage);

            harness.Window.HostDialog.IsOpen = false;
            Dispatcher.UIThread.RunJobs();

            PressBack(harness.Window);
            await WindowHarness.WaitUntilAsync(() => harness.OpenPage is null);
        });

    [Fact]
    public void WithTheFocusOutsideThePage_TheKeyStillGoesBack()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            await harness.LoadedPageAsync();
            harness.Window.Focusable = true;
            Assert.True(harness.Window.Focus());

            PressBack(harness.Window);

            await WindowHarness.WaitUntilAsync(() => harness.OpenPage is null);
        });

    private static void PressBack(MainWindow window)
    {
        window.KeyPress(Key.Left, RawInputModifiers.Alt, PhysicalKey.ArrowLeft, null);
        window.KeyRelease(Key.Left, RawInputModifiers.Alt, PhysicalKey.ArrowLeft, null);
        Dispatcher.UIThread.RunJobs();
    }
}
