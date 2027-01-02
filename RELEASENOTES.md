# Release notes

## 1.8.0 — 2027-01-02

A minor release that gives the launchpad a window of its own, and lets you choose what is in it:

- **a title bar** with the icon and the title, and buttons for the theme, *About* and the settings;
- **a slimmer navigation bar**, with small icons whose names are in their tooltips;
- **a Shell section in the settings**, for what shows around the pages and where;
- **forms that show each error in its field**;
- **Enigma.Avalonia.Desktop 1.6.0**.

### The window

- **The launchpad draws its own title bar.** The icon and the title are on the left. On the right, before the window's
  own buttons, are three new ones:
  - **Theme** switches between light and dark, and keeps your choice. *Follow the system* is still on the settings
    page.
  - **About** opens the *About* dialog.
  - **Settings** opens the settings page, which the navigation bar still has.
- **The navigation bar is narrower.** It shows small icons, and each name is in a tooltip.
- **On Linux, the window has rounded corners.** On Windows and macOS, the corners are the system's.

The profile list stays above the pages.

### Choose what shows

The settings page has a new **Shell** section. Each setting applies at once and is saved:

| Setting                           | Choices                                                                | At first    |
|-----------------------------------|------------------------------------------------------------------------|-------------|
| Navigation bar                    | Left, right, top, bottom                                               | Left        |
| Navigation bar entries            | Small icons, small icons and names, large icons, large icons and names | Small icons |
| Application icon, title           | On, off                                                                | On          |
| Theme, About and settings buttons | On, off                                                                | On          |
| Rounded corners (Linux only)      | 0, which is square, to 16                                              | 6           |

### Fields

- The search and the fields of the forms are the editors of Enigma.Avalonia.Desktop. A field that is refused has a red
  frame, with the reason under it.
- Going to a field that has text selects it all, ready to type over. A second click places the cursor.

### Upgrading from 1.7

- **On Windows, install the 1.8.0 MSI**: it replaces 1.7.0, which keeps a single *Enigma Launchpad* in *Installed
  apps*. Your shortcuts, profiles and settings in `%APPDATA%\Enigma.Launchpad` are not touched.
- **On Linux, run `packaging/linux/install.sh` again.**
- **To have the navigation bar of 1.7 back**, choose *Large icons and names* in the *Shell* section.
- **Nothing is converted.** `settings.json` gains a `shell` object, and your theme is kept. 1.7 still opens the file,
  but drops that object when it saves a setting. `launchpad.json` and export files are unchanged.
- **The new window has been run on Linux only.** It has not been tried on Windows or macOS yet.

### Dependencies

| Package                 | From  | To    |
|-------------------------|-------|-------|
| Enigma.Avalonia.Desktop | 1.4.0 | 1.6.0 |

It was the only one with a newer stable version (`dotnet list package --outdated`, 2027-01-02).

### Version

- **1.8.0** is a minor release under Semantic Versioning: it adds to `settings.json` and changes the format of no other
  file. The Windows installer's script is unchanged: it takes the version from `Directory.Build.props`, so
  `buildmsi.ps1` builds `artifacts\Enigma.Launchpad.1.8.0.msi`.

## 1.7.0 — 2026-12-31

A minor release that fixes what a review of the whole application found, and updates every library:

- **your changes are safer**: an icon that arrives late no longer undoes them, a save that fails says so and is tried
  again, and a power cut leaves no empty file;
- **what comes from outside is held back**: huge images, endless downloads, oversized export files and websites that
  point into your own network;
- **documents open, they never run**, on Linux and macOS;
- **Avalonia 12.2.2** and **Enigma.Avalonia.Desktop 1.4.0**.

### Your changes are safer

- **A late icon undoes nothing.** An icon found in the background was saved together with its page's copy of every
  group. When it arrived after you had closed the workspace or changed profile, it could put back older groups over
  your changes. It is now saved as a change to its one shortcut.
- **A save that fails is said, and tried again.** With a data folder that cannot be used, the launchpad starts, works,
  and says that your changes could not be saved. It tries once more when it closes. Shortcuts that cannot be saved no
  longer cost the settings theirs.
- **A data folder you may not enter is not an empty launchpad.** Nothing is saved over it.
- **A power cut leaves the old file or the new one.** Every file is written to the disk before it replaces the
  previous one.
