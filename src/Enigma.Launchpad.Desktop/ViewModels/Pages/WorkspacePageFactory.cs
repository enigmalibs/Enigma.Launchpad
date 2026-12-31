using System;
using Enigma.Launchpad.Desktop.Services;

namespace Enigma.Launchpad.Desktop.ViewModels.Pages;

/// <summary>
/// Creates the ViewModel of a workspace the user opens, so the Workspaces page does not carry what only an open
/// workspace needs.
/// </summary>
public sealed class WorkspacePageFactory
{
    private readonly ILaunchpadSession _session;
    private readonly WorkspacePrompts _prompts;
    private readonly IShortcutActions _actions;
    private readonly TileIcons _icons;

    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="session">The launchpad document.</param>
    /// <param name="prompts">What an open workspace asks and tells the user.</param>
    /// <param name="actions">Opens shortcuts, shows them in their folder, copies their targets.</param>
    /// <param name="icons">The icons of the tiles.</param>
    public WorkspacePageFactory(ILaunchpadSession session, WorkspacePrompts prompts, IShortcutActions actions, TileIcons icons)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(prompts);
        ArgumentNullException.ThrowIfNull(actions);
        ArgumentNullException.ThrowIfNull(icons);

        _session = session;
        _prompts = prompts;
        _actions = actions;
        _icons = icons;
    }

    /// <summary>
    /// Creates the ViewModel of a workspace of the profile in use.
    /// </summary>
    /// <param name="workspaceId">The workspace; the session must be loaded, and the workspace in it.</param>
    /// <param name="back">Goes back to the list of workspaces.</param>
    /// <returns>The open workspace.</returns>
    /// <exception cref="ArgumentException">The profile in use has no such workspace.</exception>
    public WorkspacePageViewModel Create(Guid workspaceId, Action back) => new(workspaceId, _session, _prompts, _actions, _icons, back);
}
