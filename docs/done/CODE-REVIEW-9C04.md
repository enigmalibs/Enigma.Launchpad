# CODE-REVIEW-9C04 — [Low] NUL in a typed path throws

**Item:** CODE-REVIEW-9C04 — [Low] NUL in a typed path throws
**Branch:** `review/code-review-9c04-nul-path`
**Run:** feature/2026-12-31-packages-review-release

## Summary

A path holding a NUL character is refused with a message under the field. It made the check throw before, and the user
got an error report instead.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Core/Validation/ShortcutValidator.cs`
  - `tests/Enigma.Launchpad.Core.UnitTests/Validation/ShortcutValidatorTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-9C04.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Import | Unchanged | It already left such entries out |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,149 tests: 1,142 passed, 7 skipped (Windows only), 0 failed.
- Added: the message for each kind that takes a path, and that no kind throws whatever holds the character.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
