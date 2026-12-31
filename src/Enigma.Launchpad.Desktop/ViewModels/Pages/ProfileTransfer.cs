using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Enigma.Launchpad.Core.Exchange;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Desktop.Services;

namespace Enigma.Launchpad.Desktop.ViewModels.Pages;

/// <summary>
/// Takes workspaces, groups and shortcuts out of a profile to a file, and out of a file for a profile: which file,
/// which of them, and what the user is told.
/// </summary>
public sealed class ProfileTransfer
{
    private readonly ILaunchpadDialogs _dialogs;
    private readonly IShortcutExchange _exchange;
    private readonly IPathPicker _picker;
    private readonly IUserNotifications _notifications;

    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="dialogs">Asks what to export or import.</param>
    /// <param name="exchange">Writes and reads export files.</param>
    /// <param name="picker">Lets the user choose the file to export to or import from.</param>
    /// <param name="notifications">Where the user is told how an export or an import went.</param>
    public ProfileTransfer(ILaunchpadDialogs dialogs, IShortcutExchange exchange, IPathPicker picker, IUserNotifications notifications)
    {
        ArgumentNullException.ThrowIfNull(dialogs);
        ArgumentNullException.ThrowIfNull(exchange);
        ArgumentNullException.ThrowIfNull(picker);
        ArgumentNullException.ThrowIfNull(notifications);

        _dialogs = dialogs;
        _exchange = exchange;
        _picker = picker;
        _notifications = notifications;
    }

    /// <summary>
    /// Writes the workspaces, groups and shortcuts of a profile the user ticks to a file the user chooses.
    /// </summary>
    /// <param name="profile">The profile to export from.</param>
    /// <returns>A task that completes once the file is written, or the user has cancelled.</returns>
    public async Task ExportAsync(Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        string title = $"Export “{profile.Name}”";
        Profile? chosen = await _dialogs.SelectShortcutsAsync(
            title,
            $"Tick the workspaces, groups and shortcuts of “{profile.Name}” to write to the file.",
            "Export…",
            profile);

        if (chosen is null)
        {
            return;
        }

        string? path = await _picker.PickJsonFileToSaveAsync(title, ExportFileName(profile.Name));

        if (path is null)
        {
            return;
        }

        try
        {
            await _exchange.ExportAsync(path, chosen);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _notifications.ShowError("The export could not be written", exception.Message);
            return;
        }

        _notifications.ShowSuccess(
            $"“{profile.Name}” exported",
            $"{ProfileItemViewModel.Summarise(chosen.CountWorkspaces(), chosen.CountShortcuts())} written to {path}.");
    }

    /// <summary>
    /// Reads a file the user chooses, and asks which of its workspaces, groups and shortcuts to add to a profile. A
    /// file that cannot be read, or holds nothing, is reported to the user.
    /// </summary>
    /// <param name="profile">The profile to import into.</param>
    /// <returns>What to add; <see langword="null"/> when there is nothing to, or the user cancelled.</returns>
    public async Task<Profile?> ChooseImportAsync(Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        string title = $"Import into “{profile.Name}”";
        string? path = await _picker.PickJsonFileToOpenAsync(title);

        if (path is null)
        {
            return null;
        }

        ShortcutImport import;

        try
        {
            import = await _exchange.ReadAsync(path);
        }
        catch (InvalidDataException exception)
        {
            _notifications.ShowError("This file cannot be imported", exception.Message);
            return null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _notifications.ShowError("The file could not be read", exception.Message);
            return null;
        }

        if (import.Content.CountWorkspaces() == 0)
        {
            _notifications.ShowWarning(
                "Nothing to import",
                import.SkippedEntries == 0 ? "The file holds no workspace." : $"{LeftOut(import.SkippedEntries)} Nothing else is in it.");
            return null;
        }

        string message = $"Tick what to add to “{profile.Name}” from “{import.Content.Name}”. A workspace titled like one of "
            + "its own adds its groups to it, a group named like one of that workspace's adds its shortcuts to it, and "
            + "shortcuts already there are skipped.";

        if (import.SkippedEntries > 0)
        {
            message += " " + LeftOut(import.SkippedEntries);
        }

        return await _dialogs.SelectShortcutsAsync(title, message, "Import", import.Content);
    }

    /// <summary>
    /// Tells the user what an import added to a profile.
    /// </summary>
    /// <param name="before">The profile right before the import.</param>
    /// <param name="after">The profile right after it.</param>
    public void SayImported(Profile before, Profile after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);

        _notifications.ShowSuccess(
            $"Imported into “{after.Name}”",
            Added(
                after.CountWorkspaces() - before.CountWorkspaces(),
                after.CountGroups() - before.CountGroups(),
                after.CountShortcuts() - before.CountShortcuts()));
    }

    /// <summary>
    /// Proposes the name of a profile's export file: "Work shortcuts.json", with any character a file name cannot
    /// hold on this platform replaced.
    /// </summary>
    /// <param name="profileName">The profile's name.</param>
    /// <returns>The file name.</returns>
    internal static string ExportFileName(string profileName)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        string safe = new(profileName.Trim().Select(character => invalid.Contains(character) ? '_' : character).ToArray());

        return $"{safe} shortcuts.json";
    }

    /// <summary>
    /// Words what an import added.
    /// </summary>
    /// <param name="workspaces">How many workspaces were added.</param>
    /// <param name="groups">How many groups were added, to new workspaces or to existing ones.</param>
    /// <param name="shortcuts">How many shortcuts were added, to new groups or to existing ones.</param>
    /// <returns>The sentence.</returns>
    internal static string Added(int workspaces, int groups, int shortcuts)
    {
        List<string> parts = [];

        foreach ((int count, string noun) in new[] { (shortcuts, "shortcut"), (groups, "new group"), (workspaces, "new workspace") })
        {
            if (count > 0)
            {
                parts.Add(Count(count, noun));
            }
        }

        return parts.Count switch
        {
            0 => "Everything ticked was already there.",
            1 => $"{parts[0]} added.",
            _ => $"{string.Join(", ", parts[..^1])} and {parts[^1]} added.",
        };
    }

    private static string LeftOut(int entries)
        => entries == 1
            ? "1 entry of the file was left out because it is not valid."
            : $"{entries} entries of the file were left out because they are not valid.";

    private static string Count(int count, string noun) => $"{count} {noun}{(count == 1 ? string.Empty : "s")}";
}
