# FEATURE-7366 — Release 1.7.0

**Item:** FEATURE-7366 — Release 1.7.0
**Branch:** `feature/feature-7366-release-1-7-0`
**Run:** feature/2026-12-31-packages-review-release

## Summary

Version **1.7.0**: 1.6.0 with the minor version incremented. The release covers this run, whose other items are all
`DONE`: FEATURE-2AAA (the package updates) and the 27 `CODE-REVIEW` items of the solution review.

The in-repo edits are made. The merges, the tag, the pushes and the installers are printed below for the user, never
run.

## Files/modules touched

- Modified:
  - `Directory.Build.props`
  - `README.md`
  - `RELEASENOTES.md`
  - `SECURITY.md`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-7366.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Sections of the notes | *Your changes are safer*, *Safer with what comes from outside*, *Smaller fixes*, then 1.6.0's *Upgrading*, *Dependencies*, *Version* | 27 fixes read better by what they change for the user than one by one |
| Fixes no user can notice | Left out of the notes (37E4, 653F, A4B8, E247) | They change the code or the tests only; the roadmap lists them |
| Older versions reading 1.7's files | Said in *Upgrading from 1.6* | 1.6's code reads the new empty icon file as unreadable and asks the site again |

## Deviations & follow-ups

- `pwsh` is not on this machine: `buildmsi.ps1`'s version read was replayed in Python, on the same XML path and
  pattern.
- Two README paragraphs edited earlier in the run were wrapped again at 120 columns.
- Not checked in this run: the Windows build and its 7 Windows-only tests, the MSI, and an install of 1.7.0 itself.

## Build/test evidence

- Baseline: see `docs/done/FEATURE-2AAA-PHASE01.md`.
- Full Debug build: 0 warnings, 0 errors. 1,179 tests: 1,172 passed, 7 skipped (Windows only), 0 failed.
- `git tag --list 1.7.0`: empty.
- Release build: 0 warnings, 0 errors; 1,179 tests, 1,172 passed, 7 skipped (Windows only), 0 failed.
- The built version, read in the Release assemblies: `1.7.0+51c7160a25937891939afd4bd3b1a671e47025d2`, the run
  branch's tip at build time.
- The version `buildmsi.ps1` will read: `1.7.0`.
- `dotnet list package`: nothing outdated, nothing vulnerable. `dotnet format whitespace --verify-no-changes`: clean.
- Every repository path the new notes quote exists.
- Nothing in this dev tagged, pushed, merged into `develop` or `main`, or built or installed an installer.
- Fix budget: 0 cycles used.

## Documentation sweep

- Nothing in the README, `docs/RELEASE.md` or `SECURITY.md` became wrong.

## Runbook (printed, for the user to run)

1. Pre-flight: `dotnet build Enigma.Launchpad.slnx -c Release`;
   `dotnet test --solution Enigma.Launchpad.slnx -c Release`. Once on Windows too, for the 7 tests skipped here.
2. `git switch develop && git merge --no-ff feature/2026-12-31-packages-review-release`, then
   `git switch main && git merge --no-ff develop`.
3. `git tag 1.7.0` (bare, like `1.0.0` to `1.6.0`).
4. `git push origin develop main` and `git push origin 1.7.0`.
5. On `main`, with every new file committed (it runs `git clean -dxf`): `packaging\windows\buildmsi.bat`, which leaves
   `artifacts\Enigma.Launchpad.1.7.0.msi`. Install it; it replaces 1.6.0. On Linux, `packaging/linux/install.sh`.
6. Post-release checks as in `docs/RELEASE.md` §7: one *Enigma Launchpad* at 1.7.0 in *Installed apps*, About shows
   1.7.0 with the tagged commit, the shortcuts are intact.
