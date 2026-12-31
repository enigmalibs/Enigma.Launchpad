# CODE-REVIEW-4231 — [High] Save errors the user never sees

**Item:** CODE-REVIEW-4231 — [High] Save errors the user never sees
**Branch:** `review/code-review-4231-save-errors`
**Run:** feature/2026-12-31-packages-review-release

## Summary

Reading where the data lives no longer touches the disk, so the code that reports a failure cannot fail itself. The
stores that write the launchpad's own files create the folder. With an unusable data folder the launchpad now starts,
works, and says that changes could not be saved. At exit, saving the shortcuts, saving the settings and stopping the
host each run whatever became of the others.

## Files/modules touched

- Created:
  - `tests/Enigma.Launchpad.Desktop.UnitTests/UnusableDataFolderTests.cs`
- Modified:
  - `src/Enigma.Launchpad.Core/Persistence/AppPaths.cs`
  - `src/Enigma.Launchpad.Core/Persistence/JsonLaunchpadStore.cs`
  - `src/Enigma.Launchpad.Core/Settings/SettingsService.cs`
  - `src/Enigma.Launchpad.Desktop/App.axaml.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/SettingsPageViewModel.cs`
  - `tests/Enigma.Launchpad.Core.UnitTests/Persistence/JsonLaunchpadStoreTests.cs`
  - `tests/Enigma.Launchpad.Core.UnitTests/Settings/SettingsServiceTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/SettingsPageViewModelTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-4231.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Who creates the data folder | The launchpad's store, the settings and the icon cache, each before it writes | In the shared `AtomicFile`, as planned, an export to a folder that is gone would create it instead of saying so |
| Who creates it for *Open folder* | A method of the paths service that says whether it worked | The generic "open a folder" action must not create what it is given |
| How a first start is told from an unreadable folder | By opening the file and looking at the error | `File.Exists` says no to both, and an empty launchpad could then replace shortcuts that were only out of reach |

## Deviations & follow-ups

- One case beyond the plan: a data folder the user may not enter was read as an empty launchpad. It now counts as
  unreadable, so nothing is saved over it in that session.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,049 tests: 1,042 passed, 7 skipped (Windows only), 0 failed.
- The defect was reproduced before the fix by a probe: the flush threw and no message was shown.
- Seven tests added: a file in the way (session, settings), a missing folder read and written (store, settings), a
  folder out of reach (Linux and macOS), *Open folder* before the first save, and the exit steps after a failure.
- Fix budget: 1 cycle used. The first run failed `Export_ThatCannotBeWritten_SaysSo`: see the first decision.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
