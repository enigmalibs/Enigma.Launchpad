# CODE-REVIEW-37E4 — [Low] Main window registered transient

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-37e4-window-lifetime`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Register it as a singleton.

## The finding

- **Severity:** Low
- **Rule:** SOLID — lifetimes (`dotnet-di-design`)
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/DependencyInjection/ServiceCollectionExtensions.cs:70`

**Why it matters.** The application has one main window, but its registration would hand a second one to whoever asks.

**Evidence.** By reading.

## Steps

1. Change the registration.
2. Test: two requests give the same window.

## Acceptance criteria

- One main window per container.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- The pages' views, transient on purpose.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
