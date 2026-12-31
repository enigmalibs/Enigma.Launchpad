# CODE-REVIEW-EBF1 — [Low] Error net grows without limit

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-ebf1-error-limit`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Keep the first errors, count the rest, and forget signatures once they no longer matter.

## The finding

- **Severity:** Low
- **Rule:** PERF — unbounded collection
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/Services/UnhandledErrorPolicy.cs:53,90-105,118,151,265`

**Why it matters.** The net for unexpected errors keeps every error while its dialog is open, and the signature of
each one it ever showed. An error repeating on a timer fills the memory and rebuilds an ever longer text each time.

**Evidence.** By reading: neither collection is ever trimmed.

## Steps

1. The dialog details the first 20 errors and says how many more there were.
2. Signatures older than the repeat window are dropped when one is added.
3. Tests: the limit, the count, the trimming with a fake clock.

## Acceptance criteria

- Neither collection grows with the number of errors.
- The dialog still says how many errors there were.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- The log: every error is still written to it.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| How many errors are detailed | 20 | More than anyone reads; the first is the useful one | All |
