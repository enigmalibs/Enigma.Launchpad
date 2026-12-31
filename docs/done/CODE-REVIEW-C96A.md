# CODE-REVIEW-C96A — [Medium] Website icons reach local hosts

**Item:** CODE-REVIEW-C96A — [Medium] Website icons reach local hosts
**Branch:** `review/code-review-c96a-local-hosts`
**Run:** feature/2026-12-31-packages-review-release

## Summary

While looking for an icon, the launchpad no longer follows a site on the internet to an address of the user's own
network, whether by a link, a manifest or a redirect. The check is made on the address connected to, after the name
was resolved. A shortcut to a site of the user's network still gets its icon.

## Files/modules touched

- Created:
  - `src/Enigma.Launchpad.Desktop/Services/PublicAddresses.cs`
  - `src/Enigma.Launchpad.Desktop/Services/SiteConnections.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/PublicAddressesTests.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/SiteConnectionsTests.cs`
- Modified:
  - `README.md`
  - `src/Enigma.Launchpad.Desktop/Services/WebsiteIconFetcher.cs`
  - `tests/Enigma.Launchpad.Desktop.UnitTests/WebsiteIconFetcherTests.cs`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-C96A.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| When a private address is allowed | As long as nothing on the internet was reached in this fetch | It follows what was really connected to, so a name that changes its address between two requests gains nothing |
| Connections shared between sites | Each fetch has its own | A connection a local site opened could otherwise serve a public one |
| A name with public and private addresses | Its public ones are used | The icon is still found |
| The system's proxy | Recognised by its host and port, and left alone | It is the user's, often on this computer, and resolves names itself |

## Deviations & follow-ups

- `WebsiteIconFetcher` no longer holds a client for the whole session, so it is no longer disposable.
- A local site that redirects to the internet loses the right to private addresses for the rest of that fetch.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,116 tests: 1,109 passed, 7 skipped (Windows only), 0 failed.
- 44 tests added: 33 addresses, and whole fetches over the real HTTP handler on a made-up network (link by address and
  by name, manifest, redirect, local site, proxy) and once over real sockets.
- With the check switched off, six of them fail.
- Fix budget: 0 cycles used.

## Documentation sweep

- `README.md`, *Your data*: a site on the internet cannot lead the icon search to the user's network.
