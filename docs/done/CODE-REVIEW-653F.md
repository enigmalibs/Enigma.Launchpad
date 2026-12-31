# CODE-REVIEW-653F — [Low] Hard-coded colours

**Item:** CODE-REVIEW-653F — [Low] Hard-coded colours
**Branch:** `review/code-review-653f-hard-coded-colours`
**Run:** feature/2026-12-31-packages-review-release

## Summary

The unexpected-error dialog's icon takes the theme's warning colour. The white of a badge and of a red button, and the
shadow of a dragged item, are each defined once, by name, at the top of `Styles.axaml`.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Desktop/Services/UnhandledErrorReporter.cs`
  - `src/Enigma.Launchpad.Desktop/Themes/Styles.axaml`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ProfilesPageViewTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ThemeApplierTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/UnhandledErrorReporterTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WorkspacePageViewDragDropTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WorkspacePageViewTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-653F.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| One definition or one per variant | One | These two are the same in the dark and the light variant |

## Deviations & follow-ups

- The warning icon's shade follows the theme now; it was a fixed amber.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,177 tests: 1,170 passed, 7 skipped (Windows only), 0 failed.
- Added: the two resources in both variants, and the colours on the error dialog, the red button, the badge and the
  dragged tile. By search, no other colour is written in the application.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
