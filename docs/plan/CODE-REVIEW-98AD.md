# CODE-REVIEW-98AD — [Low] First Enter after a drag ignored

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-98ad-enter-after-drag`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Clear the mark once the drag is over.

## The finding

- **Severity:** Low
- **Rule:** XAML — stale view state
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/Views/Pages/WorkspacePageView.axaml.cs:63,279,341,387-393`

**Why it matters.** After a tile is dragged, the click that ends the drag must not open it, so the next click is
ignored. When the drag ends without such a click, the mark stays, and the next Enter on a tile does nothing.

**Evidence.** By reading: the mark is cleared only by the next press or click.

## Steps

1. Clear it after the events of the drop have run.
2. Tests: Enter after a drag opens the tile; the click ending a drag still does not.

## Acceptance criteria

- Enter opens a tile right after a drag.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Other drag behaviour.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| When to clear | After the input already queued | The click ending the drag comes first | At once: the tile would open |
