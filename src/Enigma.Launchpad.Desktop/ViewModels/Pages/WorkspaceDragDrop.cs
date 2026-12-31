using System;
using Enigma.Launchpad.Desktop.DragAndDrop;

namespace Enigma.Launchpad.Desktop.ViewModels.Pages;

/// <summary>
/// What dragging a group or a shortcut does on an open workspace: where it may be dropped, whether the drop would move
/// anything, and the move itself.
/// </summary>
/// <remarks>
/// The view turns pointer positions into questions asked here, so the rules can be tested without a window.
/// </remarks>
public sealed class WorkspaceDragDrop
{
    private readonly WorkspacePageViewModel _page;

    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="page">The page whose groups and shortcuts are dragged.</param>
    public WorkspaceDragDrop(WorkspacePageViewModel page)
    {
        ArgumentNullException.ThrowIfNull(page);

        _page = page;
    }

    /// <summary>
    /// Whether a dragged group may be dropped next to a group of the page.
    /// </summary>
    /// <param name="payload">What the drag carries.</param>
    /// <param name="target">The group under the pointer.</param>
    /// <returns><see langword="true"/> for a group of the page other than the target itself, whatever its kind.</returns>
    public bool CanDropGroup(DragPayload payload, GroupViewModel target)
        => (_page.FindGroup(payload.Id) is { } source) && (source != target) && _page.Groups.Contains(target);

    /// <summary>
    /// Moves a dragged group next to another one, and saves the new order.
    /// </summary>
    /// <param name="payload">What the drag carries.</param>
    /// <param name="target">The group it was dropped on.</param>
    /// <param name="position">Which side of that group.</param>
    /// <returns><see langword="true"/> when the order changed.</returns>
    public bool DropGroup(DragPayload payload, GroupViewModel target, DropPosition position)
    {
        if (!MovesGroup(payload, target, position) || (_page.FindGroup(payload.Id) is not { } source))
        {
            return false;
        }

        int from = _page.Groups.IndexOf(source);

        _page.Groups.Move(from, DropPlacement.MoveIndex(from, _page.Groups.IndexOf(target), position));
        _page.Persist();
        return true;
    }

    /// <summary>
    /// Whether dropping a dragged group next to another one would change the order.
    /// </summary>
    /// <param name="payload">What the drag carries.</param>
    /// <param name="target">The group it would be dropped next to.</param>
    /// <param name="position">Which side of that group.</param>
    /// <returns><see langword="true"/> when the drop is allowed and moves the group; <see langword="false"/> next to its
    /// own place, where nothing would move.</returns>
    public bool MovesGroup(DragPayload payload, GroupViewModel target, DropPosition position)
    {
        if (!CanDropGroup(payload, target) || (_page.FindGroup(payload.Id) is not { } source))
        {
            return false;
        }

        int from = _page.Groups.IndexOf(source);

        return DropPlacement.MoveIndex(from, _page.Groups.IndexOf(target), position) != from;
    }

    /// <summary>
    /// Whether a dragged shortcut may be dropped on a group of the page, or next to one of its tiles.
    /// </summary>
    /// <param name="payload">What the drag carries.</param>
    /// <param name="targetGroup">The group under the pointer.</param>
    /// <param name="targetShortcut">The tile under the pointer; <see langword="null"/> for the group's empty space.</param>
    /// <returns><see langword="true"/> for a shortcut of the page dropped on a group of its own kind, anywhere but on
    /// its own tile.</returns>
    public bool CanDropShortcut(DragPayload payload, GroupViewModel targetGroup, ShortcutViewModel? targetShortcut)
        => (_page.FindShortcut(payload.Id) is { } source)
            && (source.Kind == targetGroup.Kind)
            && (source != targetShortcut)
            && _page.Groups.Contains(targetGroup)
            && ((targetShortcut is null) || (targetShortcut.Group == targetGroup));

