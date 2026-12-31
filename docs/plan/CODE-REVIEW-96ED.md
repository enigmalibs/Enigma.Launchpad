# CODE-REVIEW-96ED — [Medium] Icon downloads never time out

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-96ed-download-time-limit`
**Run:** feature/2026-12-31-packages-review-release

## Objective

One deadline over the whole request, headers and body.

## The finding

- **Severity:** Medium
- **Rule:** PERF/EXC — an unbounded wait
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/Services/WebsiteIconFetcher.cs:96,120,230,256`

**Why it matters.** Requests return once the headers arrive, and `HttpClient.Timeout` stops counting there. A site
that sends its page a byte at a time keeps the download, and the tile waiting for it, going for as long as it likes,
though the class says every request is bounded in time.

**Evidence.** Probe: with a site sending one byte every half second, the fetch was still pending past the 10 second
timeout.

## Steps

1. A helper sends a request and reads its body under one linked cancellation of 10 seconds; the three places use it.
2. A caller's own cancellation still surfaces as such; a deadline is a site with no answer.
3. Tests: a dripping page, a dripping icon, a caller's cancellation, with a fake clock.

## Acceptance criteria

- A request never lasts longer than its limit, body included.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- A limit over all of a site's requests together: their number is already bounded.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| The limit | 10 seconds, as now | The value the class documents | A new setting |
