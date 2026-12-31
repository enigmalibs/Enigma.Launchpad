# CODE-REVIEW-153F — [Low] Long names push card menus out

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-153f-long-names`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Let the name take the room left and shorten, with the full name in a tooltip.

## The finding

- **Severity:** Low
- **Rule:** XAML — layout
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/Views/Pages/ProfilesPageView.axaml:47-55`

**Why it matters.** A long profile name does not shorten: the badge saying the profile is in use is drawn past the
card, under the menu button and outside the window.

**Evidence.** Probe: with a 99-character name in a 670-pixel page, the badge ended at 977.

## Steps

1. The name and its badge go in a panel that gives the badge its room first.
2. The other cards with a name and a badge or a button are checked the same way.
3. Test: the probe's window.

## Acceptance criteria

- The badge and the menu stay inside the card whatever the name.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Shorter names: 100 characters stay allowed.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| Wrapping instead | No | Cards keep one height | A second line |
