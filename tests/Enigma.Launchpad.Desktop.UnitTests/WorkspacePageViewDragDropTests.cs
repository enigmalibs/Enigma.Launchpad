using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Media;
using Avalonia.VisualTree;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Desktop.Controls;
using Enigma.Launchpad.Desktop.DragAndDrop;
using Enigma.Launchpad.Desktop.Services;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Enigma.Launchpad.Desktop.ViewModels.Pages;
using Enigma.Launchpad.Desktop.Views.Pages;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

/// <summary>
/// Drops simulated on the real page, through the headless platform: the view must find what is under the
/// pointer, show where the item would land, and hand the drop to the ViewModel.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class WorkspacePageViewDragDropTests
{
    private readonly HeadlessAvaloniaFixture _fixture;

    public WorkspacePageViewDragDropTests(HeadlessAvaloniaFixture fixture) => _fixture = fixture;

    [Fact]
    public void ATileDraggedOntoAnotherGroup_ShowsWhereItLands_ThenMovesThere()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("Dev", ["A", "B"]), ("Tools", ["X", "Y"])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            ShortcutViewModel a = page.Groups[0].Shortcuts[0];
            ShortcutViewModel y = page.Groups[1].Shortcuts[1];
            Control tile = Tile(view, y);
            Point rightHalf = At(harness, tile, tile.Bounds.Width - 10, tile.Bounds.Height / 2);
            DataTransfer data = Carrying(WorkspacePageView.ShortcutFormat, ShortcutKind.Application, a.Id);

            harness.Window.DragDrop(rightHalf, RawDragEventType.DragEnter, data, DragDropEffects.Move, RawInputModifiers.None);
            harness.Window.DragDrop(rightHalf, RawDragEventType.DragOver, data, DragDropEffects.Move, RawInputModifiers.None);

            Assert.True(y.IsDropAfter);

            harness.Window.DragDrop(rightHalf, RawDragEventType.Drop, data, DragDropEffects.Move, RawInputModifiers.None);

            Assert.Equal(["B"], page.Groups[0].Shortcuts.Select(shortcut => shortcut.Name));
            Assert.Equal(["X", "Y", "A"], page.Groups[1].Shortcuts.Select(shortcut => shortcut.Name));
            Assert.Equal(DropHint.None, y.DropHint);

            ILaunchpadSession session = harness.Provider.GetRequiredService<ILaunchpadSession>();
            await session.FlushAsync();
            Assert.Equal(["X", "Y", "A"], session.GroupsOf(ShortcutKind.Application)[1].Shortcuts.Select(shortcut => shortcut.Name));
        });

    [Fact]
    public void ATileDraggedOverAGroupsHeader_LandsAtTheGroupsEnd()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("Dev", ["A", "B"]), ("Tools", ["X"])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            GroupViewModel tools = page.Groups[1];
            Control name = view.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Classes.Contains("groupName") && text.Text == "Tools");
            Point point = At(harness, name, 2, name.Bounds.Height / 2);
            DataTransfer data = Carrying(WorkspacePageView.ShortcutFormat, ShortcutKind.Application, page.Groups[0].Shortcuts[0].Id);

            harness.Window.DragDrop(point, RawDragEventType.DragEnter, data, DragDropEffects.Move, RawInputModifiers.None);
            harness.Window.DragDrop(point, RawDragEventType.DragOver, data, DragDropEffects.Move, RawInputModifiers.None);

            // The group's end, drawn where the tile goes: a dashed tile after its last one.
            Assert.True(tools.Shortcuts[0].IsDropAfter);
            Assert.True(Placeholder(view, tools.Shortcuts[0], "after").IsVisible);
            Assert.Equal(DropHint.None, tools.DropHint);

            harness.Window.DragDrop(point, RawDragEventType.Drop, data, DragDropEffects.Move, RawInputModifiers.None);

            Assert.Equal(["X", "A"], tools.Shortcuts.Select(shortcut => shortcut.Name));
        });

    [Fact]
    public void AGroupDraggedOntoTheTopHalfOfAnother_LandsAboveIt()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("A", []), ("B", []), ("C", [])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            GroupViewModel first = page.Groups[0];
            Control card = view.GetVisualDescendants().OfType<Border>().Single(border => border.Classes.Contains("groupCard") && border.DataContext == first);
            Point topHalf = At(harness, card, card.Bounds.Width / 2, 4);
            DataTransfer data = Carrying(WorkspacePageView.GroupFormat, ShortcutKind.Application, page.Groups[2].Id);

            harness.Window.DragDrop(topHalf, RawDragEventType.DragEnter, data, DragDropEffects.Move, RawInputModifiers.None);
            harness.Window.DragDrop(topHalf, RawDragEventType.DragOver, data, DragDropEffects.Move, RawInputModifiers.None);

            Assert.True(first.IsDropBefore);

            harness.Window.DragDrop(topHalf, RawDragEventType.Drop, data, DragDropEffects.Move, RawInputModifiers.None);

            Assert.Equal(["C", "A", "B"], page.Groups.Select(group => group.Name));
        });

    [Fact]
    public void AGroupDragged_OpensADashedGapThatMakesRoom_AndTheGapStaysPutUnderThePointer()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("A", []), ("B", []), ("C", []), ("D", [])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            GroupViewModel b = page.Groups[1];
            Control card = Card(view, b);
            Point topOfB = At(harness, card, card.Bounds.Width / 2, 4);
            double top = At(harness, card, 0, 0).Y;
            DataTransfer data = Carrying(WorkspacePageView.GroupFormat, ShortcutKind.Application, page.Groups[3].Id);

            Raise(harness, topOfB, RawDragEventType.DragEnter, data);
            Raise(harness, topOfB, RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            // D takes the whole line: so does its gap, 48 pixels high, on a line of its own above B.
            ColumnFlowPanel panel = Cards(view);
            Rect gap = Assert.NotNull(panel.GapBounds);
            Assert.True(b.IsDropBefore);
            Assert.Equal((3, 0, panel.Bounds.Width, 48), (b.GapBefore, gap.Left, gap.Width, gap.Height));
            Assert.True(At(harness, card, 0, 0).Y >= top + gap.Height);

            // B has moved down out from under the pointer, which is now over the dashed bar: the gap stays.
            Raise(harness, topOfB, RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            Assert.True(b.IsDropBefore);
            Assert.All(page.Groups.Where(group => group != b), group => Assert.Equal(DropHint.None, group.DropHint));

            Raise(harness, topOfB, RawDragEventType.Drop, data);

            Assert.Equal(["A", "D", "B", "C"], page.Groups.Select(group => group.Name));
            harness.Window.UpdateLayout();
            Assert.Null(panel.GapBounds);
        });

    [Fact]
    public void AOneThirdGroup_DraggedOverTheRightHalfOfAnother_OpensAThirdWideGapBesideIt_AndLandsThereOnItsLine()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Widths(("A", GroupWidth.OneThird), ("B", GroupWidth.OneThird), ("C", GroupWidth.Full), ("D", GroupWidth.OneThird)));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            ColumnFlowPanel panel = Cards(view);
            GroupViewModel b = page.Groups[1];
            Control cardA = Card(view, page.Groups[0]);
            Point rightOfA = At(harness, cardA, cardA.Bounds.Width - 10, cardA.Bounds.Height / 2);
            Rect bBefore = In(panel, Card(view, b));
            DataTransfer data = Carrying(WorkspacePageView.GroupFormat, ShortcutKind.Application, page.Groups[3].Id);

            Raise(harness, rightOfA, RawDragEventType.DragEnter, data);
            Raise(harness, rightOfA, RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            // The gap between A and B is B's, a third wide: B moves on to the line's last column.
            Rect gap = Assert.NotNull(panel.GapBounds);
            Assert.True(b.IsDropBefore);
            Assert.Equal(1, b.GapBefore);
            Assert.Equal((bBefore.Left, bBefore.Top, bBefore.Width), (gap.Left, gap.Top, gap.Width));
            Rect bOpen = In(panel, Card(view, b));
            Assert.Equal(bBefore.Top, bOpen.Top);
            Assert.True(bOpen.Left > gap.Right);

            // B has moved from under its old place: the pointer, still over A's right half, keeps the gap.
            Raise(harness, rightOfA, RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            Assert.True(b.IsDropBefore);
            Assert.Single(page.Groups, group => group.DropHint != DropHint.None);

            Raise(harness, rightOfA, RawDragEventType.Drop, data);
            harness.Window.UpdateLayout();

            Assert.Equal(["A", "D", "B", "C"], page.Groups.Select(group => group.Name));
            Assert.Equal(In(panel, cardA).Top, In(panel, Card(view, page.Groups[1])).Top);
            Assert.Null(panel.GapBounds);
        });

    [Theory]
    [InlineData("left of A", new[] { "D", "A", "B", "C" })]
    [InlineData("end of the line", new[] { "A", "B", "D", "C" })]
    [InlineData("above the cards", new[] { "D", "A", "B", "C" })]
    public void AOneThirdGroup_LandsInTheGapUnderThePointer(string where, string[] expected)
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Widths(("A", GroupWidth.OneThird), ("B", GroupWidth.OneThird), ("C", GroupWidth.Full), ("D", GroupWidth.OneThird)));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            ColumnFlowPanel panel = Cards(view);
            Rect cardA = In(panel, Card(view, page.Groups[0]));
            Point point = where switch
            {
                "left of A" => new Point(cardA.Left + 10, cardA.Center.Y),
                "end of the line" => new Point(panel.Bounds.Width - 10, cardA.Center.Y),
                _ => new Point(cardA.Left + 10, -40),
            };
            DataTransfer data = Carrying(WorkspacePageView.GroupFormat, ShortcutKind.Application, page.Groups[3].Id);

            // Resolved where the page would resolve it, whatever is under that point: above the cards is the page's header.
            Assert.True(view.Resolve(data, panel, visual => panel.TranslatePoint(point, visual) ?? default, drop: false));
            Assert.Single(page.Groups, group => group.DropHint != DropHint.None);

            Assert.True(view.Resolve(data, panel, visual => panel.TranslatePoint(point, visual) ?? default, drop: true));

            Assert.Equal(expected, page.Groups.Select(group => group.Name));
        });

    [Fact]
    public void AFullWidthGroup_DraggedBetweenTwoOfALine_OpensAFullWidthGapOnALineOfItsOwn_AndLandsBetweenThem()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Widths(("A", GroupWidth.OneThird), ("B", GroupWidth.OneThird), ("C", GroupWidth.OneThird), ("D", GroupWidth.Full)));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            ColumnFlowPanel panel = Cards(view);
            Control cardA = Card(view, page.Groups[0]);
            Point rightOfA = At(harness, cardA, cardA.Bounds.Width - 10, cardA.Bounds.Height / 2);
            DataTransfer data = Carrying(WorkspacePageView.GroupFormat, ShortcutKind.Application, page.Groups[3].Id);

            Raise(harness, rightOfA, RawDragEventType.DragEnter, data);
            Raise(harness, rightOfA, RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            Rect gap = Assert.NotNull(panel.GapBounds);
            Assert.Equal(3, page.Groups[1].GapBefore);
            Assert.Equal((0, panel.Bounds.Width), (gap.Left, gap.Width));
            Assert.True(gap.Top > In(panel, cardA).Bottom);
            Assert.True(In(panel, Card(view, page.Groups[1])).Top > gap.Bottom);

            Raise(harness, rightOfA, RawDragEventType.Drop, data);

            Assert.Equal(["A", "D", "B", "C"], page.Groups.Select(group => group.Name));
        });

    [Fact]
    public void ADraggedOneThirdGroupsCopy_IsAsWideAsItsCard_AndFollowsThePointerBothWays_InsideTheCards()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Widths(("A", GroupWidth.Full), ("B", GroupWidth.OneThird)));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            ColumnFlowPanel panel = Cards(view);
            Canvas layer = Layer(view);
            ContentControl copy = Copy(view, "GroupGhost");
            Control cardA = Card(view, page.Groups[0]);
            double widthOfB = Card(view, page.Groups[1]).Bounds.Width;
            Point middle = At(harness, cardA, cardA.Bounds.Width / 2, cardA.Bounds.Height / 2);
            DataTransfer data = Carrying(WorkspacePageView.GroupFormat, ShortcutKind.Application, page.Groups[1].Id);

            Raise(harness, middle, RawDragEventType.DragEnter, data);
            Raise(harness, middle, RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            Assert.True(copy.IsVisible);
            Assert.Equal(widthOfB, copy.Bounds.Width, 3);
            Assert.True(copy.Bounds.Width < panel.Bounds.Width / 2);

            double left = Canvas.GetLeft(copy);
            double top = Canvas.GetTop(copy);

            Raise(harness, new Point(middle.X + 50, middle.Y + 30), RawDragEventType.DragOver, data);

            Assert.Equal(left + 50, Canvas.GetLeft(copy), 3);
            Assert.Equal(top + 30, Canvas.GetTop(copy), 3);

            // Far to the right, it stops at the cards' right edge.
            Raise(harness, At(harness, layer, layer.Bounds.Width - 1, middle.Y), RawDragEventType.DragOver, data);

            double cardsRight = panel.TranslatePoint(new Point(panel.Bounds.Width, 0), layer)!.Value.X;
            Assert.Equal(cardsRight - copy.Bounds.Width, Canvas.GetLeft(copy), 3);
        });

    [Fact]
    public void AGroupDraggedNextToItsOwnPlace_OpensNothing_AndIsNotRefused()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("A", []), ("B", []), ("C", [])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            GroupViewModel b = page.Groups[1];
            Control card = Card(view, b);
            DataTransfer data = Carrying(WorkspacePageView.GroupFormat, ShortcutKind.Application, b.Id);

            foreach (double y in new[] { 4, card.Bounds.Height - 4 })
            {
                Point point = new(card.Bounds.Width / 2, y);

                Assert.True(view.Resolve(data, card, visual => card.TranslatePoint(point, visual) ?? default, drop: false));
                Assert.All(page.Groups, group => Assert.Equal(DropHint.None, group.DropHint));
            }

            Assert.True(view.Resolve(data, card, visual => card.TranslatePoint(new Point(10, 4), visual) ?? default, drop: true));
            Assert.Equal(["A", "B", "C"], page.Groups.Select(group => group.Name));
        });

    [Fact]
    public void ATileDragged_OpensADashedTileThatMakesRoom()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("Dev", ["A", "B", "C"])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            ShortcutViewModel b = page.Groups[0].Shortcuts[1];
            Control tileA = Tile(view, page.Groups[0].Shortcuts[0]);
            Control tileB = Tile(view, b);
            Point leftOfB = At(harness, tileB, 0, 0);
            Point rightHalfOfA = At(harness, tileA, tileA.Bounds.Width - 10, tileA.Bounds.Height / 2);
            DataTransfer data = Carrying(WorkspacePageView.ShortcutFormat, ShortcutKind.Application, page.Groups[0].Shortcuts[2].Id);

            Raise(harness, rightHalfOfA, RawDragEventType.DragEnter, data);
            Raise(harness, rightHalfOfA, RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            // Within a line, the gap between A and B is B's: the dashed tile opens in front of B, which moves on.
            Panel dashed = Placeholder(view, b, "before");
            Assert.True(b.IsDropBefore);
            Assert.True(dashed.IsVisible);
            Assert.Equal(tileA.Bounds.Width, dashed.Bounds.Width);
            Assert.NotEqual(leftOfB, At(harness, tileB, 0, 0));

            Raise(harness, rightHalfOfA, RawDragEventType.Drop, data);

            Assert.Equal(["A", "C", "B"], page.Groups[0].Shortcuts.Select(shortcut => shortcut.Name));
        });

    [Fact]
    public void ADashedTileOpenedAtTheEndOfALine_StaysThereWhenItsTileWrapsAway()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("Dev", ["A", "B", "C", "D", "E", "F", "G", "H"]), ("Tools", ["X"])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            ShortcutViewModel[] dev = [.. page.Groups[0].Shortcuts];
            double firstLine = At(harness, Tile(view, dev[0]), 0, 0).Y;
            ShortcutViewModel lineEnd = dev.TakeWhile(shortcut => At(harness, Tile(view, shortcut), 0, 0).Y == firstLine).Last();
            Assert.NotEqual(dev[^1], lineEnd);
            Control tile = Tile(view, lineEnd);
            Point rightHalf = At(harness, tile, tile.Bounds.Width - 10, tile.Bounds.Height / 2);
            DataTransfer data = Carrying(WorkspacePageView.ShortcutFormat, ShortcutKind.Application, page.Groups[1].Shortcuts[0].Id);

            Raise(harness, rightHalf, RawDragEventType.DragEnter, data);
            Raise(harness, rightHalf, RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            Assert.True(lineEnd.IsDropAfter);
            Assert.True(At(harness, tile, 0, 0).Y > firstLine);

            // The tile and its dashed tile went down a line, leaving the pointer over the first line's empty end.
            Raise(harness, rightHalf, RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            Assert.True(lineEnd.IsDropAfter);
            Assert.Single(page.Groups.SelectMany(group => group.Shortcuts), shortcut => shortcut.DropHint != DropHint.None);
            Assert.Equal(DropHint.None, page.Groups[0].DropHint);
        });

    [Fact]
    public void AGroupShowingNoTile_ReceivingOne_IsFramedInDashes()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("Dev", ["A"]), ("Tools", [])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            GroupViewModel tools = page.Groups[1];
            Control card = Card(view, tools);
            Point point = At(harness, card, card.Bounds.Width / 2, card.Bounds.Height / 2);
            DataTransfer data = Carrying(WorkspacePageView.ShortcutFormat, ShortcutKind.Application, page.Groups[0].Shortcuts[0].Id);

            Raise(harness, point, RawDragEventType.DragEnter, data);
            Raise(harness, point, RawDragEventType.DragOver, data);

            Assert.True(tools.IsDropInside);
            Assert.True(view.GetVisualDescendants().OfType<Rectangle>().Single(frame => frame.Classes.Contains("dropFrame") && frame.DataContext == tools).IsVisible);

            Raise(harness, point, RawDragEventType.Drop, data);

            Assert.Equal(["A"], tools.Shortcuts.Select(shortcut => shortcut.Name));
            Assert.False(tools.IsDropInside);
        });

    [Fact]
    public void ATileDraggedNextToItsOwnPlace_OpensNothing_AndIsNotRefused()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("Dev", ["A", "B"])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            ShortcutViewModel a = page.Groups[0].Shortcuts[0];
            Control tileA = Tile(view, a);
            Control tileB = Tile(view, page.Groups[0].Shortcuts[1]);
            DataTransfer data = Carrying(WorkspacePageView.ShortcutFormat, ShortcutKind.Application, a.Id);

            foreach ((Control tile, double x) in new[] { (tileA, 10.0), (tileA, tileA.Bounds.Width - 10), (tileB, 10.0) })
            {
                Point point = new(x, tile.Bounds.Height / 2);

                Assert.True(view.Resolve(data, tile, visual => tile.TranslatePoint(point, visual) ?? default, drop: false));
                Assert.All(page.Groups[0].Shortcuts, shortcut => Assert.Equal(DropHint.None, shortcut.DropHint));
                Assert.Equal(DropHint.None, page.Groups[0].DropHint);
            }
        });

    [Fact]
    public void ADraggedTile_IsCarriedUnderThePointer_InBothDirections_NeitherFadedNorOpened()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("Dev", ["A", "B"]), ("Tools", ["X"])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            ShortcutViewModel a = page.Groups[0].Shortcuts[0];
            a.IsDragging = true;
            Canvas layer = Layer(view);
            ContentControl copy = Copy(view, "TileGhost");
            Point middle = new(layer.Bounds.Width / 2, layer.Bounds.Height / 2);
            DataTransfer data = Carrying(WorkspacePageView.ShortcutFormat, ShortcutKind.Application, a.Id);

            Raise(harness, At(harness, layer, middle.X, middle.Y), RawDragEventType.DragEnter, data);
            Raise(harness, At(harness, layer, middle.X, middle.Y), RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            // A drag the page did not start holds the copy by its middle.
            Assert.True(copy.IsVisible);
            Assert.Same(a, copy.Content);
            Assert.Equal(middle.X - (copy.Bounds.Width / 2), Canvas.GetLeft(copy), 3);
            Assert.Equal(middle.Y - (copy.Bounds.Height / 2), Canvas.GetTop(copy), 3);
            Assert.Equal(Tile(view, page.Groups[0].Shortcuts[1]).Bounds.Width, copy.Bounds.Width);
            Assert.Contains(copy.GetVisualDescendants().OfType<ContentPresenter>(), presenter => presenter.BoxShadow == BoxShadows.Parse("0 6 18 0 #50000000"));
            Assert.False(Copy(view, "GroupGhost").IsVisible);

            Button tile = copy.GetVisualDescendants().OfType<Button>().First(button => button.Classes.Contains("tile"));
            Button original = view.GetVisualDescendants().OfType<Button>()
                .Single(button => button.Classes.Contains("tile") && (button.DataContext == a) && !copy.IsVisualAncestorOf(button));
            Assert.Equal(1, tile.Opacity);
            Assert.Equal(0.45, original.Opacity, 3);
            Assert.All(copy.GetVisualDescendants().OfType<Panel>().Where(panel => panel.Classes.Contains("placeholder")), panel => Assert.False(panel.IsVisible));

            double left = Canvas.GetLeft(copy);
            double top = Canvas.GetTop(copy);

            Raise(harness, At(harness, layer, middle.X + 37, middle.Y + 23), RawDragEventType.DragOver, data);

            Assert.Equal(left + 37, Canvas.GetLeft(copy), 3);
            Assert.Equal(top + 23, Canvas.GetTop(copy), 3);
        });

    [Theory]
    [InlineData(Key.Enter, PhysicalKey.Enter)]
    [InlineData(Key.Space, PhysicalKey.Space)]
    public void AKeyOnATile_RightAfterADrag_OpensIt(Key key, PhysicalKey physicalKey)
        => _fixture.RunAsync(async () =>
        {
            RecordingShortcutActions actions = new();
            using WindowHarness harness = new(Data(("Dev", ["A", "B"])), services => services.AddSingleton<IShortcutActions>(actions));
            WorkspacePageView view = await harness.LoadedPageAsync();
            Control tile = Tile(view, ((WorkspacePageViewModel)view.DataContext!).Groups[0].Shortcuts[0]);

            await DragAsync(harness, tile);
            tile.Focus();
            harness.Window.KeyPress(key, RawInputModifiers.None, physicalKey, null);
            harness.Window.KeyRelease(key, RawInputModifiers.None, physicalKey, null);

            Assert.Equal("A", Assert.Single(actions.Performed).Shortcut.Name);
        });

    [Fact]
    public void TheClickThatEndsADrag_OpensNothing_AndTheNextOneDoes()
        => _fixture.RunAsync(async () =>
        {
            RecordingShortcutActions actions = new();
            using WindowHarness harness = new(Data(("Dev", ["A", "B"])), services => services.AddSingleton<IShortcutActions>(actions));
            WorkspacePageView view = await harness.LoadedPageAsync();
            Control tile = Tile(view, ((WorkspacePageViewModel)view.DataContext!).Groups[0].Shortcuts[0]);
            Point point = At(harness, tile, 20, 20);

            await DragAsync(harness, tile);
            harness.Window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            Assert.IsAssignableFrom<IInvokeProvider>(ControlAutomationPeer.CreatePeerForElement(tile)).Invoke();

            Assert.Empty(actions.Performed);

            harness.Window.MouseDown(point, MouseButton.Left);
            harness.Window.MouseUp(point, MouseButton.Left);

            Assert.Single(actions.Performed);
        });

    [Fact]
    public void ADraggedTilesCopy_StaysInsideTheLayer()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("Dev", ["A", "B"])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            Canvas layer = Layer(view);
            ContentControl copy = Copy(view, "TileGhost");
            DataTransfer data = Carrying(WorkspacePageView.ShortcutFormat, ShortcutKind.Application, page.Groups[0].Shortcuts[0].Id);

            Raise(harness, At(harness, layer, 2, 2), RawDragEventType.DragEnter, data);
            Raise(harness, At(harness, layer, 2, 2), RawDragEventType.DragOver, data);

            Assert.Equal(0, Canvas.GetLeft(copy));
            Assert.Equal(0, Canvas.GetTop(copy));

            Raise(harness, At(harness, layer, layer.Bounds.Width - 2, layer.Bounds.Height - 2), RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            Assert.Equal(layer.Bounds.Width - copy.Bounds.Width, Canvas.GetLeft(copy), 3);
            Assert.Equal(layer.Bounds.Height - copy.Bounds.Height, Canvas.GetTop(copy), 3);
        });

    [Fact]
    public void ADraggedGroup_IsCarriedAsItsHeader_AlignedWithTheCards_UpAndDownOnly()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("A", ["One", "Two"]), ("B", []), ("C", ["Three"])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            GroupViewModel c = page.Groups[2];
            Control card = Card(view, page.Groups[0]);
            Canvas layer = Layer(view);
            ContentControl copy = Copy(view, "GroupGhost");
            Point point = At(harness, card, card.Bounds.Width / 2, card.Bounds.Height / 2);
            DataTransfer data = Carrying(WorkspacePageView.GroupFormat, ShortcutKind.Application, c.Id);

            Raise(harness, point, RawDragEventType.DragEnter, data);
            Raise(harness, point, RawDragEventType.DragOver, data);
            harness.Window.UpdateLayout();

            Assert.True(copy.IsVisible);
            Assert.Same(c, copy.Content);
            Assert.False(Copy(view, "TileGhost").IsVisible);
            Assert.Equal(card.TranslatePoint(default, layer)!.Value.X, Canvas.GetLeft(copy), 3);
            Assert.Equal(card.Bounds.Width, copy.Bounds.Width, 3);
            Assert.True(copy.Bounds.Height < card.Bounds.Height);
            Assert.Contains(copy.GetVisualDescendants().OfType<TextBlock>(), text => text.Classes.Contains("groupName") && text.Text == "C");
            Assert.DoesNotContain(copy.GetVisualDescendants().OfType<Button>(), button => button.Classes.Contains("tile"));

            double left = Canvas.GetLeft(copy);
            double top = Canvas.GetTop(copy);

            Raise(harness, new Point(point.X + 50, point.Y + 30), RawDragEventType.DragOver, data);

            Assert.Equal(left, Canvas.GetLeft(copy));
            Assert.Equal(top + 30, Canvas.GetTop(copy), 3);
        });

    [Fact]
    public void TheCopy_HidesWhileTheDragIsAway_AndIsGoneAfterTheDrop()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("Dev", ["A", "B"])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            Control tileB = Tile(view, page.Groups[0].Shortcuts[1]);
            ContentControl copy = Copy(view, "TileGhost");
            Point point = At(harness, tileB, tileB.Bounds.Width - 10, tileB.Bounds.Height / 2);
            DataTransfer data = Carrying(WorkspacePageView.ShortcutFormat, ShortcutKind.Application, page.Groups[0].Shortcuts[0].Id);

            Raise(harness, point, RawDragEventType.DragEnter, data);
            Raise(harness, point, RawDragEventType.DragOver, data);
            Assert.True(copy.IsVisible);

            Raise(harness, point, RawDragEventType.DragLeave, data);
            Assert.False(copy.IsVisible);

            Raise(harness, point, RawDragEventType.DragEnter, data);
            Raise(harness, point, RawDragEventType.DragOver, data);
            Assert.True(copy.IsVisible);

            Raise(harness, point, RawDragEventType.Drop, data);

            Assert.False(copy.IsVisible);
            Assert.Null(copy.Content);
            Assert.Equal(["B", "A"], page.Groups[0].Shortcuts.Select(shortcut => shortcut.Name));
        });

    [Fact]
    public void ForeignData_IsRefused_AndChangesNothing()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("Dev", ["A", "B"])));
            WorkspacePageView view = await harness.LoadedPageAsync();
            WorkspacePageViewModel page = Assert.IsAssignableFrom<WorkspacePageViewModel>(view.DataContext);
            Control tile = Tile(view, page.Groups[0].Shortcuts[0]);
            Point point = At(harness, tile, 5, tile.Bounds.Height / 2);
            DataTransfer text = new();
            text.Add(DataTransferItem.CreateText("C:\\Windows"));
            DataTransfer unknown = Carrying(WorkspacePageView.ShortcutFormat, ShortcutKind.Application, Guid.NewGuid());

            foreach (DataTransfer data in new[] { text, unknown })
            {
                harness.Window.DragDrop(point, RawDragEventType.DragEnter, data, DragDropEffects.Move, RawInputModifiers.None);
                harness.Window.DragDrop(point, RawDragEventType.DragOver, data, DragDropEffects.Move, RawInputModifiers.None);

                Assert.False(Copy(view, "TileGhost").IsVisible);
                Assert.False(Copy(view, "GroupGhost").IsVisible);

                harness.Window.DragDrop(point, RawDragEventType.Drop, data, DragDropEffects.Move, RawInputModifiers.None);
            }

            Assert.Equal(["A", "B"], page.Groups[0].Shortcuts.Select(shortcut => shortcut.Name));
            Assert.All(page.Groups[0].Shortcuts, shortcut => Assert.Equal(DropHint.None, shortcut.DropHint));
        });

    [Fact]
    public void EveryGroup_HasAGripToDragItBy()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(Data(("A", []), ("B", [])));
            WorkspacePageView view = await harness.LoadedPageAsync();

            Assert.Equal(2, view.GetVisualDescendants().OfType<Border>().Count(border => border.Classes.Contains("grip")));
            Assert.True(DragDrop.GetAllowDrop(view));
        });

    private static ColumnFlowPanel Cards(WorkspacePageView view)
        => view.GetVisualDescendants().OfType<ColumnFlowPanel>().Single();

    private static Rect In(Visual panel, Control card)
        => new(card.TranslatePoint(default, panel) ?? throw new InvalidOperationException("Not on the panel."), card.Bounds.Size);

    private static LaunchpadData Widths(params (string Name, GroupWidth Width)[] groups)
        => PageHarness.Data().With(
            ShortcutKind.Application,
            groups.Select(group => new ShortcutGroup(Guid.NewGuid(), group.Name, ShortcutKind.Application, [], Width: group.Width)).ToArray());

    private static Canvas Layer(WorkspacePageView view)
        => view.FindControl<Canvas>("DragLayer") ?? throw new InvalidOperationException("No drag layer.");

    private static ContentControl Copy(WorkspacePageView view, string name)
        => view.FindControl<ContentControl>(name) ?? throw new InvalidOperationException($"No {name}.");

    private static Control Card(WorkspacePageView view, GroupViewModel group)
        => view.GetVisualDescendants().OfType<Border>().Single(border => border.Classes.Contains("groupCard") && border.DataContext == group);

    private static Panel Placeholder(WorkspacePageView view, object item, string side)
        => view.GetVisualDescendants().OfType<Panel>().Single(panel => panel.Classes.Contains("placeholder") && panel.Classes.Contains(side) && panel.DataContext == item);

    private static void Raise(WindowHarness harness, Point point, RawDragEventType type, DataTransfer data)
        => harness.Window.DragDrop(point, type, data, DragDropEffects.Move, RawInputModifiers.None);

    /// <summary>
    /// Drags a tile a little with the mouse, and lets it go outside the page: the platform here ends a drag at once.
    /// </summary>
    private static async Task DragAsync(WindowHarness harness, Control tile)
    {
        Point point = At(harness, tile, 20, 20);

        harness.Window.MouseDown(point, MouseButton.Left);
        harness.Window.MouseMove(point + new Point(30, 0), RawInputModifiers.LeftMouseButton);
        await WindowHarness.SettleAsync();
        harness.Window.MouseUp(new Point(1, 1), MouseButton.Left);
    }

    private static Control Tile(WorkspacePageView view, ShortcutViewModel shortcut)
        => view.GetVisualDescendants().OfType<Button>().Single(button => button.Classes.Contains("tile") && button.DataContext == shortcut);

    private static Point At(WindowHarness harness, Visual control, double x, double y)
        => control.TranslatePoint(new Point(x, y), harness.Window) ?? throw new InvalidOperationException("Not in the window.");

    private static DataTransfer Carrying(DataFormat<string> format, ShortcutKind kind, Guid id)
    {
        DataTransfer data = new();
        data.Add(DataTransferItem.Create(format, new DragPayload(kind, id).Format()));
        return data;
    }

    private static LaunchpadData Data(params (string Group, string[] Names)[] groups)
        => PageHarness.WithShortcuts(
            ShortcutKind.Application,
            groups.Select(group => (group.Group, group.Names.Select(name => PageHarness.Shortcut(name)).ToArray())).ToArray());
}
