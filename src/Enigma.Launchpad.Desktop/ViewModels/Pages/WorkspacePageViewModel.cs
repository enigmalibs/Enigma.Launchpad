using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Icons.Phosphor;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Desktop.Services;

namespace Enigma.Launchpad.Desktop.ViewModels.Pages;

/// <summary>
/// One open workspace: its title, and its groups — each of one kind, of every kind together.
/// </summary>
/// <remarks>
/// <para>
/// The page's groups are the live state of the workspace. Every change is handed to the session as a fresh snapshot of
/// the workspace's groups, which the session saves in the background. The Workspaces page owns the open workspace: it
/// creates it, closes it, and has it read the workspace again when the session changes under it, so this page never
/// subscribes to the session itself and goes away with nothing left attached.
/// </para>
/// <para>
/// A group, and every shortcut in it, has one kind for its whole life; what can be done with a tile — run it with
/// arguments, open a terminal in it, find its icon — follows its group's kind.
/// </para>
/// </remarks>
public sealed class WorkspacePageViewModel : ObservableObject
{
    private readonly ILaunchpadSession _session;
    private readonly WorkspacePrompts _prompts;
    private readonly IShortcutActions _actions;

    private bool _isClosed;

    /// <summary>
    /// Initialises a new instance, showing a workspace of the profile in use.
    /// </summary>
    /// <param name="workspaceId">The workspace to show; the session must be loaded, and the workspace in it.</param>
    /// <param name="session">The launchpad document.</param>
    /// <param name="prompts">What the page asks and tells the user.</param>
    /// <param name="actions">Opens shortcuts, shows them in their folder, copies their targets.</param>
    /// <param name="icons">The icons of the tiles.</param>
    /// <param name="back">Goes back to the list of workspaces.</param>
    /// <exception cref="ArgumentException">The profile in use has no such workspace.</exception>
    public WorkspacePageViewModel(
        Guid workspaceId,
        ILaunchpadSession session,
        WorkspacePrompts prompts,
        IShortcutActions actions,
        TileIcons icons,
        Action back)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(prompts);
        ArgumentNullException.ThrowIfNull(actions);
        ArgumentNullException.ThrowIfNull(icons);
        ArgumentNullException.ThrowIfNull(back);

        WorkspaceId = workspaceId;
        _session = session;
        _prompts = prompts;
        _actions = actions;
        Icons = icons;
        DragDrop = new WorkspaceDragDrop(this);

        Groups.CollectionChanged += OnGroupsChanged;
        NewGroupCommand = new AsyncRelayCommand<ShortcutKind>(NewGroupAsync);
        BackCommand = new RelayCommand(back);

