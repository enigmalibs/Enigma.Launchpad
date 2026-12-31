# CODE-REVIEW-5D22 — [Low] install.sh mangles special paths

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-5d22-install-exec`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Quote the replacement, and escape the path as the Desktop Entry specification asks.

## The finding

- **Severity:** Low
- **Rule:** EXC — unescaped values
- **Locations** (at `218cceb`):
  - `packaging/linux/install.sh:239`

**Why it matters.** The installer writes the program's path into the menu entry by a substitution where bash 5.2 and
later replace `&` by the matched text, and it does not escape the characters a desktop entry reserves. Installed under
a path holding one, the entry does not start.

**Evidence.** Probe on bash 5.3: `/home/a&b/x` became `/home/a@EXEC@b/x`.

## Steps

1. Quote the substitution's value.
2. Escape `\\`, `"`, `` ` ``, `$` and `%` in the `Exec` value.
3. Check with a script over a table of paths, and `desktop-file-validate` when present.

## Acceptance criteria

- The menu entry's `Exec` gives back the exact path for every character tried.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Paths with a line break.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| A test in the suite | No, a check recorded in the completion document | The suite has no shell tests | A new test framework |
