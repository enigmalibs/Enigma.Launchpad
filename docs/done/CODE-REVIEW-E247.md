# CODE-REVIEW-E247 — [Medium] UI tests wait fixed delays

**Item:** CODE-REVIEW-E247 — [Medium] UI tests wait fixed delays
**Branch:** `review/code-review-e247-test-delays`
**Run:** feature/2026-12-31-packages-review-release

## Summary

The UI tests no longer sleep 20 or 50 milliseconds and hope. They wait until the window's own queue is empty, bindings
and layout included.

## Files/modules touched

- Modified:
  - `tests/Enigma.Launchpad.Desktop.UnitTests/AboutDialogTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/Infrastructure/WindowHarness.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ProfilesPageViewTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/SettingsPageViewTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ShortcutEditorViewModelTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ShortcutSelectionViewTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/UnhandledErrorReporterTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WorkspacePageViewColumnsTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WorkspacesPageViewTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-E247.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The delay added by the previous review item | Replaced as well | The late answer is dealt with before the test goes on, without waiting |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,133 tests: 1,126 passed, 7 skipped (Windows only), 0 failed.
- Sixteen delays replaced: the fifteen of the finding and one added since.
- The UI suite passed three times side by side, loading the machine more than a single run does, and once more in the
  full check.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
