# CODE-REVIEW-9A7C — [High] Scripts run as Linux documents

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-9a7c-linux-documents`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Hand the file to the system's opener: `xdg-open` on Linux, `open` on macOS, with the path as one argument. Windows is
unchanged.

## The finding

- **Severity:** High
- **Rule:** SEC — opening must not execute
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Core/Launching/ShortcutLauncher.cs:216-220`

**Why it matters.** A document is "opened with the application your system opens it with". On Linux and macOS, .NET's
shell execution first *runs* a file that has the executable bit. A script added as a document, or any file on a drive
mounted with every bit set, is executed instead of opened.

**Evidence.** Probe on Linux: a document shortcut to an executable `notes.sh` ran the script.

## Steps

1. `BuildLaunchStartInfo`: the document case per platform.
2. A missing `xdg-open` is reported like any program that cannot start.
3. Tests: the start information per platform, a path with spaces and quotes, and on Linux a real executable file that
   must not run.

## Acceptance criteria

- An executable file opened as a document is not executed on Linux or macOS.
- Windows still uses the shell's association.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Applications: running them is their purpose.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| macOS too | Yes | Same code path in .NET, same defect | Linux only |
