# FEATURE-0647 — Enigma shell window

**Status:** IN PROGRESS
**Type:** FEATURE
**Run:** feature/2027-01-02-enigma-shell-window

## Objective

The launchpad runs in the `ShellWindow` of Enigma.Avalonia.Desktop 1.6.0. Its title bar has the icon and the title on
the left, and on the right a button for the theme, one for *About* and one for the settings. The navigation is the
shell's bar, on the left, with small icons and tooltips. What the window shows, and where, is chosen in a *Shell* section
of the settings page and kept.

## Context & constraints

- The app has **no menu bar and no status bar**, so neither is added. It has no right panel, and the shell's is not used.
- A strip above every page holds the profile list. The shell has no region for it, and a navigation bar given the
  navigation service makes the page the window's whole content. So the bar is added without the service and bound to it
  by hand, and the content is the strip above the page, as today.
- The shell draws its own title bar, 44 high, inside the window. On Linux (X11) the shadow is inside it too: 40 on each
  side. The sizes of the window grow by as much, so that the pages keep their room.
- Rounded corners are drawn by Avalonia on Linux only. Windows and macOS draw their own frame.
- The shell's hosts are in the order this app already has: dialog, overlay, info bar.
- The library's shell has never been run on Windows or macOS, its own notes say.
- `settings.json` holds the theme and the minimize preference. An unknown value of an enum makes the whole file
  unreadable today; a number out of range is put back to its default (`AppSettings.Normalised`).

## PHASE01 — Enigma.Avalonia.Desktop 1.6.0

**Status:** DONE

1. `Directory.Packages.props`: 1.4.0 → 1.6.0, and the comment above it.
2. Check what 1.5.0 and 1.6.0 changed against the code that uses it: the look of the rail and of its selection, the
   editors, `Orientation`.

**Acceptance criteria**

- The build has no warning beyond the run's baseline, and the whole suite passes.
- No vulnerable package.

## PHASE02 — Shell window and navigation bar

**Status:** TODO

1. `MainWindow` is a `ShellWindow`: icon and title in the title bar, corner radius 6, no `Background` of its own.
2. The navigation bar through `AddNavigationBar`, on the left, `SmallIconWithTooltip`, bound to the navigation service.
   Each entry has its name for a screen reader.
3. The profile strip and the page are the window's content.
4. The hosts are the shell's, with the dialog's sizes kept: `App.RegisterHosts`, `WorkspacePageView` and the tests use
   `DialogHost`, `OverlayHost` and `InfoBarHost`.
5. The window's sizes, as said above.
6. Tests: the title bar, the bar's side and display, the strip above the page, no menu bar, status bar or right panel.

**Acceptance criteria**

- The three pages are reached as before, and a failed navigation is still logged.
- A dialog covers the navigation bar and the strip, and Alt+Left still waits for it to close.
- The window is looked at in both themes.

## PHASE03 — Title bar buttons

**Status:** TODO

1. `ThemeApplier` says whether the dark theme is on screen and when that changes, and switches to the other one.
2. Theme, *About* and *Settings*, in this order, as `ShellTitleBarButton`s with a tooltip and an accessible name.
3. The theme button brings the other theme and stores it. The choice on the settings page follows, and the other way
   round.
4. Tests for the three buttons, from *Follow the system* too.

**Acceptance criteria**

- Each button does what it says, and waits while a dialog is open.
- A theme chosen in one place is the one shown in the other, and after a restart.

## PHASE04 — Shell settings, stored and applied

**Status:** TODO

1. Core: `ShellSettings` in `AppSettings`, with the icon, the title, the three buttons, the side and the display of the
   navigation bar and the corner radius, each with a default. `Normalised` covers them, a missing `shell` included. The
   format version stays 1.
2. `ShellSettingsViewModel` gives them to the window and takes the changes. It keeps no copy.
3. The window follows it, at start and while it runs.
4. Tests: a 1.7.0 file, a round trip, values out of range, a theme change that keeps the shell's settings, the window.

**Acceptance criteria**

- Each setting written in `settings.json` by hand is applied at the next start.
- A file without them gives the defaults of this plan, and keeps its theme.

## PHASE05 — Shell section on the settings page

**Status:** TODO

1. A *Shell* section between *Appearance* and *Launching*, with a card for each setting, applied at once and saved.
2. The card of the corners on Linux only.
3. Tests in the real window. `README.md`: the navigation bar, the title bar and the settings.

**Acceptance criteria**

- Every setting of PHASE04 can be changed on the page, shows its effect at once, and is there after a restart.
- The page is looked at in both themes.

## Out of scope

- The size and the place of the window, which are not remembered today either.
- Moving the profile list into the title bar.
- An unknown name in `settings.json`, which still sets the whole file aside.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The profile strip | Above the pages, as today | The spec says what the title bar holds, and the strip belongs to the pages | The title bar's free slot; the shell's menu row, which would span the navigation bar |
| The theme button | Brings the opposite of what is on screen, saved as *Light* or *Dark* | The spec asks for a light/dark switch; *Follow the system* stays on the settings page | A cycle through three choices, whose next step the icon could not show |
| What can be changed | Icon, title, each button, side and display of the navigation bar, corners | "All that" in the spec | The navigation bar only |
| Corner radius | 6, from 0 to 16 | Relatively small, as the spec asks; the same as Enigma.Backup and Enigma.HardCopy; the library's default is 8 | 8 |
| The corners' card elsewhere than on Linux | Not shown | It would change nothing there | A card that is disabled |
| A change on the page | Applied and saved at once | As the theme is today | A *Save* button |
| Names in `settings.json` | The app's own enums | A user's file must not change with a package | The library's types |
| *Reset to defaults* | None | Not asked for, and the page has none today | A button in the section |