        if (!Reload())
        {
            throw new ArgumentException("The profile in use has no such workspace.", nameof(workspaceId));
        }
    }

    /// <summary>
    /// Gets the workspace's identity.
    /// </summary>
    public Guid WorkspaceId { get; }

    /// <summary>
    /// Gets the workspace's title.
    /// </summary>
    public string Title { get; private set => SetProperty(ref field, value); } = string.Empty;

    /// <summary>
    /// Gets what the workspace is for; empty when it does not say.
    /// </summary>
    public string Description
    {
        get;
        private set
        {
            if (SetProperty(ref field, value))
            {
                OnPropertyChanged(nameof(HasDescription));
            }
        }
    } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the header shows a description.
    /// </summary>
    public bool HasDescription => Description.Length > 0;

    /// <summary>
    /// Gets the workspace's glyph.
    /// </summary>
    public PhosphorIcon Glyph { get; private set => SetProperty(ref field, value); }

    /// <summary>
    /// Gets the workspace's groups, in display order.
    /// </summary>
    public ObservableCollection<GroupViewModel> Groups { get; } = [];

    /// <summary>
    /// Gets a value indicating whether the workspace has no group, which is when the page invites the user to create
    /// one.
    /// </summary>
    public bool IsEmpty => Groups.Count == 0;

    /// <summary>
    /// Gets the command creating a group of a kind, at the end of the workspace.
    /// </summary>
    public AsyncRelayCommand<ShortcutKind> NewGroupCommand { get; }

    /// <summary>
    /// Gets the command going back to the list of workspaces.
    /// </summary>
    public RelayCommand BackCommand { get; }

    /// <summary>
    /// Gets the icons of the tiles.
    /// </summary>
    internal TileIcons Icons { get; }

    /// <summary>
    /// Gets what dragging a group or a shortcut does on this page.
    /// </summary>
    internal WorkspaceDragDrop DragDrop { get; }

    /// <summary>
    /// Reads the workspace again from the session: its title, glyph and groups.
    /// </summary>
    /// <returns><see langword="false"/> when the profile in use no longer has the workspace.</returns>
    public bool Reload()
    {
        if (_session.Workspaces.FirstOrDefault(workspace => workspace.Id == WorkspaceId) is not { } workspace)
        {
            return false;
        }

        Title = workspace.Title;
        Description = workspace.Description ?? string.Empty;
        Glyph = Glyphs.OfWorkspace(workspace.Icon);
        ReadGroups(workspace.Groups);
        return true;
    }

    /// <summary>
    /// Takes the page out of use, once the workspace is no longer shown.
    /// </summary>
    /// <remarks>
    /// A lookup or a question still under way can bring an answer to a page that was closed. Its groups are then those
    /// of the moment it was closed: they must never replace what the workspace holds since.
    /// </remarks>
    internal void Close() => _isClosed = true;

    /// <summary>
    /// Hands the workspace's current groups to the session, which saves them. Does nothing once the page is closed.
    /// </summary>
    internal void Persist()
    {
        if (!_isClosed)
        {
            _session.UpdateGroups(WorkspaceId, Groups.Select(group => group.ToModel()).ToArray());
        }
    }

    /// <summary>
    /// Asks for a new name for a group and applies it.
    /// </summary>
    /// <param name="group">The group to rename.</param>
    /// <returns>A task that completes once the user has answered.</returns>
    internal async Task RenameGroupAsync(GroupViewModel group)
    {
        string? name = await _prompts.RenameGroupAsync(group.Name, NamesOfKind(group.Kind, except: group));

        if ((name is null) || (name == group.Name))
        {
            return;
        }

        group.Name = name;
        Persist();
    }

    /// <summary>
    /// Deletes a group and its shortcuts, once the user has confirmed.
    /// </summary>
    /// <param name="group">The group to delete.</param>
    /// <returns>A task that completes once the user has answered.</returns>
    internal async Task DeleteGroupAsync(GroupViewModel group)
    {
        if (!await _prompts.ConfirmDeleteGroupAsync(group.Name, group.Count))
        {
            return;
        }

        if (Groups.Remove(group))
        {
            Persist();
        }
    }

    /// <summary>
    /// Whether a group can move by an offset without leaving the page.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="offset">How many places, negative for earlier.</param>
    /// <returns><see langword="true"/> when the move stays on the page.</returns>
    internal bool CanMoveGroup(GroupViewModel group, int offset)
    {
        int index = Groups.IndexOf(group);
        int target = index + offset;

        return (index >= 0) && (offset != 0) && (target >= 0) && (target < Groups.Count);
    }

    /// <summary>
    /// Moves a group by an offset, and saves the new order.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="offset">How many places, negative for earlier.</param>
    internal void MoveGroup(GroupViewModel group, int offset)
    {
        if (!CanMoveGroup(group, offset))
        {
            return;
        }

        int index = Groups.IndexOf(group);
        Groups.Move(index, index + offset);
        Persist();
    }

    /// <summary>
    /// Sets how much of a line a group takes, and saves it when it changed.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="width">Its new width.</param>
    internal void SetGroupWidth(GroupViewModel group, GroupWidth width)
    {
        if (!Enum.IsDefined(width) || (group.Width == width))
        {
            return;
        }

        group.Width = width;
        Persist();
    }

    /// <summary>
    /// Asks which other workspace to move a group to, and moves it there, at the end. A workspace that already has a
    /// group of the same name and kind does not take it: the user is told, and nothing moves.
    /// </summary>
    /// <param name="group">The group to move.</param>
    /// <returns>A task that completes once the user has answered.</returns>
    internal async Task MoveGroupToWorkspaceAsync(GroupViewModel group)
    {
        Workspace[] others = _session.Workspaces.Where(workspace => workspace.Id != WorkspaceId).ToArray();
        Workspace? target = await _prompts.ChooseWorkspaceAsync(group.Name, others);

        // The group may have gone, or the workspace with it, while the question was open.
        if ((target is null) || !Groups.Contains(group))
        {
            return;
        }

        if (_session.Workspaces.FirstOrDefault(workspace => workspace.Id == target.Id) is not { } current)
        {
            return;
        }

        if (current.Groups.Any(existing => (existing.Kind == group.Kind) && SameName(existing.Name, group.Name)))
        {
            _prompts.SayGroupNotMoved(current.Title, group.Kind, group.Name);
            return;
        }

        // The session moves it in one change, and the Workspaces page has this page read the workspace again.
        _session.MoveGroup(group.Id, WorkspaceId, current.Id);
    }

    /// <summary>
    /// Asks for a new shortcut and adds it at the end of a group, which is unfolded to show it.
    /// </summary>
    /// <param name="group">The group to add to; the shortcut is of its kind.</param>
    /// <returns>A task that completes once the user has answered.</returns>
    internal async Task AddShortcutAsync(GroupViewModel group)
    {
        Shortcut? shortcut = await _prompts.EditShortcutAsync(group.Kind, null);

        if (shortcut is null)
        {
            return;
        }

        group.Shortcuts.Add(new ShortcutViewModel(this, group, shortcut));
        group.IsExpanded = true;
        Persist();
    }

    /// <summary>
    /// Asks for a shortcut's new name and target and applies them.
    /// </summary>
    /// <param name="shortcut">The shortcut to edit.</param>
    /// <returns>A task that completes once the user has answered.</returns>
    internal async Task EditShortcutAsync(ShortcutViewModel shortcut)
    {
        Shortcut? edited = await _prompts.EditShortcutAsync(shortcut.Kind, shortcut.Model);

        if ((edited is null) || (edited == shortcut.Model))
        {
            return;
        }

        shortcut.Update(edited);
        Persist();
    }

    /// <summary>
    /// Deletes a shortcut, once the user has confirmed.
    /// </summary>
    /// <param name="shortcut">The shortcut to delete.</param>
    /// <returns>A task that completes once the user has answered.</returns>
    internal async Task DeleteShortcutAsync(ShortcutViewModel shortcut)
    {
        if (!await _prompts.ConfirmDeleteShortcutAsync(shortcut.Name))
        {
            return;
        }

        if (shortcut.Group.Shortcuts.Remove(shortcut))
        {
            Persist();
        }
    }

    /// <summary>
    /// Whether a shortcut can move by an offset without leaving its group.
    /// </summary>
    /// <param name="shortcut">The shortcut.</param>
    /// <param name="offset">How many places, negative for earlier.</param>
    /// <returns><see langword="true"/> when the move stays in the group.</returns>
    internal bool CanMoveShortcut(ShortcutViewModel shortcut, int offset)
    {
        int index = shortcut.Group.Shortcuts.IndexOf(shortcut);
        int target = index + offset;

        return (index >= 0) && (offset != 0) && (target >= 0) && (target < shortcut.Group.Shortcuts.Count);
    }

    /// <summary>
    /// Moves a shortcut by an offset within its group, and saves the new order.
    /// </summary>
    /// <param name="shortcut">The shortcut.</param>
    /// <param name="offset">How many places, negative for earlier.</param>
    internal void MoveShortcut(ShortcutViewModel shortcut, int offset)
    {
        if (!CanMoveShortcut(shortcut, offset))
        {
            return;
        }

        int index = shortcut.Group.Shortcuts.IndexOf(shortcut);
        shortcut.Group.Shortcuts.Move(index, index + offset);
        Persist();
    }

    /// <summary>
    /// Opens a shortcut; a failure is shown to the user.
    /// </summary>
    /// <param name="shortcut">The shortcut.</param>
    internal void OpenShortcut(ShortcutViewModel shortcut) => _actions.Open(shortcut.Kind, shortcut.Model);

    /// <summary>
    /// Asks which arguments to run an application with this once — starting from its default arguments — and runs
    /// it with them. The shortcut itself is not changed.
    /// </summary>
    /// <param name="shortcut">The application's tile.</param>
    /// <returns>A task that completes once the user has answered.</returns>
    internal async Task RunWithArgumentsAsync(ShortcutViewModel shortcut)
    {
        if (shortcut.Kind != ShortcutKind.Application)
        {
            return;
        }

        Shortcut model = shortcut.Model;
        string? arguments = await _prompts.AskArgumentsAsync(model);

        if (arguments is null)
        {
            return;
        }

        _actions.Open(ShortcutKind.Application, model with { Arguments = arguments.Length == 0 ? null : arguments });
    }

    /// <summary>
    /// Opens a terminal in a directory shortcut's folder; a failure is shown to the user.
    /// </summary>
    /// <param name="shortcut">The folder's tile.</param>
    internal void OpenInTerminal(ShortcutViewModel shortcut)
    {
        if (shortcut.Kind == ShortcutKind.Directory)
        {
            _actions.OpenInTerminal(shortcut.Model);
        }
    }

    /// <summary>
    /// Shows a shortcut in its folder; a failure is shown to the user.
    /// </summary>
    /// <param name="shortcut">The shortcut.</param>
    internal void RevealShortcut(ShortcutViewModel shortcut) => _actions.Reveal(shortcut.Kind, shortcut.Model);

    /// <summary>
    /// Looks a shortcut's icon up again and keeps it.
    /// </summary>
    /// <param name="shortcut">The tile.</param>
    /// <returns>A task that completes once the icon has been looked up, or the user declined.</returns>
    internal Task FindShortcutIconAsync(ShortcutViewModel shortcut)
        => Icons.FindAgainAsync(shortcut, () => FindShortcut(shortcut.Id) == shortcut);

    /// <summary>
    /// Copies a shortcut's target to the clipboard.
    /// </summary>
    /// <param name="shortcut">The shortcut.</param>
    /// <returns>A task that completes once the clipboard has it.</returns>
    internal Task CopyShortcutTargetAsync(ShortcutViewModel shortcut) => _actions.CopyTargetAsync(shortcut.Model);

    /// <summary>
    /// Finds a group of this page by identity.
    /// </summary>
    /// <param name="id">The group's identity.</param>
    /// <returns>The group, or <see langword="null"/>.</returns>
    internal GroupViewModel? FindGroup(Guid id) => Groups.FirstOrDefault(group => group.Id == id);

    /// <summary>
    /// Finds a shortcut of this page by identity, in whichever group holds it.
    /// </summary>
    /// <param name="id">The shortcut's identity.</param>
    /// <returns>The shortcut, or <see langword="null"/>.</returns>
    internal ShortcutViewModel? FindShortcut(Guid id)
        => Groups.SelectMany(group => group.Shortcuts).FirstOrDefault(shortcut => shortcut.Id == id);

    private static bool SameName(string first, string second)
        => string.Equals(first.Trim(), second.Trim(), StringComparison.OrdinalIgnoreCase);

    private IEnumerable<string> NamesOfKind(ShortcutKind kind, GroupViewModel? except = null)
        => Groups.Where(group => (group.Kind == kind) && (group != except)).Select(group => group.Name);

    private async Task NewGroupAsync(ShortcutKind kind)
    {
        string? name = await _prompts.NameNewGroupAsync(kind, NamesOfKind(kind));

        if (name is null)
        {
            return;
        }

        Groups.Add(new GroupViewModel(this, new ShortcutGroup(Guid.NewGuid(), name, kind, [])));
        Persist();
    }

    private void ReadGroups(IReadOnlyList<ShortcutGroup> groups)
    {
        Groups.Clear();

        foreach (ShortcutGroup group in groups)
        {
            Groups.Add(new GroupViewModel(this, group));
        }
    }

    private void OnGroupsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(IsEmpty));

        foreach (GroupViewModel group in Groups)
        {
            group.RefreshPosition();
        }
    }
}
