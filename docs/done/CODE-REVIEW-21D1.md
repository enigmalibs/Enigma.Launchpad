# CODE-REVIEW-21D1 — [Medium] Import reads files of any size

**Item:** CODE-REVIEW-21D1 — [Medium] Import reads files of any size
**Branch:** `review/code-review-21d1-import-size`
**Run:** feature/2026-12-31-packages-review-release

## Summary

An import now refuses a file over 64 MB with the reason, before reading it. The limit is also kept while reading, for
a file that grows or a device that has no length.

## Files/modules touched

- Modified:
  - `README.md`
  - `src/Enigma.Launchpad.Core/Exchange/ShortcutExchange.cs`
  - `tests/Enigma.Launchpad.Core.UnitTests/Exchange/ShortcutExchangeTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-21D1.md`

## Decisions taken at build time

None beyond the plan.

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,121 tests: 1,114 passed, 7 skipped (Windows only), 0 failed.
- Five tests added: a file over the limit, the exact limit, a device that never ends (Linux and macOS), and files that
  start with a byte-order mark, still read as before.
- Fix budget: 0 cycles used.

## Documentation sweep

- `README.md`, *Export files*: the limit.
