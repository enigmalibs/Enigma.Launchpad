# FEATURE-FE39 — Text fields as Enigma editors

**Status:** TODO
**Type:** FEATURE
**Run:** feature/2027-01-02-enigma-shell-window

## Objective

Every field the user types in is an editor of Enigma.Avalonia.Desktop, with its title and its error in the editor.

## Context & constraints

- Nine fields take input today, all `TextBox`: the search on the Workspaces page; the name dialog; the workspace's title
  and description; the shortcut's name, target, arguments and description; the arguments of *Run with arguments…*.
- The details of an unexpected error are a read-only `TextBox`, in a dialog that is the same in every Enigma app.
- An editor writes `HasValidationError` and `ValidationErrorMessage` itself each time its text's binding reports, so a
  binding on those two is lost. It shows what the ViewModel says through `INotifyDataErrorInfo`.
- The library's editors have no context menu, their error message does not wrap, and a `TextEditor` scrolls sideways
  where the descriptions wrap today.
- An error shows only once its field has been edited; the confirm button waits for a valid form either way.

## Steps

1. The form ViewModels say their visible errors through `INotifyDataErrorInfo`, from one shared base class. The
   `Visible…Error` properties stay, and say the same.
2. The nine fields become `TextEditor`s: `Title` for the label, the editor's own error line, the search's glyph as
   `LeadingContent`.
3. Styles for every editor: the text box's context menu, an error that wraps. A class for a field whose text wraps.
4. The hints under the fields and the *Browse…* button stay.
5. Tests: each form's error in its editor, and its absence before an edit; the context menu; a description that wraps;
   the focus in the first field.

## Acceptance criteria

- No `TextBox` is left in the views but the details of an unexpected error.
- A form opens without an error, shows one under the edited field, and clears it once the value is right.
- A target whose check answers late shows its error when the answer is there.
- A long description and a long error wrap, and nothing is cut. The forms are looked at in both themes.

## Out of scope

- The `ComboBox`es, and the number field of the window's corners.
- Changing the library.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| The details box of the error dialog | Stays a `TextBox` | Nothing is typed there, and the dialog is the same in every Enigma app | `MultiLineTextEditor` here alone |
| How an editor learns its error | `INotifyDataErrorInfo` in the ViewModels | It is what the editors show, and it reaches a screen reader with the field | Setting the editor's two error properties, which it overwrites |
| The descriptions | `TextEditor` that wraps | They are one line of text, without line breaks | `MultiLineTextEditor`, which takes Enter |
| *Browse…* | Beside the field, as today | It has a text, and the field needs its width | In the editor's action slot |