- **A linked file stays linked.** When `launchpad.json` is a symbolic link, into a synchronised folder for example, a
  save updates the file it leads to. On Linux and macOS the file also keeps its permissions.
- **The application ends when the system asks.** SIGTERM and Ctrl+C close it like its window's close button, last saves
  included. It ignored both before, and a session that was ending could wait for it.

### Safer with what comes from outside

- **A document is opened, never run.** On Linux and macOS, a document marked as executable, such as a script, was run
  when its tile was clicked. It now goes to the application your system opens it with.
- **An import shows what a program is started with.** The arguments follow the path in the list, and the tooltip gives
  them in full, so you can see them before you import a shortcut. The export's list shows them too.
- **An export file over 64 MB is refused**, with the reason, before it is read.
- **An icon has a maximum size in pixels.** A small file can hold an enormous picture. A website's icon, or one inside
  an export file, may have 4 million pixels, and an image you pick 40 million; the form says when one is too large.
- **A website cannot lead the icon search into your network.** Its links, manifests and redirects to private addresses
  are not followed. A shortcut to a site of your own network still gets its icon.
- **An icon request ends after 10 seconds**, even when the site keeps sending.

### Smaller fixes

- The shortcut form checks its target away from the window, so typing no longer waits for a slow drive.
- Alt+Left no longer leaves the workspace behind an open dialog.
- When another program holds the clipboard, *Copy path* and *Copy URL* say that nothing was copied, instead of opening
  the error report.
- A profile's long name is shortened, with the whole name in its tooltip. It pushed the badge and the menu out of the
  card.
- The first Enter or Space on a tile after a drag opens it.
- An address without its scheme is accepted when it holds another address, as `example.com/?next=https://other.org`
  does.
- A path holding a character no path can have gets a message under its field, instead of an error report.
- A site without an icon is asked again after a week, not at every start.
- An error that keeps repeating no longer fills the memory: the report details the first 20 and counts the others.
- The Linux menu entry works whatever characters the installation path holds, and can be found with *document* and
  *file*.
- A setting, the empty *Workspaces* page and the Linux menu entry name documents along with the other kinds.
- With Enigma.Avalonia.Desktop 1.4.0, a dialog opens with the keyboard on its main button. A delete question opens on
  *Cancel*, and the forms on their first field.

### Upgrading from 1.6

- **On Windows, install the 1.7.0 MSI**: it replaces 1.6.0, which keeps a single *Enigma Launchpad* in *Installed
  apps*. Your shortcuts, profiles and settings in `%APPDATA%\Enigma.Launchpad` are not touched.
- **On Linux, run `packaging/linux/install.sh` again.**
- **Nothing is converted.** `launchpad.json`, `settings.json` and export files are unchanged, and 1.6 still opens what
  1.7 writes. In the `icons` cache, an empty file now stands for a site without an icon; 1.6 asks that site again.

### Dependencies

Everything is at its latest stable version (`dotnet list package --outdated`, 2026-12-31):

| Package                                                                                 | From    | To     |
|-----------------------------------------------------------------------------------------|---------|--------|
| Enigma.Avalonia.Desktop                                                                 | 1.3.0   | 1.4.0  |
| Enigma.Icons.Avalonia                                                                   | 1.0.0   | 1.1.1  |
| Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent, Avalonia.Fonts.Inter                | 12.1.4  | 12.2.2 |
| Microsoft.Extensions.Hosting, DependencyInjection.Abstractions and Logging.Abstractions | 10.0.14 | 11.0.1 |
| Tests only: Avalonia.Headless                                                           | 12.1.4  | 12.2.2 |
| Tests only: Microsoft.Extensions.DependencyInjection                                    | 10.0.14 | 11.0.1 |
| Tests only: xunit.v3                                                                    | 4.0.2   | 4.0.4  |

- **The Avalonia set is ahead of Enigma.Avalonia.Desktop's minimum.** 1.4.0 asks for 12.1.4 or later, and its authors
  test it on 12.2.2.
- **Avalonia.Skia is now named by the application**, at 12.2.2, to read an image's size before it is decoded. It was
  already there through Avalonia.Desktop, and the tests named it at 12.1.4.
- **The application still runs on .NET 10.** The 11.0 Microsoft.Extensions packages support it.

