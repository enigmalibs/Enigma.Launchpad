using System;
using System.Threading.Tasks;
using Avalonia.Media;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Desktop.Services;

namespace Enigma.Launchpad.Desktop.ViewModels.Pages;

/// <summary>
/// The icons of an open workspace's tiles: shown when a shortcut keeps one, found from its target otherwise, and saved
/// once found.
/// </summary>
public sealed class TileIcons
{
    private readonly ILaunchpadSession _session;
    private readonly ILaunchpadDialogs _dialogs;
    private readonly IShortcutIcons _icons;
    private readonly IUserNotifications _notifications;

    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="session">The launchpad document, which keeps the icons found.</param>
    /// <param name="dialogs">Asks before an image the user chose is replaced.</param>
    /// <param name="icons">The icons: kept with the shortcuts, or found from their targets.</param>
    /// <param name="notifications">Where a lookup that finds nothing is reported.</param>
    public TileIcons(ILaunchpadSession session, ILaunchpadDialogs dialogs, IShortcutIcons icons, IUserNotifications notifications)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(dialogs);
        ArgumentNullException.ThrowIfNull(icons);
        ArgumentNullException.ThrowIfNull(notifications);

        _session = session;
        _dialogs = dialogs;
        _icons = icons;
        _notifications = notifications;
    }

    /// <summary>
    /// Whether a kind of tile can have its icon found from its target.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns><see langword="true"/> for the kinds whose icons the sources can find.</returns>
    public bool CanFind(ShortcutKind kind) => _icons.CanFind(kind);

    /// <summary>
    /// Gets the image of an icon a shortcut keeps.
    /// </summary>
    /// <param name="icon">The icon.</param>
    /// <returns>The image, or <see langword="null"/> when it cannot be shown.</returns>
    public IImage? Show(ShortcutIcon icon) => _icons.Show(icon);

    /// <summary>
    /// Finds the icon of a shortcut's target — a program's, a website's — which its tile shows instead of its kind's
    /// glyph.
    /// </summary>
    /// <param name="kind">The shortcut's kind.</param>
    /// <param name="target">The shortcut's target.</param>
    /// <returns>The icon, or <see langword="null"/> when none was found or the kind has none to find.</returns>
    public Task<IconImage?> FindAsync(ShortcutKind kind, string target) => _icons.FindAsync(kind, target);

    /// <summary>
    /// Looks a shortcut's icon up again — from the program, or from the website itself — and keeps it. An image the
    /// user chose is only replaced once they have said so; when nothing is found, the user is told and the icon
    /// stays as it was.
    /// </summary>
    /// <param name="shortcut">The tile.</param>
    /// <param name="isShown">Whether the tile is still on its page, asked once the lookup has answered.</param>
    /// <returns>A task that completes once the icon has been looked up, or the user declined.</returns>
    public async Task FindAgainAsync(ShortcutViewModel shortcut, Func<bool> isShown)
    {
        ArgumentNullException.ThrowIfNull(shortcut);
        ArgumentNullException.ThrowIfNull(isShown);

        ShortcutKind kind = shortcut.Kind;

        if (!CanFind(kind))
        {
            return;
        }

        string source = kind switch
        {
            ShortcutKind.Url => "website",
            ShortcutKind.Document => "file",
            _ => "program",
        };

        if ((shortcut.Model.Icon is { IsCustom: true })
            && !await _dialogs.ConfirmAsync(
                "Replace your icon?",
                $"“{shortcut.Name}” uses an image you chose. Look for the {source}'s own icon and use it instead?",
                "Replace"))
        {
            return;
        }

        Shortcut before = shortcut.Model;
        IconImage? found = await _icons.RefreshAsync(kind, before.Target);

        // The tile may have been edited, moved off the page or deleted while its icon was looked up.
        if (!isShown() || (shortcut.Model != before))
        {
            return;
        }

        if (found is null)
        {
            _notifications.ShowWarning("No icon found", $"No icon could be found for “{shortcut.Name}”. Its icon is unchanged.");
            return;
        }

        shortcut.SetFoundIcon(found);
        Keep(before, found.Icon);
    }

    /// <summary>
    /// Saves an icon a tile has just found and taken into its shortcut, so the next session shows it without
    /// looking for it again.
    /// </summary>
    /// <param name="before">The shortcut as it was when its icon was looked up.</param>
    /// <param name="icon">The icon found.</param>
    /// <remarks>
    /// The icon alone is saved, never the page's groups: the answer can come while the groups are still being built, or
    /// after the page was closed or read again. A shortcut not saved yet is not in the session: it is saved with its
    /// icon.
    /// </remarks>
    public void Keep(Shortcut before, ShortcutIcon icon) => _session.KeepFoundIcon(before, icon);
}
