# CODE-REVIEW-8736 — [Medium] Import hides program arguments

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-8736-import-arguments`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Show the arguments after the target, and the whole text in a tooltip.

## The finding

- **Severity:** Medium
- **Rule:** SEC — consent without the facts
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/ViewModels/Dialogs/SelectionNodeViewModel.cs:138`
  - `src/Enigma.Launchpad.Desktop/Views/Dialogs/ShortcutSelectionView.axaml:30`

**Why it matters.** The import dialog is where the user decides to accept someone else's shortcuts. It shows a
program's path, cut short, and never its arguments. A shortcut that runs a shell with a command looks like one that
opens a shell.

**Evidence.** By reading: the detail is `shortcut.Target` alone, with no tooltip.

## Steps

1. The detail of an application is its target and its arguments, as in the tile's tooltip.
2. The row gets a tooltip with the full text and the description.
3. Tests: with and without arguments, and the rendered dialog.

## Acceptance criteria

- Every argument an imported shortcut would run with can be read before importing.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Judging which commands are dangerous.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| The export dialog too | Yes | Same view, same need | Import only |
