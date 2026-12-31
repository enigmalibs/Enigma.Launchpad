using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Core.Validation;
using Enigma.Launchpad.Desktop.Services;

namespace Enigma.Launchpad.Desktop.ViewModels.Pages;

/// <summary>
/// The Profiles page: every profile as a card, and the ways to create, use, rename, copy, export, import into,
/// reorder and delete them.
/// </summary>
/// <remarks>
/// The page keeps no state of its own beyond the cards: every change goes to the session, and the cards are built
/// again from the session whenever the profiles change — here, or from the profile list at the top of the window —
/// and whenever the page appears, so the counts follow edits made in the workspaces.
/// </remarks>
public sealed class ProfilesPageViewModel : ObservableObject, INavigationViewModel
{
    private readonly ILaunchpadSession _session;
    private readonly IShortcutValidator _validator;
    private readonly ILaunchpadDialogs _dialogs;
    private readonly ProfileTransfer _transfer;

    /// <summary>
    /// Initialises a new instance.
    /// </summary>
    /// <param name="session">The launchpad document.</param>
    /// <param name="validator">The rules a profile's name must meet.</param>
    /// <param name="dialogs">The questions asked of the user.</param>
    /// <param name="transfer">Exports from profiles to files, and reads what to import.</param>
    public ProfilesPageViewModel(
        ILaunchpadSession session,
        IShortcutValidator validator,
        ILaunchpadDialogs dialogs,
        ProfileTransfer transfer)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(dialogs);
        ArgumentNullException.ThrowIfNull(transfer);

        _session = session;
        _validator = validator;
        _dialogs = dialogs;
        _transfer = transfer;

