# CODE-REVIEW-AB49 — [Medium] Failed save is never retried

**Item:** CODE-REVIEW-AB49 — [Medium] Failed save is never retried
**Branch:** `review/code-review-ab49-save-retry`
**Run:** feature/2026-12-31-packages-review-release

## Summary

The launchpad and its settings now remember that their last save failed. Waiting for the pending saves, which the
application does when it closes, tries once more before the changes are lost.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Core/Settings/ISettingsService.cs`
  - `src/Enigma.Launchpad.Core/Settings/SettingsService.cs`
  - `src/Enigma.Launchpad.Desktop/Services/LaunchpadSession.cs`
  - `tests/Enigma.Launchpad.Core.UnitTests/Settings/SettingsServiceTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/LaunchpadSessionTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-AB49.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What the user is told when the retry fails | Nothing more; it is logged | The save being retried has already said so |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,065 tests: 1,058 passed, 7 skipped (Windows only), 0 failed.
- The defect was reproduced before the fix by a probe: nothing was written once the disk accepted writes again.
- Three tests added: a failure then a retry that fails and one that works (shortcuts, settings), and no write after a
  save that worked.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
