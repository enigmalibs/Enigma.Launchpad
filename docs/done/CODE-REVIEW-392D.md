# CODE-REVIEW-392D — [Low] Iconless sites asked every start

**Item:** CODE-REVIEW-392D — [Low] Iconless sites asked every start
**Branch:** `review/code-review-392d-iconless-sites`
**Run:** feature/2026-12-31-packages-review-release

## Summary

A site that answered and has no icon is remembered for a week, like one whose icon was found, instead of being asked
at every start. *Try to get icon* still asks at once.

## Files/modules touched

- Modified:
  - `README.md`
  - `src/Enigma.Launchpad.Desktop/Services/WebsiteIconFetcher.cs`
  - `src/Enigma.Launchpad.Desktop/Services/WebsiteIconStore.cs`
  - `src/Enigma.Launchpad.Desktop/Services/WebsiteIcons.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/Infrastructure/FakeWebsiteIconFetcher.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/SiteConnectionsTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WebsiteIconFetcherTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WebsiteIconsTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-392D.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What counts as an answer | Every request answered, none with a server error, a time-out or a request to slow down | Anything else may bring an icon later |
| An old icon of a site that dropped it | Kept, and good for another week | The site would be asked at every start otherwise |
| An image that cannot be decoded | Remembered as none | Up to 1 MB was downloaded at every start |

## Deviations & follow-ups

- None.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,172 tests: 1,165 passed, 7 skipped (Windows only), 0 failed.
- Added: each step of a lookup failing, each kind of answer, three starts within a week and one after it.
- Fix budget: 0 cycles used.

## Documentation sweep

- `README.md`: the *Your data* sentence on how often a site is asked.