        _session.ProfilesChanged += OnProfilesChanged;
        NewProfileCommand = new AsyncRelayCommand(NewProfileAsync);
    }

    /// <summary>
    /// Gets the profiles, in display order.
    /// </summary>
    public ObservableCollection<ProfileItemViewModel> Profiles { get; } = [];

    /// <summary>
    /// Gets the command creating an empty profile at the end of the list.
    /// </summary>
    public AsyncRelayCommand NewProfileCommand { get; }

    /// <inheritdoc />
    public async Task OnAppearingAsync(object? parameter = null)
    {
        await _session.LoadAsync();
        ReadProfiles();
    }

    /// <inheritdoc />
    public Task<bool> OnDisappearingAsync() => Task.FromResult(true);

    /// <summary>
    /// Puts a profile in use.
    /// </summary>
    /// <param name="profile">The profile.</param>
    internal void Use(ProfileItemViewModel profile) => _session.SwitchProfile(profile.Id);

    /// <summary>
    /// Asks for a profile's new name and applies it.
    /// </summary>
    /// <param name="profile">The profile to rename.</param>
    /// <returns>A task that completes once the user has answered.</returns>
    internal async Task RenameAsync(ProfileItemViewModel profile)
    {
        string? name = await _dialogs.PromptNameAsync(
            "Rename profile",
            "Profile name",
            "Rename",
            profile.Name,
            candidate => _validator.ValidateProfileName(candidate, NamesExcept(profile)));

        if ((name is null) || (name == profile.Name))
        {
            return;
        }

        _session.RenameProfile(profile.Id, name);
    }

    /// <summary>
    /// Asks for a name and copies a profile under it, right after the original.
    /// </summary>
    /// <param name="profile">The profile to copy.</param>
    /// <returns>A task that completes once the user has answered.</returns>
    internal async Task DuplicateAsync(ProfileItemViewModel profile)
    {
        string? name = await _dialogs.PromptNameAsync(
            "Duplicate profile",
            "Name of the copy",
            "Duplicate",
            CopyName(profile.Name, Profiles.Select(other => other.Name)),
            candidate => _validator.ValidateProfileName(candidate, Profiles.Select(other => other.Name)));

        if (name is null)
        {
            return;
        }

        _session.DuplicateProfile(profile.Id, name);
    }

    /// <summary>
    /// Writes the workspaces, groups and shortcuts of a profile the user ticks to a file the user chooses.
    /// </summary>
    /// <param name="profile">The profile to export from.</param>
    /// <returns>A task that completes once the file is written, or the user has cancelled.</returns>
    internal async Task ExportAsync(ProfileItemViewModel profile)
    {
        if ((Stored(profile) is not { } stored) || (stored.CountWorkspaces() == 0))
        {
            return;
        }

        await _transfer.ExportAsync(stored);
    }

    /// <summary>
    /// Reads a file the user chooses and adds the workspaces, groups and shortcuts the user ticks to a profile: a
    /// workspace titled like one of the profile's own adds its groups to it, a group named like one of that
    /// workspace's groups of the same kind adds its shortcuts to it, and a shortcut already there is skipped.
    /// </summary>
    /// <param name="profile">The profile to import into.</param>
    /// <returns>A task that completes once the import is done, refused, or cancelled.</returns>
    internal async Task ImportAsync(ProfileItemViewModel profile)
    {
        if (Stored(profile) is not { } target)
        {
            return;
        }

        Profile? chosen = await _transfer.ChooseImportAsync(target);

        // Counted from the profile as it is right before the import, so the numbers say what the import added.
        if ((chosen is null) || (Stored(profile) is not { } before))
        {
            return;
        }

        _session.ImportIntoProfile(before.Id, chosen);

        Profile after = Stored(profile) ?? before;
        _transfer.SayImported(before, after);
    }

    /// <summary>
    /// Deletes a profile with everything in it, once the user has confirmed.
    /// </summary>
    /// <param name="profile">The profile to delete.</param>
    /// <returns>A task that completes once the user has answered.</returns>
    internal async Task DeleteAsync(ProfileItemViewModel profile)
    {
        if (!profile.DeleteCommand.CanExecute(null))
        {
            return;
        }

        Profile? stored = _session.Profiles.FirstOrDefault(candidate => candidate.Id == profile.Id);

        if (stored is null)
        {
            return;
        }

        string message = stored.CountWorkspaces() == 0
            ? "This cannot be undone."
            : $"Its {ProfileItemViewModel.Summarise(stored.CountWorkspaces(), stored.CountShortcuts())} will be deleted with it. This cannot be undone.";

        if (profile.IsActive)
        {
            message += " Another profile will be put in use.";
        }

        if (!await _dialogs.ConfirmDeleteAsync($"Delete the profile “{profile.Name}”?", message, "Delete"))
        {
            return;
        }

        _session.DeleteProfile(profile.Id);
    }

    /// <summary>
    /// Moves a profile by an offset in the list.
    /// </summary>
    /// <param name="profile">The profile.</param>
    /// <param name="offset">How many places, negative for up.</param>
    internal void Move(ProfileItemViewModel profile, int offset)
    {
        if (_session.CanMoveProfile(profile.Id, offset))
        {
            _session.MoveProfile(profile.Id, offset);
        }
    }

    /// <summary>
    /// Proposes a name for a copy that no profile has yet: "Work (copy)", then "Work (copy 2)", and so on.
    /// </summary>
    /// <param name="name">The original's name.</param>
    /// <param name="existingNames">Every profile's name.</param>
    /// <returns>The proposal.</returns>
    internal static string CopyName(string name, IEnumerable<string> existingNames)
    {
        HashSet<string> taken = new(existingNames.Select(existing => existing.Trim()), StringComparer.OrdinalIgnoreCase);
        string candidate = $"{name} (copy)";

        for (int number = 2; taken.Contains(candidate); number++)
        {
            candidate = string.Create(CultureInfo.InvariantCulture, $"{name} (copy {number})");
        }

        return candidate;
    }

    private Profile? Stored(ProfileItemViewModel profile) => _session.Profiles.FirstOrDefault(candidate => candidate.Id == profile.Id);

    private async Task NewProfileAsync()
    {
        string? name = await _dialogs.PromptNameAsync(
            "New profile",
            "Profile name",
            "Create",
            null,
            candidate => _validator.ValidateProfileName(candidate, Profiles.Select(profile => profile.Name)));

        if (name is null)
        {
            return;
        }

        _session.AddProfile(name);
    }

    private IEnumerable<string> NamesExcept(ProfileItemViewModel profile)
        => Profiles.Where(other => other.Id != profile.Id).Select(other => other.Name);

    private void ReadProfiles()
    {
        IReadOnlyList<Profile> profiles = _session.Profiles;
        Guid active = _session.ActiveProfile.Id;

        Profiles.Clear();

        foreach (Profile profile in profiles)
        {
            Profiles.Add(new ProfileItemViewModel(
                this,
                profile,
                isActive: profile.Id == active,
                canDelete: profiles.Count > 1,
                canMoveUp: _session.CanMoveProfile(profile.Id, -1),
                canMoveDown: _session.CanMoveProfile(profile.Id, 1)));
        }
    }

    private void OnProfilesChanged(object? sender, EventArgs e) => ReadProfiles();
}
