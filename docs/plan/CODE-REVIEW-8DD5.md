# CODE-REVIEW-8DD5 — [Medium] Alt+Left acts behind a dialog

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-8dd5-back-hotkey`
**Run:** feature/2026-12-31-packages-review-release

## Objective

The key does nothing while a dialog is open.

## The finding

- **Severity:** Medium
- **Rule:** XAML — input reaching a blocked page
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/Views/Pages/WorkspacePageView.axaml:158`

**Why it matters.** Alt+Left is a window-wide key. Pressed while a form is open, in a text box for instance, it closes
the workspace under the form. Saving the form then adds the shortcut to a page that is no longer there.

**Evidence.** Probe: with a question open, Alt+Left closed the workspace and the question stayed.

## Steps

1. Ignore the key while the window's dialog is open; it still works from anywhere else in the window.
2. Tests: with a dialog open, after it closes, and with the focus outside the page.

## Acceptance criteria

- Alt+Left never leaves the workspace while a dialog is open.
- It still goes back otherwise.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Other keys: this is the only window-wide one.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| How | Decided against the library's 1.4.0 dialog when built | The dialog's focus handling changes in that version | — |
