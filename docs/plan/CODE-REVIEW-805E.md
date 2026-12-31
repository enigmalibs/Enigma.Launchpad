# CODE-REVIEW-805E — [Medium] Form checks disk on every key

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-805e-form-validation`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Check the target only when it changes, away from the UI thread, and save what was validated.

## The finding

- **Severity:** Medium
- **Rule:** PERF — I/O on the UI thread
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/ViewModels/Dialogs/ShortcutEditorViewModel.cs:140,156,177,376,391`

**Why it matters.** Each key typed in the name, the target or the description checks the target on the disk, on the UI
thread. With a target on a network drive that does not answer, the form freezes at every letter. Saving checks again
and throws if the target vanished meanwhile.

**Evidence.** By reading: all three setters call `Revalidate`, which calls `ValidateTarget`; `ToShortcut` calls it
once more.

## Steps

1. The target's check runs in the background; the latest one wins, and *Save* waits for it.
2. The name and the description are checked at once, without the disk.
3. `ToShortcut` uses the validated target.
4. Tests: no check when the name changes, a slow check that a newer one replaces, a target that vanishes before
   saving.

## Acceptance criteria

- Typing in the form never waits for the disk.
- *Save* is offered only for a target that was checked.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- The check made when a shortcut is opened: it happens once, on a click.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| A delay before checking | None | The latest check wins, so a late one is harmless | A 300 ms delay on every message |
