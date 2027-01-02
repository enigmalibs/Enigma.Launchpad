# FEATURE-0647-PHASE03 — Title bar buttons

**Item:** FEATURE-0647 — Enigma shell window
**Run:** feature/2027-01-02-enigma-shell-window

## Summary

Three buttons at the right of the title bar, before the window's own, each with a tooltip that is also its name for a
screen reader:

- **Theme.** Brings the theme that is not on screen and stores it, as *Light* or *Dark*. It shows a sun while the
  window is dark and a moon while it is light. The settings page shows the same choice, and a choice there changes the
  button.
- **About.** Opens the dialog of the settings page's *About* card.
- **Settings.** Opens the page the navigation bar opens.

They are disabled while a dialog is open, which the shell does by itself.

`ThemeApplier`, which already turned the preference into a theme, now says which one is on screen and when that changes
(`IThemeSwitcher`). So the button is right after a change of the system's theme too.

## Files/modules touched

- Created: `src/Enigma.Launchpad.Desktop/Services/IThemeSwitcher.cs`
- Modified: `src/Enigma.Launchpad.Desktop/Services/ThemeApplier.cs`, `ViewModels/MainWindowViewModel.cs`,
  `Views/MainWindow.axaml`, `DependencyInjection/ServiceCollectionExtensions.cs`
- Created: `tests/Enigma.Launchpad.Desktop.UnitTests/TitleBarButtonsTests.cs`
- Modified: `tests/Enigma.Launchpad.Desktop.UnitTests/CompositionRootTests.cs`
- Created: `docs/done/FEATURE-0647-PHASE03.md`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-0647.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Who knows the theme on screen | `ThemeApplier`, behind an interface | It resolves *Follow the system* already; a second place would have to do it again |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: the run's, in `docs/done/FEATURE-0647-PHASE01.md`.
- After: `dotnet build Enigma.Launchpad.slnx --no-incremental`: 0 warnings, 0 errors. 1,192 tests: 1,185 passed, 7
  skipped (Windows only), 0 failed. Eight tests added; the buttons are clicked in the real window.
- Both themes were looked at in headless renders: the title bar, and the About dialog over the window.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing became wrong. The README tells of the title bar in PHASE05, with the settings.
