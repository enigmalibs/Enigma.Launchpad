# FEATURE-0647-PHASE05 — Shell section on the settings page

**Item:** FEATURE-0647 — Enigma shell window
**Run:** feature/2027-01-02-enigma-shell-window

## Summary

The settings page has a *Shell* section, between *Appearance* and *Launching*, with a card for each setting of PHASE04:

- the side of the navigation bar, and how it shows its entries;
- the icon, the title, and the theme, About and settings buttons of the title bar;
- the window's corners, on Linux only.

A change shows at once, around the page that is open, and is saved.

Hiding the settings button cannot lock anyone out: the navigation bar always has the page.

## Files/modules touched

- Modified: `src/Enigma.Launchpad.Desktop/ViewModels/ShellSettingsViewModel.cs`,
  `ViewModels/Pages/SettingsPageViewModel.cs`, `Views/Pages/SettingsPageView.axaml` and `.axaml.cs`
- Modified: `tests/Enigma.Launchpad.Desktop.UnitTests/SettingsPageViewTests.cs`, `SettingsPageViewModelTests.cs`,
  `ShellSettingsTests.cs`, `AboutDialogTests.cs`
- Modified: `README.md`
- Created: `docs/done/FEATURE-0647-PHASE05.md`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-0647.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The field of the corners left empty | Shows the radius in use again once it is left | Empty, it would say nothing about a setting that still has its value |

## Deviations & follow-ups

- The page is longer than the window now, and its *About* card is below the fold. The test that clicks the card's
  button scrolls to it first. The title bar's *About* button opens the same dialog.

## Build/test evidence

- Baseline: the run's, in `docs/done/FEATURE-0647-PHASE01.md`.
- After: `dotnet build Enigma.Launchpad.slnx --no-incremental`: 0 warnings, 0 errors. 1,225 tests: 1,218 passed, 7
  skipped (Windows only), 0 failed. Seven tests added; one of them changes every setting on the page of the real
  window, then starts a second window from the file the first one saved.
- Both themes were looked at in headless renders: the top and the end of the page, and the smallest window with the
  names beside the icons.
- Fix budget: 2 cycles used (a second constructor call in a test did not compile; the *About* test clicked below the
  fold).

## Documentation sweep

- `README.md`: the title bar, the navigation bar and the *Shell* section; the *navigation rail* is the navigation bar
  everywhere, and the profile list is above the pages, no longer at the top of the window.
