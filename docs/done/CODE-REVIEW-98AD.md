# CODE-REVIEW-98AD — [Low] First Enter after a drag ignored

**Item:** CODE-REVIEW-98AD — [Low] First Enter after a drag ignored
**Branch:** `review/code-review-98ad-enter-after-drag`
**Run:** feature/2026-12-31-packages-review-release

## Summary

Enter and Space open a tile right after a drag. The page ignores the click that may end a drag, so the tile does not
open; when no click came, it ignored the next key press on a tile instead.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Desktop/Views/Pages/WorkspacePageView.axaml.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WorkspacePageViewDragDropTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-98AD.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| When to forget the click to ignore | When Enter or Space is pressed | No timing is involved, and a key press is never that click |

## Deviations & follow-ups

- The plan was to forget it once the input already queued had run. Escape ends a drag with the button still down, so
  its click could come later than that and open the tile.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,152 tests: 1,145 passed, 7 skipped (Windows only), 0 failed.
- Added: Enter and Space after a drag, and the click that ends a drag. Each fails without the code it covers.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
