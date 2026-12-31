# CODE-REVIEW-F18D — [Medium] Saves not flushed to disk

**Item:** CODE-REVIEW-F18D — [Medium] Saves not flushed to disk
**Branch:** `review/code-review-f18d-flush-to-disk`
**Run:** feature/2026-12-31-packages-review-release

## Summary

Every file the launchpad saves is now flushed to the disk before it replaces the old one, so a power cut leaves the
old file or the new one, never an empty one. Text and bytes share one write path.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Core/Persistence/AtomicFile.cs`
  - `tests/Enigma.Launchpad.Core.UnitTests/Persistence/AtomicFileTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-F18D.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How the flush is verified | By reading: one call, on the only write path | No portable test can cut the power, and no system-call tracer is installed here |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,067 tests: 1,060 passed, 7 skipped (Windows only), 0 failed.
- Two tests added: a write that cannot replace its target, and a cancelled one; both leave the target as it was and no
  temporary file. The existing tests cover the contents and the missing byte-order mark.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