### Version

- **1.7.0** is a minor release under Semantic Versioning. It changes the format of no file the application reads or
  writes. The Windows installer's script is unchanged: it takes the version from `Directory.Build.props`, so
  `buildmsi.ps1` builds `artifacts\Enigma.Launchpad.1.7.0.msi`.

## 1.6.0 — 2026-11-04

A minor release:

- the **application icon fills its frame**: the same rocket, larger, in the taskbar, the window, the About dialog, the
  Windows installer's shortcuts and the Linux launcher.

### The icon fills its frame

- **The same rocket, larger.** 1.5.0's drawing is kept as it was: its blues, its green flame, its window a hole in the
  body, on a transparent background. It is scaled by about 1.45 and centred, so its longest side now spans 224 of the
  256 units of the frame, where it spanned 155.
- **The same files and sizes.** `app.ico` still holds ten frames, from 16 to 256 pixels. It is in the executable (so
  the taskbar), on the window, and beside the executable as `app.ico`, which the Windows installer gives to its
  desktop and program-menu shortcuts and to *Installed apps*. The About dialog shows its 256-pixel frame, and the
  Linux installer installs eight sizes from `packaging/linux/icons`. The SVG master in `packaging/icon/` is the new
  one.

### Upgrading from 1.5

- **On Windows, install the 1.6.0 MSI**: it replaces 1.5.0, which keeps a single *Enigma Launchpad* in *Installed
  apps*. Your shortcuts, profiles and settings in `%APPDATA%\Enigma.Launchpad` are not touched. Windows caches icons,
  so a shortcut pinned to the taskbar may show the previous icon until you sign out and in again.
- **On Linux, run `packaging/linux/install.sh` again** to get the new icon in the launcher.
- **Nothing is converted.** `launchpad.json`, `settings.json` and export files are unchanged, and 1.5 still opens what
  1.6 writes.

### Dependencies

- **The Avalonia set stays at 12.1.4**, with Enigma.Avalonia.Desktop **1.3.0**. Avalonia 12.1.5 is out, but
  Enigma.Avalonia.Desktop 1.3.0, still the latest, is built against 12.1.4, and the set moves only with it. Nothing
  else is outdated (`dotnet list package --outdated`, 2026-11-04).

### Version

- **1.6.0** is a minor release under Semantic Versioning. It changes the icon's artwork. It changes no file the
  application reads or writes, and moves no dependency of the application. The Windows installer's script is
  unchanged: it takes the version from `Directory.Build.props`, so `buildmsi.ps1` builds
  `artifacts\Enigma.Launchpad.1.6.0.msi`.

## 1.5.0 — 2026-11-03

A minor release:

- the **application icon drops its dark tile**: the rocket stands on a transparent background in the taskbar, the
  window, the About dialog and the Linux launcher;
- a **Windows installer in one command**: `packaging\windows\buildmsi.ps1`, or `buildmsi.bat`, cleans the
  repository, publishes, and builds `artifacts\Enigma.Launchpad.1.5.0.msi`, which upgrades an installed 1.4.

### The icon without its tile

- **The same rocket, without the dark rounded square.** Its body keeps its blues and its flame its green, and its
  window, a dark disc before, is now a hole: the background shows through it. It stands on whatever is behind it.
- **The same files and sizes.** `app.ico` still holds ten frames, from 16 to 256 pixels. It is in the executable, on
  the window, and beside the executable as `app.ico`. The About dialog shows its 256-pixel frame, and the Linux
  installer installs eight sizes from `packaging/linux/icons`. The SVG master in `packaging/icon/` is the new one.

### The Windows installer

