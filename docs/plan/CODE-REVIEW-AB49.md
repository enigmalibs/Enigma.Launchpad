# CODE-REVIEW-AB49 — [Medium] Failed save is never retried

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-ab49-save-retry`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Remember that the latest document is not on disk, and try again when flushing.

## The finding

- **Severity:** Medium
- **Rule:** EXC — a transient failure becomes a loss
- **Locations** (at `218cceb`):
  - src/Enigma.Launchpad.Desktop/Services/LaunchpadSession.cs — `SaveLatestAsync`, `FlushAsync`
  - src/Enigma.Launchpad.Core/Settings/SettingsService.cs — `SaveLatestAsync`, `FlushAsync`

**Why it matters.** After a save fails (a full disk, a file held by a backup tool), the changes stay in memory until
something else changes. Closing the launchpad then loses them, although the disk may be fine again.

**Evidence.** Probe: after a failed save the store worked again; `FlushAsync` wrote nothing.

## Steps

1. Both services remember a failed save; the next save that works clears it.
2. `FlushAsync` waits for the pending save, then writes once more when the last one failed.
3. Tests: a failure then a flush, a failure twice, no extra write after a success, nothing written by a read-only
   session.

## Acceptance criteria

- Changes whose save failed are written at exit when the disk accepts them.
- A flush after a successful save writes nothing.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- A timer that keeps retrying: the next change and the exit both retry.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| When to retry | At the flush | The moment the changes would be lost; no timer to manage | A retry every 30 seconds |
