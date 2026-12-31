# CODE-REVIEW-F18D — [Medium] Saves not flushed to disk

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-f18d-flush-to-disk`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Write through a stream and flush it to the disk before the rename.

## The finding

- **Severity:** Medium
- **Rule:** EXC — durability of the user's file
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Core/Persistence/AtomicFile.cs:49,67,100`

**Why it matters.** The new content is written to a temporary file which then replaces the old one, but it is never
flushed to the disk first. After a power cut the rename can survive and the content not: the file is then empty and
the launchpad starts with no shortcuts.

**Evidence.** By reading: `File.WriteAllTextAsync` and `WriteAllBytesAsync` leave the data in the system's cache.

## Steps

1. One write path for text and bytes, ending with `FileStream.Flush(flushToDisk: true)`.
2. Tests: content, encoding without a byte-order mark, the temporary file removed after a failure.

## Acceptance criteria

- The temporary file is flushed to the disk before it replaces the old one.
- The files written are byte for byte what they were.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Flushing the folder's own entry: .NET offers no portable way.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| Website icons too | Yes | One write path; they are written rarely | A second, unflushed path |
