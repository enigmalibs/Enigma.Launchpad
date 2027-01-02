# FEATURE-0647-PHASE02 — Shell window and navigation bar

**Item:** FEATURE-0647 — Enigma shell window
**Run:** feature/2027-01-02-enigma-shell-window

## Summary

`MainWindow` is the library's `ShellWindow`.

- Its title bar shows the application's icon and the title on the left, and the window's own buttons on the right.
- The navigation bar is added with `AddNavigationBar`, on the left, with small icons and tooltips, and bound to the
  navigation service. Each entry has its name for a screen reader too.
- The content is the strip with the profile list, above the page, as before.
- The hosts of the dialogs, the overlay and the banners are the shell's. A dialog covers the navigation bar and the
  strip.
- The corner radius is 6. Avalonia applies it on Linux (X11) only.
- No menu bar, no status bar, and the shell's right panel is not set.

## Files/modules touched

- Modified: `src/Enigma.Launchpad.Desktop/Views/MainWindow.axaml` and `.axaml.cs`, `App.axaml.cs`,
  `ViewModels/MainWindowViewModel.cs`, `Views/Pages/WorkspacePageView.axaml.cs`
- Modified: `tests/Enigma.Launchpad.Desktop.UnitTests/MainWindowTests.cs`, and the eight test files that name the
  dialog host (`HostDialog` is `DialogHost` now)
- Created: `docs/done/FEATURE-0647-PHASE02.md`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-0647.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The window's sizes | 804 high instead of 760, at least 564 instead of 520; on Linux 80 more each way | The title bar, and on Linux the shadow, are inside the window now: the pages keep their room |
| The title bar's image | `app-256.png`, scaled to 20 | The largest frame is sharp on a screen of any density, and the asset was there |

## Deviations & follow-ups

- The library notes that X11 places a window by its outer edge, shadow included, so a tiled window keeps a gap around
  it. That is for Enigma.Avalonia.Desktop.
- Not run on Windows or macOS, where the library's shell has never been run either.

## Build/test evidence

- Baseline: the run's, in `docs/done/FEATURE-0647-PHASE01.md`.
- After: `dotnet build Enigma.Launchpad.slnx --no-incremental`: 0 warnings, 0 errors. 1,184 tests: 1,177 passed, 7
  skipped (Windows only), 0 failed. Five tests added.
- The real application on a private off-screen X11 screen: it starts, draws its own frame and title bar, asks for a
  smallest size of 840 by 644, and ends with exit code 0 on SIGTERM.
- Both themes were looked at in headless renders: the Workspaces page, the settings page and the shortcut form.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing became wrong: the README's navigation rail is still at the left, with Profiles and Settings at its foot.
  It tells of the title bar in PHASE05, with the settings.
