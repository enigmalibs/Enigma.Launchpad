# FEATURE-2AAA-PHASE01 — Enigma.Avalonia.Desktop 1.4.0

**Item:** FEATURE-2AAA — Update NuGet packages
**Branch:** `feature/feature-2aaa-phase01-enigma-avalonia`
**Run:** feature/2026-12-31-packages-review-release

## Summary

Enigma.Avalonia.Desktop goes from 1.3.0 to 1.4.0. Each behaviour change its notes list was checked against the code
that uses it; none needed a code change:

- **Dialogs queue up.** `UnhandledErrorReporter` still waits on its own while a question is open, so errors arriving
  meanwhile join one dialog; its remarks now say so. The red of a delete question is taken off before the next dialog
  is set up, because the library opens that one in a later dispatcher job.
- **A dialog focuses its main button.** The forms take the focus into their first field and keep it. A delete question
  opens on *Cancel*.
- `Closed` once per closing, buttons following their command, refused `null` hosts, navigation: nothing here relied on
  the earlier behaviour.

## Files/modules touched

- Modified: `Directory.Packages.props`, `src/Enigma.Launchpad.Desktop/Services/UnhandledErrorReporter.cs` (remarks)
- Created: `tests/Enigma.Launchpad.Desktop.UnitTests/LaunchpadDialogsViewTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-2AAA.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Keep the reporter's own waiting, now that the library queues | Yes | Through the library's queue, each error would open its own dialog instead of joining one |

## Deviations & follow-ups

- None.

## Build/test evidence

- **Baseline of the run** (Debug, `218cceb` plus the planning commit's documents): 0 warnings, 0 errors; 1,028 tests:
  1,021 passed, 7 skipped (Windows only), 0 failed. Core 306, Desktop 722.
- After: `dotnet build Enigma.Launchpad.slnx --no-incremental`: 0 warnings, 0 errors. 1,035 tests: 1,028 passed, 7
  skipped, 0 failed. Seven tests added: the focus of the four forms and of a delete question, and two questions asked
  at once, in both orders.
- `dotnet list package --vulnerable --include-transitive`: none.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing names the library's version or relies on the changed behaviour. The release notes record it (FEATURE-7366).
