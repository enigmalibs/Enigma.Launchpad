# CODE-REVIEW-E7F9 — [Low] Texts that forget documents

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-e7f9-document-texts`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Name documents too.

## The finding

- **Severity:** Low
- **Rule:** STYLE — stale texts
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/Views/Pages/SettingsPageView.axaml:51`
  - `src/Enigma.Launchpad.Desktop/Views/Pages/WorkspacesPageView.axaml:154`
  - `packaging/linux/enigma-launchpad.desktop.in:6`

**Why it matters.** Three texts written before documents existed name only applications, folders and links.

**Evidence.** By reading.

## Steps

1. Correct the three texts; look for others in the views, the scripts and the README.

## Acceptance criteria

- Every text listing the kinds of shortcut lists all four.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Rewording anything else.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| The setting's description | "once a shortcut is opened" | Cannot go stale again | Listing four kinds |
