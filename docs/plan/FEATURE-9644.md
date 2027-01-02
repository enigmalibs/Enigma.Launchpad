# FEATURE-9644 — Release 1.8.0

**Status:** DONE
**Type:** FEATURE
**Run:** feature/2027-01-02-enigma-shell-window

## Objective

Cut version **1.8.0** (1.7.0 with the minor version incremented), with FEATURE-7366 (1.7.0) as the template and following
the `dotnet-release` skill. The release covers this run: the shell window, its settings and the editors. An item that
ended quarantined is left out of the notes.

## Context & constraints

- An application, not a package: no `dotnet pack`, no push to NuGet.
- `<Version>` is set once, in `Directory.Build.props`; `buildmsi.ps1` reads it from there.
- Tags are bare `X.Y.Z`; `1.8.0` does not exist yet. `docs/RELEASE.md` is generic: followed, not rewritten.
- `SECURITY.md` supports only the latest minor line.

## Steps

1. Check that `git tag --list 1.8.0` is empty.
2. `Directory.Build.props`: `<Version>1.8.0</Version>`.
3. `RELEASENOTES.md`: prepend `## 1.8.0 — 2027-01-02` in 1.7.0's shape, with *Upgrading from 1.7*, *Dependencies* with
   each version from and to, and *Version*. It says that the new window has not been run on Windows or macOS.
4. `README.md`: *What's new in 1.8*, then 1.7 in one sentence. `SECURITY.md`: 1.8.x supported, 1.7.x no longer.
5. `dotnet list package --outdated`: recorded; no other package moves in this release.
6. Build and test in Release and Debug; read the version off the build.
7. Print the runbook: the merges, the tag, the pushes, the installers.

## Acceptance criteria

- Release and Debug build with zero warnings; the whole suite passes in both.
- The built assemblies carry 1.8.0.
- The notes cover every `DONE` item of the run, and every path they quote exists.
- Nothing in the dev tags, pushes, merges into `develop` or `main`, builds or installs an installer.

## Out of scope

- Tagging, merging, pushing, building the installers.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The version number | 1.8.0 | The spec's rule, x.y+1.z | 1.7.1; 2.0.0 |
| Order in the run | Last | The notes describe what was built | First |
| Release date | 2027-01-02 | The run's date | — |
| Other packages | Left as they are | 1.7.0 updated them two days ago, and the spec names one | A general update |
| Tag | Bare `1.8.0`, printed | Matches earlier tags; a run never tags | `v1.8.0` |
