# FEATURE-0647-PHASE01 — Enigma.Avalonia.Desktop 1.6.0

**Item:** FEATURE-0647 — Enigma shell window
**Run:** feature/2027-01-02-enigma-shell-window

## Summary

Enigma.Avalonia.Desktop goes from 1.4.0 to 1.6.0. What 1.5.0 and 1.6.0 changed was checked against the code that uses
it, and no code had to change:

- **Navigation rail.** The selected entry has an accent bar and a tint, and the line beside the rail is 2 px. No style
  here restyles the rail or its entries.
- **Editors.** A new look, but no view uses them yet (FEATURE-FE39).
- **Shell window.** New, and used from PHASE02 on.

## Files/modules touched

- Modified: `Directory.Packages.props`
- Created: `docs/done/FEATURE-0647-PHASE01.md`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-0647.md`

## Decisions taken at build time

- None.

## Deviations & follow-ups

- The rail keeps its large icons with titles in this dev: its display changes with the shell, in PHASE02.

## Build/test evidence

- **Baseline of the run** (Debug, `80e081b` plus the planning commit's documents): 0 warnings, 0 errors; 1,179 tests:
  1,172 passed, 7 skipped (Windows only), 0 failed.
- After: `dotnet build Enigma.Launchpad.slnx --no-incremental`: 0 warnings, 0 errors. 1,179 tests: 1,172 passed, 7
  skipped, 0 failed.
- `dotnet list package --vulnerable --include-transitive`: none. `--outdated`: nothing.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing names the library's version but the release notes of 1.7.0, which stay true.
