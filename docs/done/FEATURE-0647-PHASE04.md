# FEATURE-0647-PHASE04 — Shell settings, stored and applied

**Item:** FEATURE-0647 — Enigma shell window
**Run:** feature/2027-01-02-enigma-shell-window

## Summary

What the window has around the pages is in `settings.json` now, in a `shell` object, and the window follows it at the
start and while it runs. There is no page for it yet: that is PHASE05.

| Setting                                                  | Values                                                            | Default     |
|----------------------------------------------------------|-------------------------------------------------------------------|-------------|
| `showIcon`, `showTitle`                                  | `true`, `false`                                                   | `true`      |
| `showThemeButton`, `showAboutButton`, `showSettingsButton` | `true`, `false`                                                 | `true`      |
| `navigationSide`                                         | `left`, `right`, `top`, `bottom`                                  | `left`      |
| `navigationDisplay`                                      | `smallIcon`, `smallIconAndTitle`, `largeIcon`, `largeIconAndTitle` | `smallIcon` |
| `cornerRadius`                                           | 0 to 16                                                           | 6           |

A file of 1.7.0, which has no `shell`, gets the defaults and keeps its theme. The format version stays 1. A number out
of range, or `"shell": null`, is put back to the default.

## Files/modules touched

- Created: `src/Enigma.Launchpad.Core/Settings/ShellSettings.cs`, `NavigationSide.cs`, `NavigationDisplay.cs`
- Modified: `src/Enigma.Launchpad.Core/Settings/AppSettings.cs`
- Created: `src/Enigma.Launchpad.Desktop/ViewModels/ShellSettingsViewModel.cs`
- Modified: `src/Enigma.Launchpad.Desktop/ViewModels/MainWindowViewModel.cs`, `Views/MainWindow.axaml` and `.axaml.cs`,
  `DependencyInjection/ServiceCollectionExtensions.cs`, `Themes/Styles.axaml`, `Views/Pages/WorkspacePageView.axaml`,
  `Views/Pages/WorkspacesPageView.axaml`
- Created: `tests/Enigma.Launchpad.Desktop.UnitTests/ShellSettingsTests.cs`
- Modified: `tests/Enigma.Launchpad.Core.UnitTests/Settings/SettingsServiceTests.cs`,
  `tests/Enigma.Launchpad.Desktop.UnitTests/CompositionRootTests.cs`, `Infrastructure/WindowHarness.cs`
- Created: `docs/done/FEATURE-0647-PHASE04.md`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-0647.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| A radius out of range | The default | It is what `Normalised` does with every other value it cannot act on |
| A page's description that does not fit | Ends with an ellipsis, from the style | With the names beside the icons, the smallest window cut the one of the Workspaces page through a letter; the two places that trimmed already no longer say it themselves |

## Deviations & follow-ups

- A `cornerRadius` that is not a whole number sets the whole file aside, as an unknown name does today (out of scope in
  the plan).

## Build/test evidence

- Baseline: the run's, in `docs/done/FEATURE-0647-PHASE01.md`.
- After: `dotnet build Enigma.Launchpad.slnx --no-incremental`: 0 warnings, 0 errors. 1,218 tests: 1,211 passed, 7
  skipped (Windows only), 0 failed. Twenty-six tests added.
- The real application on a private off-screen X11 screen, with a `settings.json` written by hand: dark, the bar at the
  bottom with large icons, corners of 16 and no theme button, all applied at the start.
- Headless renders looked at: the bar at the top and at the right, and the three pages in the smallest window with the
  names beside the icons.
- Fix budget: 1 cycle used (a test named the wrong orientation type and did not compile).

## Documentation sweep

- Nothing became wrong. The README tells of these settings in PHASE05, with the page.
