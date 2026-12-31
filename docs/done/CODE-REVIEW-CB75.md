# CODE-REVIEW-CB75 — [Medium] Busy clipboard shown as crash

**Item:** CODE-REVIEW-CB75 — [Medium] Busy clipboard shown as crash
**Branch:** `review/code-review-cb75-busy-clipboard`
**Run:** feature/2026-12-31-packages-review-release

## Summary

A clipboard that another program holds is now an answer, not an error: *Copy path* and *Copy URL* say that nothing was
copied and to try again, instead of opening the error report. The error report's own *Copy details* says it in the
dialog.

## Files/modules touched

- Created:
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ClipboardServiceTests.cs`
- Modified:
  - `src/Enigma.Launchpad.Desktop/Services/ClipboardService.cs`
  - `src/Enigma.Launchpad.Desktop/Services/ShortcutActions.cs`
  - `src/Enigma.Launchpad.Desktop/ViewModels/Dialogs/UnhandledErrorViewModel.cs`
  - `src/Enigma.Launchpad.Desktop/Views/Dialogs/UnhandledErrorView.axaml`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ShortcutActionsTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/UnhandledErrorReporterTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-CB75.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Where failures are caught | In the clipboard service, which answers yes or no | Both users of the clipboard had the same gap |
| Which failures | All but a cancellation | Each platform fails in its own way and none of them is documented |

## Deviations & follow-ups

- The plan said that Avalonia already retries on Windows; its notes only say so for reading. The line was corrected.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,133 tests: 1,126 passed, 7 skipped (Windows only), 0 failed.
- Four tests added, and the error dialog's copy test now covers a busy clipboard. No real clipboard was held by
  another program: the failure is the one Windows documents, thrown by the test.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
