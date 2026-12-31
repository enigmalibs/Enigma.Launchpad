# CODE-REVIEW-37E4 — [Low] Main window registered transient

**Item:** CODE-REVIEW-37E4 — [Low] Main window registered transient
**Branch:** `review/code-review-37e4-window-lifetime`
**Run:** feature/2026-12-31-packages-review-release

## Summary

The container gives the one main window to whoever asks. It was registered to create a new one each time.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Desktop/DependencyInjection/ServiceCollectionExtensions.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/MainWindowTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-37E4.md`

## Decisions taken at build time

None beyond the plan.

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,178 tests: 1,171 passed, 7 skipped (Windows only), 0 failed.
- Added: asking twice gives the same window.
- Fix budget: 1 cycle used, for two missing `using` lines in the new test.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
