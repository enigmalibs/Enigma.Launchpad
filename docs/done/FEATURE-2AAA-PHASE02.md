# FEATURE-2AAA-PHASE02 — All other packages

**Item:** FEATURE-2AAA — Update NuGet packages
**Branch:** `feature/feature-2aaa-phase02-other-packages`
**Run:** feature/2026-12-31-packages-review-release

## Summary

Every other package is at its latest stable version. No code changed.

| Package | From | To |
|---|---|---|
| Avalonia, .Desktop, .Themes.Fluent, .Fonts.Inter, .Headless, .Skia | 12.1.4 | 12.2.2 |
| Enigma.Icons.Avalonia | 1.0.0 | 1.1.1 |
| Microsoft.Extensions.DependencyInjection, its Abstractions, Logging.Abstractions, Hosting | 10.0.14 | 11.0.1 |
| xunit.v3 | 4.0.2 | 4.0.4 |

## Files/modules touched

- Modified: `Directory.Packages.props` (versions, and the comments on the two groups)
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-2AAA.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Microsoft.Extensions 11 on .NET 10 | Yes | Its packages carry a `net10.0` build, and the suite passes on it |

## Deviations & follow-ups

- Starting the real application showed that it does not end on SIGTERM. The review had missed it; the code predates this
  run. It becomes an item of its own in this run.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Debug and Release builds: 0 warnings, 0 errors. In both, 1,035 tests: 1,028 passed, 7 skipped (Windows only), 0
  failed.
- `dotnet list package --outdated`: nothing. `--vulnerable --include-transitive`: none in the four projects.
- The application, started with an empty temporary data folder, was still running after 7 seconds, with no error logged.
- The release notes of Avalonia 12.2.0, 12.2.1 and 12.2.2 and of Enigma.Icons 1.1.x name no breaking change that applies
  here.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing outside `Directory.Packages.props` names these versions. The release notes record them (FEATURE-7366).
