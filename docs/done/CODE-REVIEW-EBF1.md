# CODE-REVIEW-EBF1 — [Low] Error net grows without limit

**Item:** CODE-REVIEW-EBF1 — [Low] Error net grows without limit
**Branch:** `review/code-review-ebf1-error-limit`
**Run:** feature/2026-12-31-packages-review-release

## Summary

The net for unexpected errors keeps the details of the first 20 errors of a dialog and counts the others, so an error
repeating on a timer no longer fills the memory. The details end with how many are not shown. What it remembers of
closed dialogs is dropped after a minute, when it no longer matters.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Desktop/Services/UnhandledErrorPolicy.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/UnhandledErrorPolicyTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-EBF1.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| An error past the twentieth, back after the dialog is closed | Shown | It was only counted: nobody has read it |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,155 tests: 1,148 passed, 7 skipped (Windows only), 0 failed.
- Added: a dialog of 1,000 errors, one that is just full, and the clean-up over a fake clock.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
