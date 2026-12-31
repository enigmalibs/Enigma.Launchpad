# CODE-REVIEW-21D1 — [Medium] Import reads files of any size

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-21d1-import-size`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Refuse a file over a limit, with the reason, before reading it.

## The finding

- **Severity:** Medium
- **Rule:** SEC — unbounded input
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Core/Exchange/ShortcutExchange.cs:110`

**Why it matters.** An import reads the whole file into memory before looking at it. Picking a disk image or a log by
mistake uses up the memory instead of giving the reason the file is refused.

**Evidence.** By reading: `File.ReadAllTextAsync` with no check.

## Steps

1. Limit of 64 MB, checked on the opened file and enforced while reading.
2. The refusal uses the existing path for a file that is not an export.
3. README: the limit in *Export files*. Tests: over, at and under the limit.

## Acceptance criteria

- A file over 64 MB is refused with a message that says so, without being read whole.
- Every valid export so far is still read.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Limiting an export's size.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| The limit | 64 MB | Hundreds of shortcuts each with a full-size icon stay well under it | A setting; 10 MB |
