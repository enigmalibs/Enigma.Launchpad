# CODE-REVIEW-96ED — [Medium] Icon downloads never time out

**Item:** CODE-REVIEW-96ED — [Medium] Icon downloads never time out
**Branch:** `review/code-review-96ed-download-time-limit`
**Run:** feature/2026-12-31-packages-review-release

## Summary

One limit of 10 seconds now covers a whole request for an icon, from asking to the last byte read. A page or an icon
that never ends is given up at the limit; the next candidate is then tried.

## Files/modules touched

- Modified:
  - `src/Enigma.Launchpad.Desktop/Services/WebsiteIconFetcher.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/Infrastructure/ManualTimeProvider.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/Infrastructure/StubHttpHandler.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WebsiteIconFetcherTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-96ED.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Where the limit lives | In the one method the page, the manifest and the icons are all fetched with | The three places had the same code, and the same gap |
| The clock | The application's own time provider | The tests move it by hand instead of waiting 10 seconds |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,073 tests: 1,066 passed, 7 skipped (Windows only), 0 failed.
- The defect was reproduced before the fix by a probe: the fetch was still pending past the timeout.
- Three tests added: an endless page, an endless icon followed by the next one, and the caller's cancellation while a
  body is read. The tests' clock gained one-shot timers.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
