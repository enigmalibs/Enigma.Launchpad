# CODE-REVIEW-A4B8 — [Medium] Oversized page ViewModels

**Item:** CODE-REVIEW-A4B8 — [Medium] Oversized page ViewModels
**Branch:** `review/code-review-a4b8-page-viewmodels`
**Run:** feature/2026-12-31-packages-review-release

## Summary

The two largest page ViewModels gave away the jobs that were not theirs. Nothing changes for the user.

- `WorkspaceDragDrop`: where a dragged group or shortcut may be dropped, and the move.
- `TileIcons`: showing, finding and keeping the icons of the tiles.
- `WorkspacePrompts`: what an open workspace asks and tells the user.
- `WorkspacePageFactory`: creates an open workspace, so the Workspaces page no longer carries its services.
- `ProfileTransfer`: exporting to a file, and reading what to import.
- `GroupKindOption` has its own file.

The open workspace asks for 4 services instead of 6, the Workspaces page for 4 instead of 6, the Profiles page for 4
instead of 6.

## Files/modules touched

- Created:
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/GroupKindOption.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/ProfileTransfer.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/TileIcons.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/WorkspaceDragDrop.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/WorkspacePageFactory.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/WorkspacePrompts.cs`
- Modified:
  - `src/Enigma.Launchpad.Desktop/DependencyInjection/ServiceCollectionExtensions.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/ProfilesPageViewModel.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/ShortcutViewModel.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/WorkspacePageViewModel.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/WorkspacesPageViewModel.cs`
  - `src/Enigma.Launchpad.Desktop/Views/Pages/WorkspacePageView.axaml.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ApplicationTileIconTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/Infrastructure/Pages.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/LateIconTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ProfileExportImportTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ProfileSwitchingTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ProfilesPageViewModelTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WorkspacePageDragDropTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WorkspacesPageViewModelTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-A4B8.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Interfaces for the new classes | None | One implementation each, tested through the existing doubles below them |
| Icons and questions, not in the plan's steps | Moved as well | Without them the open workspace still asked for 6 services |

## Deviations & follow-ups

- The drag-and-drop tests call `page.DragDrop.…`: a pass-through for each rule would have kept the page as large.
- `WorkspacePageViewModel.cs` went from 824 to 500 lines, more than the 400 of the house rule; about half are
  comments.
- `IconsFoundWhileThePageIsBuilt_AreSavedOnce_WithEveryGroup` failed once here. Since CODE-REVIEW-7DF3 each icon found
  is handed to the session by itself, so two icons take one write or two, depending on timing. The test, now
  `…_AreSaved_WithEveryGroup`, checks that every write holds every group and that the last one holds both icons.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,133 tests: 1,126 passed, 7 skipped (Windows only), 0 failed.
- The save and icon tests passed 40 times in a row, six at a time.
- Fix budget: 1 cycle used, for the test above.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
