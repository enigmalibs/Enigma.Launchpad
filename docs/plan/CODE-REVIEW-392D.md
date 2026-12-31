# CODE-REVIEW-392D — [Low] Iconless sites asked every start

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-392d-iconless-sites`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Remember for a week that a site answered and has no icon.

## The finding

- **Severity:** Low
- **Rule:** STYLE — behaviour that contradicts the README
- **Locations** (at `218cceb`):
  - src/Enigma.Launchpad.Desktop/Services/WebsiteIcons.cs — `LoadAsync`
  - `src/Enigma.Launchpad.Desktop/Services/WebsiteIconStore.cs`

**Why it matters.** The README says a site is asked at most once a week. That holds for a site whose icon was found.
One without an icon is asked again at every start.

**Evidence.** By reading: only a found icon is stored.

## Steps

1. The fetcher tells a site that has no icon from one that could not be reached.
2. The store keeps the first for the same seven days; the second is asked again next time.
3. *Try to get icon* still asks at once.
4. Tests: each case, and an older stored icon that is kept.

## Acceptance criteria

- A site that answered without an icon is not asked again for a week.
- Being offline never counts as having no icon.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Emptying the cache of icons no shortcut uses.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| How it is stored | An empty file in the `icons` folder | Same place, same age rule, safe to delete | A separate index file |
