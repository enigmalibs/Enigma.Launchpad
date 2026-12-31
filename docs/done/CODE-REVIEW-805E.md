# CODE-REVIEW-805E — [Medium] Form checks disk on every key

**Item:** CODE-REVIEW-805E — [Medium] Form checks disk on every key
**Branch:** `review/code-review-805e-form-validation`
**Run:** feature/2026-12-31-packages-review-release

## Summary

The shortcut form checks its target only when the target changes, away from the UI thread, so typing never waits for a
slow drive. The last target typed is the one that counts. Saving uses the target that was checked, even when it has
vanished since.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Desktop/ViewModels/Dialogs/ShortcutEditorViewModel.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ShortcutEditorViewModelTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-805E.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Where the checks run | Each on a thread of its own | On a drive that does not answer, a check per key would block the pool threads the saves need |
| Links | Checked at once | An address is only read, never looked for |
| While a check runs | *Save* is off and the last answer stays under the field | Clearing it would make the message blink at every key |

## Deviations & follow-ups

- With a drive that is slow to answer, *Save* stays off without saying why. A "Checking…" line would be a new text in
  the form; left for a later change.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,129 tests: 1,122 passed, 7 skipped (Windows only), 0 failed.
- Five tests added: no check when the name or the description changes, not valid before the answer, a late answer to a
  target typed over, a target that vanishes, and the thread the disk is asked from.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
