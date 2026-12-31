# CODE-REVIEW-9C04 — [Low] NUL in a typed path throws

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-9c04-nul-path`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Refuse a path with a character no path can hold.

## The finding

- **Severity:** Low
- **Rule:** EXC — invalid input that throws
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Core/Validation/ShortcutValidator.cs:243-260`

**Why it matters.** A path holding a NUL character, which a paste from a binary file can bring, makes the validator
throw instead of refusing it: an error report instead of a message under the field.

**Evidence.** Probe: `ValidateTarget` threw `ArgumentException`.

## Steps

1. `TryReadPath` refuses it with a message; the application's path goes through the same check.
2. Tests for the three kinds that take a path, and for a command.

## Acceptance criteria

- No text typed in the form makes the validator throw.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Characters only Windows refuses: the file is then simply not found.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| The message | "This path has a character that no path can hold." | Says what to fix | A generic message |
