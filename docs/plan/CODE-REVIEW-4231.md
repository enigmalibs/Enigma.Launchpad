# CODE-REVIEW-4231 — [High] Save errors the user never sees

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-4231-save-errors`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Paths are computed, never created, by a getter; the write path creates the folder. Each step of the exit is guarded
and logged on its own.

## The finding

- **Severity:** High
- **Rule:** EXC — a handler that throws hides the failure
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Core/Persistence/AppPaths.cs:60-73`
  - `src/Enigma.Launchpad.Core/Settings/SettingsService.cs:171,238`
  - `src/Enigma.Launchpad.Desktop/Services/LaunchpadSession.cs:586,615`
  - `src/Enigma.Launchpad.Desktop/App.axaml.cs:182-185`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Pages/SettingsPageViewModel.cs:48`

**Why it matters.** `AppPaths.DataDirectory` creates the folder each time it is read. When that is what fails, the
`catch` blocks read the path again to log it, and throw instead of telling the user: changes are lost with no message.
At startup the settings read throws outside its `try` and the application does not start. At exit the first failed
flush skips the settings flush and the host's stop.

**Evidence.** Probe: with a file in the way of the data folder, `FlushAsync` threw `IOException`, no notification was
shown, and `SettingsService.LoadAsync` threw.

## Steps

1. `AppPaths`: `DataDirectory` and `GetDataFile` compute only.
2. `AtomicFile` creates the target's folder before writing.
3. The *Open folder* button creates the folder first, and reports a failure like any other.
4. `App.OnExit`: each flush, the stop and the dispose run whatever the one before did.
5. Tests: the probe's cases, a missing folder read as empty, a first save that creates it, the exit steps.

## Acceptance criteria

- With an unusable data folder the application starts, works, and says that changes could not be saved.
- A missing data folder is created by the first save.
- A failing flush at exit does not skip the rest.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Choosing another data folder.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| Who creates the folder | The writer | Reading a path must not fail or change the disk | Wrapping every getter call in a `try` |
