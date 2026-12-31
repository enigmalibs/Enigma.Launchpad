# CODE-REVIEW-653F — [Low] Hard-coded colours

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-653f-hard-coded-colours`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Use the library's brushes where it has one, and one named resource per remaining colour.

## The finding

- **Severity:** Low
- **Rule:** XAML — `reference/xaml.md`, resources
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/Services/UnhandledErrorReporter.cs:188`
  - `src/Enigma.Launchpad.Desktop/Themes/Styles.axaml:151,488,492,553,558,563`

**Why it matters.** Seven colours are written in the code or the styles instead of coming from the theme. They do not
follow the light and dark variants or a change of the library's palette.

**Evidence.** By search: one `Color.Parse`, four `White`, two shadows.

## Steps

1. The error dialog's icon takes `EnigmaWarningBrush`.
2. White text on an accent or danger background, and the shadow, become named resources defined once.
3. Tests: the resources resolve in both variants; the look is unchanged.

## Acceptance criteria

- No colour literal is left outside the resource definitions.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Changing how anything looks.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| A key of our own | Only where the library has none | One source per colour | Copying the library's values |
