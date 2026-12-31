# CODE-REVIEW-EE04 — [Medium] SIGTERM does not end the app

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-ee04-sigterm`
**Run:** feature/2026-12-31-packages-review-release

## Objective

End the application properly when the system asks it to.

## The finding

- **Severity:** Medium
- **Rule:** EXC — a request to stop that is dropped
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/App.axaml.cs:47-75`

**Why it matters.** The .NET host takes over SIGTERM and Ctrl+C, logs "Application is shutting down…" and waits for the
application to end, but nothing tells the window. The application goes on until it is killed: a logout or a shutdown
that relies on SIGTERM waits for its time limit, and a change being saved can be lost with the kill.

**Evidence.** Found while checking the package updates of this run: the application, started from a terminal, was still
running after SIGTERM and had to be killed.

## Steps

1. When the host is asked to stop, close the application on the UI thread, the way the window's close button does.
2. An ordinary close, which stops the host itself, does not close the application a second time.
3. Tests: the request reaches the UI thread; a run of the real application ended with SIGTERM.

## Acceptance criteria

- SIGTERM and Ctrl+C end the application, with its last changes saved.
- Closing the window works as before.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- The messages Windows sends when a session ends: Avalonia handles them.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Added during the run | Yes, before the release | It was found while building, and the spec asks for every issue to be fixed | A follow-up |
| Remove the host's signal handling instead | No | Changes could be lost: the process would end without saving | Letting the signal end the process |
