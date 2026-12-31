# CODE-REVIEW-C96A — [Medium] Website icons reach local hosts

**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-c96a-local-hosts`
**Run:** feature/2026-12-31-packages-review-release

## Objective

A public site cannot lead to a private address: check the address at the moment of connecting, after name resolution.

## The finding

- **Severity:** Medium
- **Rule:** SEC — requests a website can direct
- **Locations** (at `218cceb`):
  - `src/Enigma.Launchpad.Desktop/Services/WebsiteIconFetcher.cs:120,171-190,230,256`

**Why it matters.** The icon a page links, its manifest's icons and every redirect are followed wherever they point. A
public site can so make the launchpad send a GET to an address on the user's own network, such as a router's page that
acts on a plain GET.

**Evidence.** By reading: no check on the address of a linked icon, a manifest or a redirect.

## Steps

1. A pure `IsPublic(IPAddress)`: loopback, private, link-local, unique-local, carrier-grade, multicast and unspecified
   ranges, IPv4 mapped in IPv6 included.
2. The handler's connect step resolves the name and refuses private addresses unless the shortcut's own site is on
   such an address.
3. Connections are not shared between sites; a connection to the system's proxy is left alone.
4. Tests: the address ranges, a link, a manifest icon and a redirect to a private host, an intranet site that keeps
   its icon.

## Acceptance criteria

- A public site's links and redirects never open a connection to a private address.
- A shortcut to a local site still gets its icon.
- Debug build with zero warnings; the whole suite passes, with no test skipped that ran before.

## Out of scope

- Filtering by a proxy, which resolves names itself.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| One item or a phase of one review item | Its own item | The spec asks for a roadmap item per issue | One `CODE-REVIEW` item with a phase per finding |
| Where to check | At the connection | A check on the address alone misses names and redirects | Checking the link's text |
