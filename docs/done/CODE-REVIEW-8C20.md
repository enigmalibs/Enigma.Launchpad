# CODE-REVIEW-8C20 — [Low] Addresses holding another address

**Item:** CODE-REVIEW-8C20 — [Low] Addresses holding another address
**Branch:** `review/code-review-8c20-nested-address`
**Run:** feature/2026-12-31-packages-review-release

## Summary

An address typed without its scheme is accepted when it carries another address: `example.com/?next=https://other.org`
gets its `https://` like any other. Only `://` before the first `/`, `?` or `#` counts as a scheme.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Core/Validation/UrlNormalizer.cs`
  - `tests/Enigma.Launchpad.Core.UnitTests/Validation/UrlNormalizerTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-8C20.md`

## Decisions taken at build time

None beyond the plan.

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,141 tests: 1,134 passed, 7 skipped (Windows only), 0 failed.
- Added: five addresses carrying another one, and three with a foreign scheme that are still refused.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
