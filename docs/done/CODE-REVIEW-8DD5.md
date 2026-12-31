# CODE-REVIEW-8DD5 — [Medium] Alt+Left acts behind a dialog

**Item:** CODE-REVIEW-8DD5 — [Medium] Alt+Left acts behind a dialog
**Branch:** `review/code-review-8dd5-back-hotkey`
**Run:** feature/2026-12-31-packages-review-release

## Summary

Alt+Left no longer leaves the workspace behind an open dialog: the form keeps the page it was opened for. Anywhere
else in the window it still goes back.

## Files/modules touched

- Created:
  - `tests/Enigma.Launchpad.Desktop.UnitTests/BackKeyTests.cs`
- Modified:
  - `src/Enigma.Launchpad.Desktop/Views/Pages/WorkspacePageView.axaml`
  - `src/Enigma.Launchpad.Desktop/Views/Pages/WorkspacePageView.axaml.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-8DD5.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How the key is handled | By the page's view, on the window, while the page is shown | A button's `HotKey` runs the command directly, whatever covers the button: a first try to stop it at the button's click had no effect |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,124 tests: 1,117 passed, 7 skipped (Windows only), 0 failed.
- The defect was reproduced before the fix by a probe, and by the new test with the check switched off.
- Two tests added: with a dialog open and once it is closed, and with the focus outside the page.
- Fix budget: 0 cycles used; the first approach was replaced before any full run.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
