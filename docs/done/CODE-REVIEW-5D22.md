# CODE-REVIEW-5D22 — [Low] install.sh mangles special paths

**Item:** CODE-REVIEW-5D22 — [Low] install.sh mangles special paths
**Branch:** `review/code-review-5d22-install-exec`
**Run:** feature/2026-12-31-packages-review-release

## Summary

The Linux menu entry starts the application whatever characters its installation path holds. The installer escapes the
path as the Desktop Entry specification asks, and an `&` in it is no longer replaced.

## Files/modules touched

- Modified:
  - `packaging/linux/install.sh`
- Modified: `docs/roadmap.md`, `docs/plan/CODE-REVIEW-5D22.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| A `%` in the path | The entry starts the program through `env` | GLib does not find the program otherwise, although the entry is valid |
| `DOTNET_ROOT` in the entry | Quoted as one whole argument | The specification only knows whole quoted arguments |

## Deviations & follow-ups

- Not fixed: a build that needs an installed runtime, with that runtime in a non-standard place, does not start from a
  path holding `=`. The entry then goes through `env`, which takes such a path for a variable. The default build is
  not concerned.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,178 tests: 1,171 passed, 7 skipped (Windows only), 0 failed.
- A script installed a stand-in program under 15 paths, with and without a bundled runtime, and started it from its
  menu entry with `gio launch`: 14 of 30 worked before, all 30 after. The paths hold `&`, both quotes, `` ` ``, `$`,
  `%`, `\`, `;`, `|`, `<`, `>`, `*`, `?`, brackets, `~`, `#`, `!`, spaces and accents.
- `desktop-file-validate`: no error on any of the 30 entries.
- Everything was installed in a temporary folder; the desktop's own caches were not touched.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.