- **One command, from any directory**: `packaging\windows\buildmsi.ps1`, or `buildmsi.bat` from a `cmd` prompt.

  | Step                | What it does                                                                                                   |
  |---------------------|----------------------------------------------------------------------------------------------------------------|
  | 1. `git clean -dxf` | Deletes every file git does not track: build output, `artifacts\`, IDE folders, and any new file not yet added |
  | 2. `publish.ps1`    | The usual publish: `-c Release -r win-x64 -p:PublishReadyToRun=true`                                           |
  | 3. Enigma.Msi       | Packages the publish folder, uncompressed so it builds fast, into `artifacts\Enigma.Launchpad.X.Y.Z.msi`       |

- **What the MSI installs**: **Enigma Launchpad** for all users, in `%ProgramFiles%\Enigma Launchpad`, with a shortcut
  on the desktop and one in the program menu, both with the application's icon. In *Installed apps* it shows as
  Enigma Launchpad by Josué Clément. The installed application runs on the .NET 10 runtime.
- **It replaces the installed version.** Every MSI carries the upgrade code of the one that installed 1.4.0. The code
  is written once in the script, and `WindowsInstallerScriptTests` pins it.
- **The version is the one in `Directory.Build.props`.** The profile the MSI was built from is kept beside it, as
  `Enigma.Launchpad.X.Y.Z.msipkg.json`. Nothing about the installer is edited for a release.
- **What it needs:** Windows, git, the .NET 10 SDK and the WiX CLI (`dotnet tool install --global wix`). The script
  checks them before it cleans anything. A copy of Enigma.Msi's worker (1.7.0) is in
  `packaging\windows\Enigma.Msi.Worker\`, so there is nothing else to install.
- **Commit or move new files first:** `git clean -dxf` deletes them.

### Upgrading from 1.4

- **On Windows, install the 1.5.0 MSI**: it replaces 1.4.0, which keeps a single *Enigma Launchpad* in *Installed
  apps*. Your shortcuts, profiles and settings in `%APPDATA%\Enigma.Launchpad` are not touched.
- **On Linux, run `packaging/linux/install.sh` again** to get the new icon in the launcher.
- **Nothing is converted.** `launchpad.json`, `settings.json` and export files are unchanged, and 1.4 still opens what
  1.5 writes.

### Dependencies

- **The Avalonia set stays at 12.1.4**, with Enigma.Avalonia.Desktop **1.3.0**. Avalonia 12.1.5 is out, but
  Enigma.Avalonia.Desktop 1.3.0, still the latest, is built against 12.1.4, and the set moves only with it. Nothing
  else is outdated (`dotnet list package --outdated`, 2026-11-03).
- The installer build uses Enigma.Msi 1.7.0's worker, on WixSharp_wix4 2.14.2. It is a build tool and is not part of
  the application.

### Version

- **1.5.0** is a minor release under Semantic Versioning. It changes the icon's artwork and adds the Windows installer
  build. It changes no file the application reads or writes, and moves no dependency of the application.

## 1.4.0 — 2026-10-29

A minor release that brings Enigma Launchpad in line with the other Enigma applications:

- an **About dialog**, the same in every Enigma app;
- a **safety net**: an error nothing else handles is shown in a dialog, and the application keeps running;
- **publish scripts** for Windows and Linux, and the icon as a file beside the executable;
- on Linux, **eight icon sizes and no scalable icon**, as the other Enigma apps install.

### About

- **Settings → About Enigma Launchpad** opens the About dialog every Enigma app shows. It holds:
  - the icon and the name;
  - the version;
  - the build, the first seven characters of the commit it was made from, which you can select and copy for a bug
    report;
  - the copyright.
- The Settings page's About card still shows the version beside the new button.

### When something goes wrong

- **An error nothing else handles no longer closes the application.** A command, a click or background work that
  fails unexpectedly opens a **Something went wrong** dialog, which says:
  - that the application is still running;
  - what went wrong;
  - how many more errors came while it was open;
  - the details, with **Copy details**, for a bug report.
- **One dialog at a time.** Errors that come while it waits or is open are counted into it, and an error you have just
  closed is not shown again for a minute.
- **The dialog never interrupts a question.** It waits for the one on screen to be answered.
- **A cancellation you asked for is not an error**, and shows nothing.
- **Every such error is logged**, the ones not shown included.
- An error that escapes on a thread with nothing above it still ends the process, as .NET requires. It is logged
  first.
- Failures the application already explains in its own words, such as a file it could not read or write, are told
  as before.

### Publishing and installing

- **Publish scripts.** Each publishes from any directory, compiled ReadyToRun, for an installed .NET 10 runtime:

  | Platform | Script                                           | Result                                                                |
  |----------|--------------------------------------------------|-----------------------------------------------------------------------|
  | Windows  | `packaging\windows\publish.ps1` or `publish.bat` | `src\Enigma.Launchpad.Desktop\bin\Release\net10.0\win-x64\publish\`   |
  | Linux    | `packaging/linux/publish.sh`                     | `src/Enigma.Launchpad.Desktop/bin/Release/net10.0/linux-x64/publish/` |

- **`app.ico` beside the executable** in the build output and the publish folder, for shortcuts, launchers and
  installers to point at.
- **The icon's SVG master** is in `packaging/icon/`.
- **On Linux, eight icon sizes and no scalable one.** `install.sh` installs the 16 to 256 pixel PNGs, as the other
  Enigma apps do. The scalable SVG that 1.3 added under `hicolor/scalable/apps` is no longer installed.

### Upgrading from 1.3

- **Nothing is converted.** `launchpad.json`, `settings.json` and export files are unchanged, and 1.3 still opens what
  1.4 writes.
- **On Linux**, run `packaging/linux/install.sh` again to upgrade in place. It replaces the eight icons. Neither it
  nor `uninstall.sh` touches the scalable icon 1.3 installed any more: delete
  `~/.local/share/icons/hicolor/scalable/apps/enigma-launchpad.svg` yourself if you want it gone.

### Dependencies

- **Avalonia** 12.1.1 → **12.1.4**: Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent, Avalonia.Fonts.Inter, and,
  in the tests, Avalonia.Headless and Avalonia.Skia. The set moves as a whole.
- **Enigma.Avalonia.Desktop** 1.2.0 → **1.3.0**, the release built on Avalonia 12.1.4. No API or theme key changed.
- Nothing is outdated after these.

### Version

- **1.4.0** is a minor release under Semantic Versioning: new features, and no change to any file the application
  reads or writes.

## 1.3.0 — 2026-10-28

A minor release:

- a **new application icon**: a rocket on a dark rounded square;
- on Linux, the installer adds a **96 px size and a scalable icon**.

### Application icon

- **The icon is a rocket in soft blues and green on a dark rounded square.** It replaces the launch glyph on a blue
  square, everywhere the application shows one:
  - the window and the taskbar, on every platform;
  - the `.exe` in Explorer, on Windows;
  - the application launcher, on Linux.
- **The `.ico` holds ten sizes**, from 16 to 256 pixels, against seven before. The 20, 40 and 96 pixel sizes
  give a scaled display a sharp frame.

### Install on Linux

- **Eight sizes and a scalable one.** `install.sh` puts the icon under `~/.local/share/icons/hicolor`:
  - 16, 24, 32, 48, 64, 96, 128 and 256 pixels as PNGs (96 is new);
  - an SVG under `scalable/apps`, also new, for any size the PNGs do not have.
- **`uninstall.sh` removes all nine.**

### Upgrading from 1.2

- **Nothing is converted.** `launchpad.json`, `settings.json` and export files are as 1.2 left them, and 1.2 still
  opens them.
- **On Linux, run `packaging/linux/install.sh` again.** It replaces the application and the icons in place. A desktop
  that cached the old icon may show it until its next refresh, or until you log in again.

### Dependencies

- **Microsoft.Extensions**, 10.0.13 → **10.0.14**, a .NET servicing update:
  - DependencyInjection.Abstractions;
  - Logging.Abstractions;
  - Hosting;
  - DependencyInjection, in the tests.
- **The Avalonia set is held back at 12.1.1**, with Enigma.Avalonia.Desktop **1.2.0**. Avalonia 12.1.4 and
  Enigma.Avalonia.Desktop 1.3.0 are out, but the set moves as a whole and in a release of its own.

### Version

- **1.3.0** is a minor release under Semantic Versioning. It changes the application's look and the Linux install,
  not its data: 1.2 and 1.3 read each other's files.

## 1.2.0 — 2026-10-15

A minor release:

- **group columns**: a group takes the full line of a workspace, two thirds or one third of it, and groups whose
  widths fit together share a line;
- a group can be **dragged beside another one**, onto its line.

### Group columns

- **A group's menu has a Width submenu**, after *Rename…*: *Full width*, *Two thirds* and *One third*. The current
  width is checked, and a change is saved.
- **Groups are laid out in lines of three columns, in their order.** A group that does not fit in what is left of a
  line starts the next one:
  - three ⅓ groups, a ⅔ and a ⅓, or a ⅓ and a ⅔ share a line;
  - a full-width group is alone on its line.
- **Cards on a shared line** sit at its top, each at its own height, so a folded group stays a header.
- **In a narrow window** — when a third of the line cannot hold a tile — every group takes the whole line, in order.
  The widths are kept, and come back when the window is wide enough again.
- **New groups take the full line**, as do all the groups you had: a workspace looks as it did until you change a
  width.

### Drag and drop

- **Drop a group beside another one.** Over a card narrower than the line, the group lands on the side of the card
  the pointer is over; over the empty end of a line, after its last card. Over a card that takes the whole line, the
  upper half is before it and the lower half after it, as before.
- **The dashed gap is as wide as the dragged group**: beside a card when it fits on that line, on a line of its own
  otherwise. The cards after it make room, and the gap holds still while they move.
- **The copy of a dragged group is as wide as its card** and follows the pointer both ways, inside the list. A
  full-width group's copy still moves up and down only.
- The rules are unchanged:
  - groups reorder whatever their kind;
  - a tile goes only to a group of its own kind;
  - dropping an item where it already is moves nothing.

### Changes

- **Move earlier and Move later.** In a group's menu, *Move up* and *Move down* are now *Move earlier* and *Move
  later*, with left and right arrows, as on tiles: in columns, the next group may sit beside a group rather than
  below it.
- **Narrow cards.** A long group name is trimmed with an ellipsis, with its count right after it. The sentence of an
  empty group wraps.
- **Export files carry the widths** that are not full: `twoThirds`, `oneThird`.
  - An import gives a group it adds its width; a group merged into one you have keeps yours.
  - A width this version does not know is read as the full width, and nothing is skipped for it.

### Upgrading from 1.1

- **Nothing is converted.** `launchpad.json` stays at format version 3:
  - each group gains a `width`;
  - a group without one, as 1.1 writes them all, takes the full line;
  - no copy of the file is made.
- **`settings.json` is unchanged.**
- **Export files stay at format version 2.** 1.1's exports import into 1.2 at full width. 1.2's import into 1.1,
  which ignores the widths.
- **Going back to 1.1:**
  - 1.1 opens a file 1.2 wrote, and shows every group at full width;
  - its next save writes the groups without their widths, so they are gone if you come back to 1.2.

### Dependencies

- None moved: only the Avalonia set is outdated.
- The Avalonia set is still held back at **12.1.1** with Enigma.Avalonia.Desktop 1.2.0, which is still its latest.
  12.1.4 is out, but the set moves as a whole.

### Version

- **1.2.0** is a minor release under Semantic Versioning. It adds group columns and dragging a group beside another
  one. The file format is unchanged: a 1.1 file opens as it was, and 1.1 still opens a 1.2 file.

## 1.1.0 — 2026-10-14

A minor release:

- **workspaces** take the place of the Applications, Directories and URLs pages. Each is a collection of its own,
  with a title, a description and a glyph, holding groups of every kind side by side. Your shortcuts move into one on
  their own;
- a fourth kind of shortcut, **documents**: any file, opened with the application your system opens it with;
- an application can be a **command** found on the `PATH` — `code`, `git`, `notepad` — instead of a full path;
- dragging in a workspace shows **where the item will land**, and a copy of it follows the pointer.

### Workspaces

- **The Workspaces page** is first in the navigation rail, and the launchpad opens on it. It shows the profile's
  workspaces as cards:
  - each card has its glyph, its title, its description, and how many groups and shortcuts it holds;
  - the search box above them filters the cards by title and description.
- **New workspace** asks for a title, a description of up to 200 characters and a glyph, one of 44. A title is
  required and must differ from the profile's other workspaces, ignoring case.
- **A card's ⋯ menu:**
  - *Open*;
  - *Edit…*;
  - *Duplicate…*, which proposes "*title* (copy)";
  - *Move up* and *Move down*;
  - *Delete…*, which asks first and says what goes with the workspace.
- **Open a workspace** by clicking its card, or pressing Enter on it. It takes the place of the list. The arrow at
  the top left, or Alt+Left, goes back.
- **In a workspace, groups of every kind sit side by side.**
  - **New group** asks which kind it holds: applications, folders, links or documents. An empty workspace offers one
    button per kind.
  - A group's name must differ only from the workspace's other groups of the same kind.
  - **Move to workspace…**, in a group's menu, moves it with its shortcuts to another workspace of the profile. It is
    refused when that workspace already has a group of the same name and kind.

### Documents

- **A documents group** holds files of any type. Clicking a tile, or pressing Enter on it, opens the file with the
  application your system uses for it.
- **The form** asks for the file. Browse… picks one, and names a nameless shortcut after the file, without its
  extension. A folder is refused; it belongs in a folders group.
- **The tile** has *Copy path* among its buttons, and *Show in folder* and *Try to get icon* in its menu. On Windows it
  shows the file's own icon.
- A file that no longer exists is not opened; the launchpad says so.

### Commands as applications

- **An application's target can be a command:** a program's name, such as `code`, `git` or `notepad`, with no folder.
  The form's field reads *Program or command*.
- **It is kept as you typed it** and looked up on the `PATH` each time it is opened. So it follows the `PATH`, and
  works on another machine that has the program.
- **The form checks it.** A name that nothing on the `PATH` answers is refused and named. When the text has a space,
  the form adds that arguments go in *Default arguments*.
- **Where it runs:** a command starts in your home folder. The current folder is never searched for it, so a program
  dropped wherever the launchpad runs cannot stand in for the one you meant.
- **On Windows:**
  - the `PATHEXT` extensions are tried;
  - the user's and the machine's `PATH` are read afresh each time, so a tool installed while the launchpad runs is
    found without restarting it.
- **Elsewhere,** only a file that may be executed counts.
- *Show in folder* and the program's icon follow the command to the program it finds.

### Drag and drop

- **A dashed slot opens where the item will land.** The groups below it, or the tiles after it, move to make room,
  and the slot holds still while they move.
- **A copy of what you drag follows the pointer:**
  - a tile is carried whole, from where you took hold of it;
  - a group is carried as its header, up and down;
  - the item itself stays faded in its place.
- **Dropping an item where it already is** moves nothing, and is no longer refused: a drag no longer starts on a
  refusal cursor.
- The rules are unchanged:
  - groups reorder whatever their kind;
  - a tile goes only to a group of its own kind.

### Changes

- **The Applications, Directories and URLs pages are gone.** The rail holds **Workspaces**, with **Profiles** and
  **Settings** at its foot. Your groups are in a workspace (see *Upgrading from 1.0*).
- **Folders and links.** A group of directories is a *folders* group, and a group of URLs a *links* group.
- **The Profiles page** sums a profile up as its workspaces and shortcuts.
- **Export and import carry workspaces:**
  - *Export…* writes the workspaces, groups and shortcuts you tick, each group with its kind;
  - *Import…* adds a workspace titled like an existing one into it. A group named like one of that workspace's groups
    of the same kind receives its shortcuts there.

### Upgrading from 1.0

- **Your shortcuts move into a workspace on their own.** At the first start:
  - each profile's groups go into one workspace called *Shortcuts* — applications first, then folders, then links —
    each group keeping its kind;
  - a profile with no groups gets no workspace.
- **`launchpad.json` moves to format version 3.**
  - The first time 1.1 reads the 1.0 file, it copies it to `launchpad.v2.backup.json` beside it. That copy is never
    replaced.
  - The file itself is saved in the new format at the next change.
- **Export files written by 1.0 still import,** into one *Shortcuts* workspace. 1.1 writes exports in format
  version 2, which 1.0 refuses.
- **`settings.json` is unchanged.**
- **Going back to 1.0:**
  - 1.0 cannot read a version 3 file. It would keep it aside as `launchpad.corrupt-<timestamp>.json` and start empty;
  - to go back, quit the launchpad and copy `launchpad.v2.backup.json` over `launchpad.json` before starting 1.0;
  - what you changed in 1.1 is not in that copy.

### Dependencies

- Microsoft.Extensions.DependencyInjection.Abstractions, Microsoft.Extensions.Logging.Abstractions and
  Microsoft.Extensions.Hosting 10.0.12 → 10.0.13.
- Microsoft.Extensions.DependencyInjection 10.0.12 → 10.0.13 and xunit.v3 4.0.1 → 4.0.2 (the test projects only).
- The Avalonia set is still held back at **12.1.1** with Enigma.Avalonia.Desktop 1.2.0. 12.1.4 is out, but the set
  moves as a whole.

### Version

- **1.1.0** is a minor release under Semantic Versioning. It adds workspaces, documents and commands, and makes drag
  and drop clearer. Workspaces replace the three category pages, but they hold the same groups: nothing you saved is
  lost, and 1.0's export files still import.

## 1.0.0 — 2026-10-13

The first release: a desktop launcher for your applications, folders and websites. Each kind is a page of its own,
the shortcuts are arranged in groups you shape, and everything is kept in one readable file. It runs on Windows,
Linux and macOS from the same code.

### Shortcuts and groups

- Three pages in the navigation rail — **Applications**, **Directories** and **URLs** — each holding its shortcuts in
  groups you create, rename, fold, reorder and delete.
- Add a shortcut with a group's **+**. **Browse…** picks a program or a folder.
- The form takes a name, a target, default arguments for an application, an optional description of up to 200
  characters, and an icon.
- It refuses a blank name, a relative path, or an address other than http or https, and says why under the field.
- Drag a group by its grip, or a tile, to reorder them. Drop a tile on another group of the same page to move it
  there.

### Tiles

- Click a tile, or press Enter on it, to open it.
- Right-click it to:
  - edit it;
  - try to get its icon again;
  - copy its target;
  - show it in its folder;
  - move it to another group;
  - delete it.
- Hover a tile, or give it the keyboard focus, for its own buttons:
  - on an application, *Run with arguments…*, which starts it once with other arguments than its default ones,
    without changing the shortcut;
  - on a folder, *Open in terminal* and *Copy path*;
  - on a link, *Copy URL*.
- A shortcut's description shows on its tile, under the icon and the name.

### Icons

- An application tile shows the program's own icon, on Windows.
- A link tile shows the website's icon. The launchpad finds it by asking the site itself — its home page, the web
  app manifest it links and its icon files. It never fetches the address the shortcut points to, sends no cookies,
  and asks each site at most once a week.
- Icons found are cached, so a new shortcut to a site seen before gets its icon at once. A site that cannot be
  reached keeps the icon it had.
- An icon can also be an image you choose in the form.
- Every icon is kept with its shortcut, so it is back at the next start without asking the system or the site
  again.

### Profiles

- Profiles keep separate sets of shortcuts — say *Work* and *Home* — each with its own applications, directories and
  URLs.
- Pick the profile in use from the **Profile** list at the top of the window.
- Create, duplicate, rename, reorder, use or delete profiles on the **Profiles** page.

### Export and import

- *Export…* writes the groups and shortcuts you tick to a small JSON file. It holds names, targets, arguments,
  descriptions and icons.
- *Import…* adds the ones you tick to a profile:
  - a group named like an existing one receives its shortcuts there;
  - shortcuts it already holds are skipped, so importing a file twice adds nothing.
- A file that is not an export, or is damaged, is refused with the reason.
- An entry the form would refuse is left out, and the import says how many were. An icon that is not a PNG image, or
  is over 256 KB, is dropped and its shortcut kept.

### Settings and your data

- The **Settings** page chooses the theme — light, dark, or following the system — and whether the launchpad
  minimizes itself once a shortcut is opened. It shows where your data lives and opens that folder.
- Everything is saved after every change, atomically, to `launchpad.json` in your per-user application-data folder,
  with your preferences beside it in `settings.json`.
- A file that cannot be read is kept aside as `*.corrupt-<timestamp>.json` and never overwritten.

### Installing

- On Linux, `packaging/linux/install.sh` builds and installs the application for you — no root, nothing outside your
  home directory. You get **Enigma Launchpad** in your application launcher, an `enigma-launchpad` command, and its
  icon.
- The .NET runtime is bundled by default; `--framework-dependent` uses an installed one instead.
- Run it again to upgrade. `packaging/linux/uninstall.sh` takes it all away and leaves your shortcuts and settings
  alone.

### Compatibility

- Windows 10/11, Linux (X11) and macOS, from the same code. Programs' own icons are read on Windows only. Elsewhere
  an application tile shows its kind's icon, or the image you chose.
- .NET 10: bundled with the application by the Linux installer, or installed, for a framework-dependent build.
- Data files from the development builds (0.1.0) load as they are. A file written before profiles existed is read
  into a single *Default* profile.

### Version

- Initial release: **1.0.0**.
