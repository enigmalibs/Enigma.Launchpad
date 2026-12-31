# CODE-REVIEW-E247 — [Medium] UI tests wait fixed delays

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-e247-test-delays`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Wait for the dispatcher to have no work left.

## The finding

- **Severity:** Medium
- **Rule:** TEST — timing-based tests (`reference/tests.md`)
- **Locations** (at `218cceb`):
  - `tests/Enigma.Launchpad.Desktop.UnitTests/Infrastructure/WindowHarness.cs:103`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/AboutDialogTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ProfilesPageViewTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/SettingsPageViewTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/ShortcutSelectionViewTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/UnhandledErrorReporterTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WorkspacePageViewColumnsTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WorkspacesPageViewTests.cs`

**Why it matters.** Fifteen places sleep 20 or 50 milliseconds and hope the window has caught up. On a loaded machine
that is too short and the tests fail for nothing; the three that check that nothing appears can also pass for nothing.

**Evidence.** By reading: `Task.Delay(20)` and `Task.Delay(50)` in seven test classes and the harness.

## Steps

1. `WindowHarness.SettleAsync()`: runs once every job already queued, layout and bindings included, has run.
2. Replace the fifteen delays; the polling wait of `WaitUntilAsync` stays.

## Acceptance criteria

- No test waits a fixed time for the window.
- The whole suite passes three times in a row.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- The polling step of `WaitUntilAsync`, which has a condition and a time limit.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| The signal | A job at the dispatcher's lowest priority | It runs only once the others have | A longer delay |
