# FEATURE-2AAA — Update NuGet packages

**Status:** IN PROGRESS
**Type:** FEATURE
**Branches:** `feature/feature-2aaa-phase01-enigma-avalonia` · `feature/feature-2aaa-phase02-other-packages`
**Run:** feature/2026-12-31-packages-review-release

## Objective

Move every NuGet package of the solution to its latest stable version: Enigma.Avalonia.Desktop first, then the others.

## Context & constraints

- Versions live once, in `Directory.Packages.props`. From `dotnet list package --outdated` on 2026-12-31:

| Package | From | To |
|---|---|---|
| Enigma.Avalonia.Desktop | 1.3.0 | 1.4.0 |
| Enigma.Icons.Avalonia | 1.0.0 | 1.1.1 |
| Avalonia, .Desktop, .Themes.Fluent, .Fonts.Inter, .Headless, .Skia | 12.1.4 | 12.2.2 |
| Microsoft.Extensions.DependencyInjection, its Abstractions, Logging.Abstractions, Hosting | 10.0.14 | 11.0.1 |
| xunit.v3 | 4.0.2 | 4.0.4 |

- CommunityToolkit.Mvvm 8.4.2, AvaloniaUI.DiagnosticsSupport 2.2.3 and Microsoft.Testing.Extensions.CodeCoverage 18.12.0
  are the latest already. No package has a known vulnerability.
- Enigma.Avalonia.Desktop 1.4.0 changes behaviour the launchpad relies on: dialogs shown together queue up instead of
  sharing an answer, a dialog focuses its main button, `Closed` is raised once per closing, `ShowAsync` on an open
  dialog throws, buttons are disabled when their command cannot run, and `RegisterHost(null)` throws. Its notes say an
  application on Avalonia 12.2.2 works; its own floor stays 12.1.4.
- `TreatWarningsAsErrors` does not cover the XAML compiler's `AVLN` warnings: the warning count is read.

## PHASE01 — Enigma.Avalonia.Desktop 1.4.0

**Status:** DONE

1. Bump the package and the comment naming the version the Avalonia set is built against.
2. Check each behaviour change against the code that uses it: `UnhandledErrorReporter` (it waits for an open dialog to
   close), `LaunchpadDialogs` (it marks a delete dialog as dangerous and unmarks it when the answer comes, which may now
   be after the next dialog was set up), the forms that focus their first field, the navigation.
3. Adapt what the change breaks, with tests for two dialogs asked for together and for the focus of each form.

Acceptance: the suite passes; a form opens with the focus in its first field; a delete question following another dialog
looks like one, and the dialog after it does not.

## PHASE02 — All other packages

**Status:** TODO

1. Bump the Avalonia set together, then Enigma.Icons.Avalonia, Microsoft.Extensions and xunit.v3.
2. Read the release notes of what moved by a minor or major version for changes that matter here.
3. Fix new warnings and obsolete members; update the comments on the coupled set and on the Microsoft.Extensions band.

Acceptance: `dotnet list package --outdated` lists nothing; Debug and Release build with zero warnings; the suite passes;
no vulnerable package; the application starts.

## Out of scope

- Using new features of the packages, such as the accent palette.
- The .NET SDK and the target framework.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The Avalonia set | 12.2.2, ahead of the library's floor | The spec asks for the latest of all other packages, and the library's notes vouch for 12.2.2 | Held at 12.1.4, as in earlier releases |
| Microsoft.Extensions | 11.0.1, if it supports .NET 10 and the suite passes | The latest version, as asked | 10.0.16, the last of the runtime's band |
| Pre-release versions | Never | "Latest" means the latest stable | — |
| Phasing | Two | The library's behaviour changes are reviewed apart from version numbers | One phase |
