# CODE-REVIEW-CB75 — [Medium] Busy clipboard shown as crash

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-cb75-busy-clipboard`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Tell the user in a notification, like a launch that fails.

## The finding

- **Severity:** Medium
- **Rule:** EXC — an expected failure treated as a bug
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/Services/ClipboardService.cs:28-38`
  - `src/Enigma.Launchpad.Desktop/Services/ShortcutActions.cs:104-107`

**Why it matters.** Another program can hold the clipboard for a moment, mostly on Windows. *Copy path* then fails,
and the failure reaches the net for unexpected errors: the user gets an error report for something that a second click
solves.

**Evidence.** By reading: nothing between the clipboard and the safety net.

## Steps

1. `ShortcutActions.CopyTargetAsync` catches the clipboard's failures, logs them and shows an error notification.
2. The error dialog's own *Copy* button is checked for the same case.
3. Tests: a failing clipboard, and a cancellation that is not swallowed.

## Acceptance criteria

- A clipboard that cannot be written shows a notification, not an error report.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Retrying on the user's behalf: Avalonia already does on Windows.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| Confirming a copy that worked | No | Unchanged behaviour | A notification on success |
