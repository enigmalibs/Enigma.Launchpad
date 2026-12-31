# FEATURE-7366 — Release 1.7.0

**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-7366-release-1-7-0`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Cut version **1.7.0** (1.6.0 with the minor version incremented), with FEATURE-8698 (1.6.0) as the template and following
the `dotnet-release` skill. The release covers this run: the package updates and the fixes of the solution review. An
item that ended quarantined is left out of the notes.

## Context & constraints

- An application, not a package: no `dotnet pack`, no push to NuGet.
- `<Version>` is set once, in `Directory.Build.props`; `buildmsi.ps1` reads it from there.
- Tags are bare `X.Y.Z`; `1.7.0` does not exist yet. `docs/RELEASE.md` is generic: followed, not rewritten.
- `SECURITY.md` supports only the latest minor line.

## Steps

1. Check that `git tag --list 1.7.0` is empty.
2. `Directory.Build.props`: `<Version>1.7.0</Version>`; run `buildmsi.ps1`'s version read against it.
3. `RELEASENOTES.md`: prepend `## 1.7.0 — 2026-12-31` in 1.6.0's shape, with every fix a user can notice, *Upgrading from
   1.6*, *Dependencies* with each version from and to, and *Version*.
4. `README.md`: *What's new in 1.7*, then 1.6 in one sentence. `SECURITY.md`: 1.7.x supported, 1.6.x no longer.
5. Build and test in Release and Debug; read the version off the build.
6. Print the runbook: the merges, the tag, the pushes, the installers.

## Acceptance criteria

- Release and Debug build with zero warnings; the whole suite passes in both.
- The built assemblies carry 1.7.0; `buildmsi.ps1`'s version read gives 1.7.0.
- The notes cover every `DONE` item of the run, and every path they quote exists.
- Nothing in the dev tags, pushes, merges into `develop` or `main`, builds or installs an installer.

## Out of scope

- Tagging, merging, pushing, building the installers.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The version number | 1.7.0 | The spec's rule, x.y+1.z | 1.6.1; 2.0.0 |
| Order in the run | Last | The notes describe what was built | First |
| Release date | 2026-12-31 | The run's date | — |
| Tag | Bare `1.7.0`, printed | Matches earlier tags; a run never tags | `v1.7.0` |
