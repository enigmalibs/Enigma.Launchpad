# CODE-REVIEW-A4B8 — [Medium] Oversized page ViewModels

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-a4b8-page-viewmodels`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Give each separate job its own class, with no change of behaviour.

## The finding

- **Severity:** Medium
- **Rule:** SOLID — single responsibility, over-injection
- **Locations** (at `218cceb`):
  - src/Enigma.Launchpad.Desktop/ViewModels/Pages/WorkspacePageViewModel.cs — 8 constructor parameters, 838 lines
  - src/Enigma.Launchpad.Desktop/ViewModels/Pages/WorkspacesPageViewModel.cs — 6 parameters, 4 only passed on
  - src/Enigma.Launchpad.Desktop/ViewModels/Pages/ProfilesPageViewModel.cs — 6 parameters

**Why it matters.** The open workspace's ViewModel edits groups and shortcuts, launches, finds icons and holds the
rules of drag and drop. The Workspaces page asks for services only to pass them on. Each change touches a large class,
and each test builds all of it.

**Evidence.** By reading: `review-standards` puts the limits at 5 parameters and about 400 lines.

## Steps

1. The drag-and-drop rules move to their own class.
2. A factory creates the open workspace's ViewModel, so the Workspaces page stops carrying its services.
3. Exporting and importing move out of the Profiles page into a service.
4. `GroupKindOption` gets its own file.
5. The existing tests keep passing; they change only where they build these classes.

## Acceptance criteria

- No page ViewModel's constructor takes 5 or more services.
- No behaviour changes.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Splitting `ILaunchpadSession`: it has one implementation, and tests use the real one over a fake store.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| When | After the fixes that touch these classes | The fixes stay small to review | First |
