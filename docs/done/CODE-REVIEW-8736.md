# CODE-REVIEW-8736 — [Medium] Import hides program arguments

**Item:** CODE-REVIEW-8736 — [Medium] Import hides program arguments
**Branch:** `review/code-review-8736-import-arguments`
**Run:** feature/2026-12-31-packages-review-release

## Summary

The import and export dialogs now show a program's arguments after its path. A tooltip gives the whole text and the
description, none of it cut short, and screen readers get it as the line's help text.

## Files/modules touched

- Created:
  - `src/Enigma.Launchpad.Desktop/ViewModels/ShortcutTexts.cs`
- Modified:
  - `src/Enigma.Launchpad.Desktop/ViewModels/Dialogs/SelectionNodeViewModel.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/ShortcutViewModel.cs`
  - `src/Enigma.Launchpad.Desktop/Views/Dialogs/ShortcutSelectionView.axaml`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ShortcutSelectionViewModelTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ShortcutSelectionViewTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-8736.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Where the text is made | In one place, `ShortcutTexts`, which the tiles use too | A tile and the import dialog must not say two different things of the same shortcut |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,122 tests: 1,115 passed, 7 skipped (Windows only), 0 failed.
- One test added, and the rendered dialog's test now checks the tooltips.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
