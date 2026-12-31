# CODE-REVIEW-7DF3 — [Critical] Late icon undoes changes

**Item:** CODE-REVIEW-7DF3 — [Critical] Late icon undoes changes
**Branch:** `review/code-review-7df3-late-icon`
**Run:** feature/2026-12-31-packages-review-release

## Summary

An icon found in the background is now saved as a change to its one shortcut, applied to the latest document, instead of
through its page's copy of every group. An answer that comes after the workspace was closed, edited or left for another
profile is kept and undoes nothing. A page that was closed no longer saves its groups at all.

## Files/modules touched

- Modified: `src/Enigma.Launchpad.Core/Shortcuts/LaunchpadData.cs` (`WithFoundIcon`)
- Modified: `src/Enigma.Launchpad.Desktop/Services/LaunchpadSession.cs` (`KeepFoundIcon`),
  `src/Enigma.Launchpad.Desktop/ViewModels/Pages/WorkspacePageViewModel.cs`, `WorkspacesPageViewModel.cs`,
  `ShortcutViewModel.cs`
- Tests: created `tests/Enigma.Launchpad.Desktop.UnitTests/LateIconTests.cs`; modified
  `tests/Enigma.Launchpad.Core.UnitTests/Shortcuts/LaunchpadDataTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-7DF3.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How the shortcut is found | By identity in the whole document, if its target and icon are still those looked up | Also right when its group moved to another workspace; covers an image chosen meanwhile |
| Where a page is marked closed | In the setter of the open workspace | Every way of closing goes through it |

## Deviations & follow-ups

- The session's method takes the shortcut as it was, not a workspace identity and a target as planned.
- The save deferred while groups are read is gone: an icon no longer saves the groups.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- The defect was reproduced before the fix by a probe: the deleted shortcut came back and the new one was lost.
- Full Debug build: 0 warnings, 0 errors. 1,042 tests: 1,035 passed, 7 skipped (Windows only), 0 failed.
- Seven tests added: the probe's two cases, an image chosen meanwhile, a closed page, icons answered while the groups
  are read, and the document's own change.
- Fix budget: 0 cycles used.

## Documentation sweep

- None needed: the README describes the behaviour as it now is.
