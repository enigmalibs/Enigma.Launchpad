# FEATURE-9644 — Release 1.8.0

**Run:** feature/2027-01-02-enigma-shell-window

## Summary

Version **1.8.0**: 1.7.0 with the minor version incremented. The release covers this run, whose other items are `DONE`:
FEATURE-0647 (the shell window, in five phases) and FEATURE-FE39 (the editors).

The in-repo edits are made. The merges, the tag, the pushes and the installers are printed below for the user, never
run.

## Files/modules touched

- Modified: `Directory.Build.props`, `README.md`, `RELEASENOTES.md`, `SECURITY.md`
- Created: `docs/done/FEATURE-9644.md`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-9644.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The new look of the navigation bar | Said in *Upgrading*, with the choice that brings 1.7's back | It changes for everyone who updates |
| A 1.7 that reads 1.8's settings | Said in *Upgrading* | It opens the file, and drops the `shell` object when it saves |

## Deviations & follow-ups

- **A test failed once, and its cause was not found.** `SiteConnectionsTests.TheUsersProxy_IsReachedWhereverItIs`
  failed after 21 seconds in the first Release run, in which the suite was split over three processes at once. It has a
  real limit of 10 seconds per request, so a busy machine is the likely cause, but that is not shown. The test and the
  code it covers are the same as at `80e081b`. It did not fail again: 6 runs of its class alone, 6 runs of half the
  suite three at a time, and the whole suite in Debug and in Release. The same half at `80e081b` passed 6 times too.
  A test on a clock moved by hand would not depend on the machine.
- The copyright says 2026, in `Directory.Build.props` and `LICENSE.md`. It was left as it is.
- Not checked in this run: the Windows build and its 7 Windows-only tests, the MSI, an install of 1.8.0 itself, and the
  new window on Windows and macOS.

## Build/test evidence

- Baseline: the run's, in `docs/done/FEATURE-0647-PHASE01.md`.
- `git tag --list 1.8.0`: empty.
- Release build: 0 warnings, 0 errors. `dotnet test --solution Enigma.Launchpad.slnx -c Release`: 1,234 tests, 1,227
  passed, 7 skipped (Windows only), 0 failed. The run before it is the one with the failure above.
- Debug build: 0 warnings, 0 errors; the same counts.
- The version in the Release assemblies: `1.8.0+a16729a9ec7c385246ed9994997dd44638d8ccce`, the run branch's tip at
  build time. The one `buildmsi.ps1` will read, on the same XML path: `1.8.0`.
- The real application on a private off-screen X11 screen, without a settings file: it starts, and ends with exit code
  0 on SIGTERM.
- `dotnet list package --outdated` and `--vulnerable`: nothing. `dotnet format whitespace --verify-no-changes`: clean.
- Every repository path the new notes quote exists.
- Nothing in this dev tagged, pushed, merged into `develop` or `main`, or built or installed an installer.
- Fix budget: 0 cycles used. Nothing was changed for the failure above.

## Documentation sweep

- Nothing in `docs/RELEASE.md` became wrong.

## Runbook (printed, for the user to run)

1. Pre-flight: `dotnet build Enigma.Launchpad.slnx -c Release`;
   `dotnet test --solution Enigma.Launchpad.slnx -c Release`. Once on Windows too, for the 7 tests skipped here, and to
   look at the new window there.
2. `git switch develop && git merge --no-ff feature/2027-01-02-enigma-shell-window`, then
   `git switch main && git merge --no-ff develop`.
3. `git tag 1.8.0` (bare, like `1.0.0` to `1.7.0`).
4. `git push origin develop main` and `git push origin 1.8.0`.
5. On `main`, with every new file committed (it runs `git clean -dxf`): `packaging\windows\buildmsi.bat`, which leaves
   `artifacts\Enigma.Launchpad.1.8.0.msi`. Install it; it replaces 1.7.0. On Linux, `packaging/linux/install.sh`.
6. Post-release checks as in `docs/RELEASE.md` §7: one *Enigma Launchpad* at 1.8.0 in *Installed apps*, About shows
   1.8.0 with the tagged commit, the shortcuts are intact.
