# FEATURE-FE39 — Text fields as Enigma editors

**Run:** feature/2027-01-02-enigma-shell-window

## Summary

The nine fields the user types in are `TextEditor`s of Enigma.Avalonia.Desktop: the search on the Workspaces page, and
those of the name, workspace, shortcut and arguments forms. An error is under the editor it is about, which has a red
frame meanwhile. As before, it shows only once that field has been edited.

The forms' ViewModels share a base class, `FormViewModel`, which gives the visible errors through
`INotifyDataErrorInfo`: that is where the editors look for them. A target whose check answers late shows its error when
the answer is there.

Three styles cover what the library's editors lack: the context menu of a text field, an error that wraps, and, for the
two descriptions, a text that wraps.

## Files/modules touched

- Created: `src/Enigma.Launchpad.Desktop/ViewModels/Dialogs/FormViewModel.cs`
- Modified: `src/Enigma.Launchpad.Desktop/ViewModels/Dialogs/NameDialogViewModel.cs`, `WorkspaceEditorViewModel.cs`,
  `ShortcutEditorViewModel.cs`
- Modified: `src/Enigma.Launchpad.Desktop/Views/Dialogs/NameDialogView.axaml`, `WorkspaceEditorView.axaml`,
  `ShortcutEditorView.axaml`, `ArgumentsDialogView.axaml`, `Views/Pages/WorkspacesPageView.axaml`, `Themes/Styles.axaml`
- Created: `tests/Enigma.Launchpad.Desktop.UnitTests/FormEditorsViewTests.cs`
- Modified: `tests/Enigma.Launchpad.Desktop.UnitTests/LaunchpadDialogsViewTests.cs`, `TileActionsViewTests.cs`,
  `WorkspacesPageViewTests.cs`
- Created: `docs/done/FEATURE-FE39.md`
- Modified: `docs/roadmap.md`, `docs/plan/FEATURE-FE39.md`

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| The label of the shortcut's target | A label above the row, not the editor's `Title` | The *Browse…* button stays level with the field, whatever the editor shows under it |
| The labels that are not an editor's (*Icon*, *Program*, the target) | Look like an editor's title | Two looks in one form otherwise |
| Selecting the whole text when an editor gets the focus | Left on, the library's default | It is how the editors behave in the other Enigma apps |

## Deviations & follow-ups

- The first click in a field that has text selects all of it, and the second one places the caret: see above.
- The plan said that the errors reach a screen reader with the field. That was not checked, and the editors do not pass
  them on to Avalonia's own error display, so the sentence is gone from the plan.
- The missing context menu and the texts that do not wrap are for Enigma.Avalonia.Desktop. The styles can go once it
  does the same.

## Build/test evidence

- Baseline: the run's, in `docs/done/FEATURE-0647-PHASE01.md`.
- After: `dotnet build Enigma.Launchpad.slnx --no-incremental`: 0 warnings, 0 errors. 1,234 tests: 1,227 passed, 7
  skipped (Windows only), 0 failed. Nine tests added.
- Headless renders looked at: the shortcut form in both themes, at rest and with its three errors and a description of
  four lines; the workspace form in dark; the name and arguments forms and the search in light.
- Fix budget: 1 cycle used (`field`, a keyword in C# 14, as the name of a lambda's parameter).

## Documentation sweep

- Nothing became wrong: no document says which control a field is.
