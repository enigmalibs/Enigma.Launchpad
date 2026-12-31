# CODE-REVIEW-8C20 — [Low] Addresses holding another address

**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-8c20-nested-address`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Look for a scheme only at the start.

## The finding

- **Severity:** Low
- **Rule:** EXC — valid input refused
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Core/Validation/UrlNormalizer.cs:38`

**Why it matters.** An address typed without its scheme gets `https://`, unless `://` appears anywhere in it.
`example.com/?next=https://other.org` is so refused as invalid.

**Evidence.** Probe: refused with "This is not a valid web address."

## Steps

1. A scheme is `://` before the first `/`, `?` or `#`.
2. Tests: an address in the query, in the path and after `#`; other schemes are still refused.

## Acceptance criteria

- Such an address is accepted and gets `https://`.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Accepting other schemes.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| The default scheme | `https`, as now | Unchanged | — |