    /// <summary>
    /// Moves a dragged shortcut next to a tile, or to the end of a group — its own or another of its kind — and saves.
    /// </summary>
    /// <param name="payload">What the drag carries.</param>
    /// <param name="targetGroup">The group it was dropped on.</param>
    /// <param name="targetShortcut">The tile it was dropped on; <see langword="null"/> to put it at the group's end.</param>
    /// <param name="position">Which side of the tile; ignored without one.</param>
    /// <returns><see langword="true"/> when anything moved.</returns>
    public bool DropShortcut(DragPayload payload, GroupViewModel targetGroup, ShortcutViewModel? targetShortcut, DropPosition position)
    {
        if (!MovesShortcut(payload, targetGroup, targetShortcut, position) || (_page.FindShortcut(payload.Id) is not { } source))
        {
            return false;
        }

        GroupViewModel sourceGroup = source.Group;
        int from = sourceGroup.Shortcuts.IndexOf(source);

        if (sourceGroup == targetGroup)
        {
            targetGroup.Shortcuts.Move(from, IndexWithinItsGroup(from, targetGroup, targetShortcut, position));
        }
        else
        {
            int insertAt = targetShortcut is null
                ? targetGroup.Shortcuts.Count
                : DropPlacement.InsertIndex(targetGroup.Shortcuts.IndexOf(targetShortcut), position);

            sourceGroup.Shortcuts.RemoveAt(from);
            source.Group = targetGroup;
            targetGroup.Shortcuts.Insert(insertAt, source);
            targetGroup.IsExpanded = true;
        }

        _page.Persist();
        return true;
    }

    /// <summary>
    /// Whether dropping a dragged shortcut next to a tile, or at a group's end, would move it.
    /// </summary>
    /// <param name="payload">What the drag carries.</param>
    /// <param name="targetGroup">The group it would be dropped on.</param>
    /// <param name="targetShortcut">The tile it would be dropped next to; <see langword="null"/> for the group's end.</param>
    /// <param name="position">Which side of the tile; ignored without one.</param>
    /// <returns><see langword="true"/> when the drop is allowed and moves the shortcut; <see langword="false"/> next to
    /// its own place, where nothing would move.</returns>
    public bool MovesShortcut(DragPayload payload, GroupViewModel targetGroup, ShortcutViewModel? targetShortcut, DropPosition position)
    {
        if (!CanDropShortcut(payload, targetGroup, targetShortcut) || (_page.FindShortcut(payload.Id) is not { } source))
        {
            return false;
        }

        if (source.Group != targetGroup)
        {
            return true;
        }

        int from = targetGroup.Shortcuts.IndexOf(source);

        return IndexWithinItsGroup(from, targetGroup, targetShortcut, position) != from;
    }

    /// <summary>
    /// Clears every drop hint and drag mark on the page, once a drag is over or has left.
    /// </summary>
    public void ClearDragState()
    {
        ClearDropHints();

        foreach (GroupViewModel group in _page.Groups)
        {
            group.IsDragging = false;

            foreach (ShortcutViewModel shortcut in group.Shortcuts)
            {
                shortcut.IsDragging = false;
            }
        }
    }

    /// <summary>
    /// Clears every drop hint on the page, before the one under the pointer is drawn again.
    /// </summary>
    public void ClearDropHints()
    {
        foreach (GroupViewModel group in _page.Groups)
        {
            group.DropHint = DropHint.None;

            foreach (ShortcutViewModel shortcut in group.Shortcuts)
            {
                shortcut.DropHint = DropHint.None;
            }
        }
    }

    /// <summary>
    /// Where a shortcut moved within its own group ends up: next to a tile, or last.
    /// </summary>
    private static int IndexWithinItsGroup(int from, GroupViewModel group, ShortcutViewModel? target, DropPosition position)
        => target is null
            ? group.Shortcuts.Count - 1
            : DropPlacement.MoveIndex(from, group.Shortcuts.IndexOf(target), position);
}
