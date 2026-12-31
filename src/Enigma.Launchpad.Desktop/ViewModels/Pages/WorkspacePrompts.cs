using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Core.Validation;
using Enigma.Launchpad.Desktop.Services;

namespace Enigma.Launchpad.Desktop.ViewModels.Pages;

/// <summary>
/// What an open workspace asks and tells the user about its groups and shortcuts, in words.
/// </summary>
public sealed class WorkspacePrompts
{
    private readonly IShortcutValidator _validator;
    private readonly ILaunchpadDialogs _dialogs;
    private readonly IUserNotifications _notifications;

    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="validator">The rules a group's name must meet.</param>
    /// <param name="dialogs">The questions asked of the user.</param>
    /// <param name="notifications">Where a refused move is reported.</param>
    public WorkspacePrompts(IShortcutValidator validator, ILaunchpadDialogs dialogs, IUserNotifications notifications)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(dialogs);
        ArgumentNullException.ThrowIfNull(notifications);

        _validator = validator;
        _dialogs = dialogs;
        _notifications = notifications;
    }

    /// <summary>
    /// Asks for the name of a new group.
    /// </summary>
    /// <param name="kind">The group's kind.</param>
    /// <param name="takenNames">The names it may not repeat.</param>
    /// <returns>The name; <see langword="null"/> when the user cancelled.</returns>
    public Task<string?> NameNewGroupAsync(ShortcutKind kind, IEnumerable<string> takenNames)
        => _dialogs.PromptNameAsync(
            $"New {GroupKindOption.Noun(kind)} group",
            "Group name",
            "Create",
            null,
            candidate => _validator.ValidateGroupName(candidate, takenNames));

    /// <summary>
    /// Asks for a group's new name.
    /// </summary>
    /// <param name="name">The name it has.</param>
    /// <param name="takenNames">The names it may not repeat.</param>
    /// <returns>The name; <see langword="null"/> when the user cancelled.</returns>
    public Task<string?> RenameGroupAsync(string name, IEnumerable<string> takenNames)
        => _dialogs.PromptNameAsync(
            "Rename group",
            "Group name",
            "Rename",
            name,
            candidate => _validator.ValidateGroupName(candidate, takenNames));

    /// <summary>
    /// Asks whether to delete a group with its shortcuts.
    /// </summary>
    /// <param name="name">The group's name.</param>
    /// <param name="shortcuts">How many shortcuts it holds.</param>
    /// <returns><see langword="true"/> once the user has confirmed.</returns>
    public Task<bool> ConfirmDeleteGroupAsync(string name, int shortcuts)
    {
        string message = shortcuts switch
        {
            0 => "This cannot be undone.",
            1 => "Its shortcut will be deleted with it. This cannot be undone.",
            _ => $"Its {shortcuts} shortcuts will be deleted with it. This cannot be undone.",
        };

        return _dialogs.ConfirmDeleteAsync($"Delete the group “{name}”?", message, "Delete");
    }

    /// <summary>
    /// Asks which workspace to move a group to; with none to choose from, tells the user so.
    /// </summary>
    /// <param name="groupName">The group's name.</param>
    /// <param name="others">The other workspaces of the profile.</param>
    /// <returns>The workspace; <see langword="null"/> when there is none, or the user cancelled.</returns>
    public async Task<Workspace?> ChooseWorkspaceAsync(string groupName, IReadOnlyList<Workspace> others)
    {
        ArgumentNullException.ThrowIfNull(others);

        if (others.Count == 0)
        {
            _notifications.ShowWarning("No other workspace", "Create another workspace first, then move the group to it.");
            return null;
        }

        return await _dialogs.ChooseWorkspaceAsync(
            $"Move “{groupName}”",
            $"Choose the workspace to move the group “{groupName}” to, with its shortcuts.",
            "Move",
            others);
    }

    /// <summary>
    /// Tells the user that a group stayed where it was, because the other workspace has one like it.
    /// </summary>
    /// <param name="workspaceTitle">The other workspace's title.</param>
    /// <param name="kind">The group's kind.</param>
    /// <param name="groupName">The group's name.</param>
    public void SayGroupNotMoved(string workspaceTitle, ShortcutKind kind, string groupName)
        => _notifications.ShowWarning(
            "The group was not moved",
            $"“{workspaceTitle}” already has {GroupKindOption.Article(kind)} group called “{groupName}”. Rename one of them first.");

    /// <summary>
    /// Shows the form adding or editing a shortcut.
    /// </summary>
    /// <param name="kind">The kind of shortcut.</param>
    /// <param name="existing">The shortcut to edit; <see langword="null"/> to add one.</param>
    /// <returns>The shortcut as entered; <see langword="null"/> when the user cancelled.</returns>
    public Task<Shortcut?> EditShortcutAsync(ShortcutKind kind, Shortcut? existing) => _dialogs.EditShortcutAsync(kind, existing);

    /// <summary>
    /// Asks whether to delete a shortcut.
    /// </summary>
    /// <param name="name">The shortcut's name.</param>
    /// <returns><see langword="true"/> once the user has confirmed.</returns>
    public Task<bool> ConfirmDeleteShortcutAsync(string name)
        => _dialogs.ConfirmDeleteAsync($"Delete the shortcut “{name}”?", "This cannot be undone.", "Delete");

    /// <summary>
    /// Asks which arguments to run an application with this once.
    /// </summary>
    /// <param name="shortcut">The application shortcut.</param>
    /// <returns>The arguments, empty for none; <see langword="null"/> when the user cancelled.</returns>
    public Task<string?> AskArgumentsAsync(Shortcut shortcut) => _dialogs.PromptArgumentsAsync(shortcut);
}
