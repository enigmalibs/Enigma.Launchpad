# CODE-REVIEW-A0A1 — [Medium] Saves replace a symlinked file

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-a0a1-symlinked-file`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Write to the link's final target, and give the new file the permissions of the one it replaces.

## The finding

- **Severity:** Medium
- **Rule:** EXC — silent divergence of the user's file
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Core/Persistence/AtomicFile.cs:100`

**Why it matters.** The rename puts a new file where a symbolic link was. Someone who keeps `launchpad.json` in a
synchronised or versioned folder loses the link at the first change, and the real file silently stops being updated.
The new file also gets default permissions, so one made private becomes readable by others.

**Evidence.** Probe: after a write through a link, the link was gone and the real file kept the old content.

## Steps

1. Resolve the final target; the temporary file goes beside it.
2. On Linux and macOS copy the file's mode before the rename.
3. Tests: a link, a chain of links, a link to a missing file, mode 600 kept.

## Acceptance criteria

- A linked file stays linked, and its target is updated.
- The file's permissions survive a save.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Windows access control lists.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| A link whose target is missing | The target is created | It is where the user wants the file | Replacing the link |
