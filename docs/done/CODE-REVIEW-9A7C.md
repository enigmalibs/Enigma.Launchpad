# CODE-REVIEW-9A7C — [High] Scripts run as Linux documents

**Item:** CODE-REVIEW-9A7C — [High] Scripts run as Linux documents
**Branch:** `review/code-review-9a7c-linux-documents`
**Run:** feature/2026-12-31-packages-review-release

## Summary

A document is now handed to the system's opener by name — `xdg-open` on Linux, `open` on macOS — with its path as one
argument, so a file with the executable bit is opened and never run. Windows still uses the shell's association.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Core/Launching/ShortcutLauncher.cs`
  - `tests/Enigma.Launchpad.Core.UnitTests/Launching/ShortcutLauncherTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-9A7C.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How the test proves a script does not run | By the start information for a real executable file | Starting the real opener in a test would open an editor on the developer's desktop |
| `xdg-open` missing | Reported by the existing "could not be opened" message | It names the program that is missing; the other openers .NET tried are legacy |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,062 tests: 1,055 passed, 7 skipped (Windows only), 0 failed.
- The defect was reproduced before the fix by a probe: the script ran.
- Four tests added: the start information on each platform, with a path holding quotes, spaces and `$(…)`, and a real
  executable file (Linux and macOS).
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
