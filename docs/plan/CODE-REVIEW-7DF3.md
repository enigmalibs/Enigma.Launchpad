# CODE-REVIEW-7DF3 — [Critical] Late icon undoes changes

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-7df3-late-icon`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Save a found icon as what it is, a change to one shortcut: the session takes the icon of one shortcut, by identity,
into the *latest* document. A closed page never writes its groups.

## The finding

- **Severity:** Critical
- **Rule:** EXC/MVVM — data loss in normal use
- **Locations** (at `218cceb`):
  - src/Enigma.Launchpad.Desktop/ViewModels/Pages/WorkspacePageViewModel.cs — `KeepFoundIcon`, `FindShortcutIconAsync`, `Persist`
  - src/Enigma.Launchpad.Desktop/ViewModels/Pages/WorkspacesPageViewModel.cs — `Close`, `OnWorkspacesChanged`
  - src/Enigma.Launchpad.Desktop/Services/LaunchpadSession.cs:299 — `UpdateGroups`

**Why it matters.** A tile looks its icon up in the background and, once it is found, its page saves *all* its groups.
Closing a workspace only drops the page: a lookup still running keeps it alive, and its answer then writes the groups
as they were when the page was closed. Shortcuts added or deleted since come undone in `launchpad.json`. When another
profile was put in use meanwhile, the same save throws and the user gets an error report.

**Evidence.** Probe: a page with a lookup under way was closed, the workspace opened again, one shortcut added and one
deleted. After the late answer the session held the deleted shortcut and not the added one. With another profile in
use: `ArgumentException`.

## Steps

1. `ILaunchpadSession.KeepIcon(workspaceId, shortcutId, target, icon)`: finds the workspace in any profile, sets the
   icon on that shortcut only, and saves; does nothing when the workspace or the shortcut is gone, its target changed,
   or the user chose its icon meanwhile.
2. `KeepFoundIcon` and `FindShortcutIconAsync` call it instead of `Persist`; the deferral while groups are being read
   is no longer needed and goes.
3. The Workspaces page tells the page it closes; `Persist` on a closed page does nothing.
4. Tests: the probe's two cases, the target changed meanwhile, a custom icon chosen meanwhile, an icon found while the
   groups are read.

## Acceptance criteria

- A late icon changes only its own shortcut, whatever happened to the workspace since.
- A late icon after a profile switch throws nothing and is kept.
- Icons found while the page is open are still saved.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Cancelling lookups when a page closes: the icon is still worth keeping.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| Where the fix lives | A targeted change in the session | It closes the cause: a stale snapshot is never written | Cancelling the lookup on close (the answer is lost, and a race remains) |

## The review this item comes from

The whole solution at `218cceb` was read on 2026-12-31 against the house `review-standards`: sources, views, styles,
packaging scripts, and the shape of the tests. It gave 26 findings, each its own `CODE-REVIEW` item of this run: 1
Critical, 3 High, 12 Medium, 10 Low. 12 were confirmed by a throwaway probe, the others by reading.

Looked at and not a finding:

- Two launchpads writing the same file: a recorded decision (`docs/plan/FEATURE-5B69.md`).
- An interface and its default implementation in one file: the codebase's own convention, applied throughout.
- `ILaunchpadSession`'s 20 members: one implementation, and tests use it over a fake store.
- Glyph names stored as `PhosphorIcon` member names: a file format, and the application is not trimmed.
- `buildmsi.ps1` running `git clean -dxf`, and the blocking loads at startup: both documented.
- No secret, no suppressed warning, no `TODO`, no vulnerable package, no formatting drift.
