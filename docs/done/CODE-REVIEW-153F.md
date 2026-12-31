# CODE-REVIEW-153F — [Low] Long names push card menus out

**Item:** CODE-REVIEW-153F — [Low] Long names push card menus out
**Branch:** `review/code-review-153f-long-names`
**Run:** feature/2026-12-31-packages-review-release

## Summary

A long profile name shortens with an ellipsis, with the whole name in its tooltip. The *Active* badge stays right
after it and the menu stays in the card. The badge was drawn under the menu button and past the window.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Desktop/Views/Pages/ProfilesPageView.axaml`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ProfilesPageViewTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WorkspacesPageViewTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-153F.md`

## Decisions taken at build time

None beyond the plan.

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,175 tests: 1,168 passed, 7 skipped (Windows only), 0 failed.
- The new test fails without the fix: "The badge is under the menu button."
- Added: a 100-character name in the narrowest window for the profile, workspace and group cards. The last two were
  right already.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
