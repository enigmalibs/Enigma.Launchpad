# CODE-REVIEW-EE04 — [Medium] SIGTERM does not end the app

**Item:** CODE-REVIEW-EE04 — [Medium] SIGTERM does not end the app
**Branch:** `review/code-review-ee04-sigterm`
**Run:** feature/2026-12-31-packages-review-release

## Summary

SIGTERM and Ctrl+C close the application the way its window's close button does. The .NET host took over both and only
announced them, so the application went on until it was killed.

## Files/modules touched

- Created:
  - `tests/Enigma.Launchpad.Desktop.UnitTests/StopRequestTests.cs`
- Modified:
  - `src/Enigma.Launchpad.Desktop/App.axaml.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-EE04.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How the application closes | `Shutdown()` on the UI thread, once what runs there has finished | A question left open must not keep a stopping system waiting |
| Closing the window | The request is dropped once the close has begun | An ordinary close stops the host too, which would ask for a second one |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,179 tests: 1,172 passed, 7 skipped (Windows only), 0 failed.
- The real application, started on a data folder of its own: still running 4 s after SIGTERM before the change; ended
  with code 0 within 0.1 s after it, for SIGTERM and for Ctrl+C, with no error logged.
- Added: a request to stop, coming from another thread, closes the application on the UI thread.
- Not tried by hand: a change made just before the signal. The close runs the same last saves as the close button,
  which have tests of their own.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
