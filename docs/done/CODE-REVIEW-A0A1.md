# CODE-REVIEW-A0A1 — [Medium] Saves replace a symlinked file

**Item:** CODE-REVIEW-A0A1 — [Medium] Saves replace a symlinked file
**Branch:** `review/code-review-a0a1-symlinked-file`
**Run:** feature/2026-12-31-packages-review-release

## Summary

A save now follows symbolic links and replaces the file they lead to, so a launchpad kept in a synchronised or
versioned folder stays linked and up to date. On Linux and macOS the new file keeps the permissions of the one it
replaces.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Core/Persistence/AtomicFile.cs`
  - `tests/Enigma.Launchpad.Core.UnitTests/Persistence/AtomicFileTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-A0A1.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| A drive that keeps no permissions | The change is only asked for when the two files differ | Such a drive refuses it, and shows the same permissions for every file |

## Deviations & follow-ups

- A linked file that cannot be read as a launchpad is still moved aside as the link itself: the file it leads to is
  left untouched, which is the safer of the two.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,070 tests: 1,063 passed, 7 skipped (Windows only), 0 failed.
- The defect was reproduced before the fix by a probe: the link was replaced and the real file kept its old content.
- Three tests added (Linux and macOS): a chain of two links, a link to a missing file, and a file private to its
  owner.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
