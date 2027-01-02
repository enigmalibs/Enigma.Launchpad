using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Editors;
using Enigma.Launchpad.Core.Shortcuts;
using Enigma.Launchpad.Core.Validation;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Enigma.Launchpad.Desktop.ViewModels.Dialogs;
using Enigma.Launchpad.Desktop.Views.Dialogs;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

/// <summary>
/// The fields of the forms, as the library's editors: where an error shows, and when, and how a long text is laid out.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class FormEditorsViewTests(HeadlessAvaloniaFixture fixture)
{
    private static readonly string LongText = string.Concat(Enumerable.Repeat("a long description ", 10)).Trim();

    [Fact]
    public void TheNameForm_ShowsItsErrorInTheEditor_OnceEdited()
        => fixture.RunAsync(async () =>
        {
            NameDialogViewModel form = new("Group name", null, name => string.IsNullOrWhiteSpace(name) ? "Enter a name." : null);
            NameDialogView view = new() { DataContext = form };
            using FormWindow window = new(view);
            TextEditor name = window.Editor("NameBox");

            Assert.Equal("Group name", name.Title);
            Assert.False(form.IsValid);
            await AssertErrorAsync(name, null);

            name.Text = "Tools";
            await AssertErrorAsync(name, null);

            name.Text = string.Empty;
            await AssertErrorAsync(name, "Enter a name.");

            name.Text = "Tools";
            await AssertErrorAsync(name, null);
            Assert.True(form.IsValid);
        });

    [Fact]
    public void TheWorkspaceForm_ShowsEachErrorInItsOwnEditor()
        => fixture.RunAsync(async () =>
        {
            WorkspaceEditorViewModel form = new(null, ["Dev"], new ShortcutValidator(new FakeCommandResolver()));
            using FormWindow window = new(new WorkspaceEditorView { DataContext = form });
            TextEditor title = window.Editor("TitleBox");
            TextEditor description = window.Editor("DescriptionBox");

            await AssertErrorAsync(title, null);

            title.Text = "dev";
            await AssertErrorAsync(title, form.TitleError);
            await AssertErrorAsync(description, null);

            description.Text = new string('d', 201);
            await AssertErrorAsync(description, form.DescriptionError);

            title.Text = "Lab";
            await AssertErrorAsync(title, null);
            await AssertErrorAsync(description, form.DescriptionError);
        });

    [Fact]
    public void TheShortcutForm_ShowsTheTargetsError_WhenItsLateAnswerIsThere()
        => fixture.RunAsync(async () =>
        {
            TaskCompletionSource answer = new();
            ShortcutEditorViewModel form = new(
                ShortcutKind.Directory,
                null,
                new ShortcutValidator(new FakeCommandResolver()),
                new FakePathPicker(),
                new FakeShortcutIcons(),
                async check =>
                {
                    await answer.Task;
                    return check();
                });
            using FormWindow window = new(new ShortcutEditorView { DataContext = form });
            TextEditor target = window.Editor("TargetBox");

            target.Text = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            await AssertErrorAsync(target, null);

            answer.SetResult();
            await WindowHarness.WaitUntilAsync(() => !form.IsCheckingTarget);

            Assert.NotNull(form.TargetError);
            await AssertErrorAsync(target, form.TargetError);
            await AssertErrorAsync(window.Editor("NameBox"), null);
        });

    [Fact]
    public void TheBrowseButton_StaysLevelWithItsField_WhenTheFieldShowsAnError()
        => fixture.RunAsync(async () =>
        {
            ShortcutEditorViewModel form = new(
                ShortcutKind.Directory,
                null,
                new ShortcutValidator(new FakeCommandResolver()),
                new FakePathPicker(),
                new FakeShortcutIcons(),
                check => Task.FromResult(check()));
            ShortcutEditorView view = new() { DataContext = form };
            using FormWindow window = new(view);
            TextEditor target = window.Editor("TargetBox");
            Button browse = view.FindControl<Button>("BrowseButton") ?? throw new InvalidOperationException("No Browse button.");

            AssertLevel();

            target.Text = "not a path";
            await WindowHarness.WaitUntilAsync(() => target.HasValidationError);
            window.UpdateLayout();
            AssertLevel();

            void AssertLevel()
            {
                Border frame = target.GetVisualDescendants().OfType<Border>().First(border => border.Name == "PART_Border");
                Assert.InRange(Math.Abs(CentreY(frame, view) - CentreY(browse, view)), 0, 1);
            }
        });

    [Theory]
    [InlineData("workspace")]
    [InlineData("shortcut")]
    public void ALongDescription_Wraps_AndTheEditorGrowsWithIt(string kind)
        => fixture.RunAsync(async () =>
        {
            ShortcutValidator validator = new(new FakeCommandResolver());
            Control view = kind == "workspace"
                ? new WorkspaceEditorView { DataContext = new WorkspaceEditorViewModel(null, [], validator) }
                : new ShortcutEditorView { DataContext = new ShortcutEditorViewModel(ShortcutKind.Url, null, validator, new FakePathPicker(), new FakeShortcutIcons()) };
            using FormWindow window = new(view);
            TextEditor description = window.Editor("DescriptionBox");
            double oneLine = description.Bounds.Height;

            description.Text = LongText;
            await WindowHarness.SettleAsync();
            window.UpdateLayout();

            ScrollViewer area = description.GetVisualDescendants().OfType<ScrollViewer>().First();
            Assert.True(description.Bounds.Height > oneLine + 10);
            Assert.True(area.Extent.Width <= area.Viewport.Width);
            Assert.True(area.Extent.Height <= area.Viewport.Height);
        });

    [Fact]
    public void ALongError_Wraps()
        => fixture.RunAsync(async () =>
        {
            using FormWindow window = new(new NameDialogView { DataContext = new NameDialogViewModel("Name", null, name => name == "x" ? LongText : null) });
            TextEditor name = window.Editor("NameBox");

            name.Text = "x";
            await AssertErrorAsync(name, LongText);
            window.UpdateLayout();

            TextBlock error = ErrorLine(name);
            Assert.True(error.TextLayout.TextLines.Count > 1);
            Assert.True(error.Bounds.Width <= name.Bounds.Width);
        });

    [Fact]
    public void EveryEditor_HasTheContextMenuOfATextField()
        => fixture.Run(() =>
        {
            ShortcutValidator validator = new(new FakeCommandResolver());
            using FormWindow window = new(new ShortcutEditorView
            {
                DataContext = new ShortcutEditorViewModel(ShortcutKind.Application, null, validator, new FakePathPicker(), new FakeShortcutIcons()),
            });
            using FormWindow plain = new(new TextBox());

            TextEditor[] editors = [.. window.Content.GetVisualDescendants().OfType<TextEditor>()];
            TextBox box = (TextBox)plain.Content;

            Assert.Equal(4, editors.Length);
            Assert.NotNull(box.ContextFlyout);
            Assert.All(editors, editor => Assert.Same(box.ContextFlyout, editor.ContextFlyout));
        });

    [Fact]
    public void AForm_GivesOnlyTheErrorsItShows()
    {
        WorkspaceEditorViewModel form = new(null, [], new ShortcutValidator(new FakeCommandResolver()));
        List<string?> changed = [];
        form.ErrorsChanged += (_, e) => changed.Add(e.PropertyName);

        Assert.False(form.IsValid);
        Assert.False(form.HasErrors);
        Assert.Empty(form.GetErrors(null));

        form.Title = "Dev";
        form.Title = string.Empty;

        Assert.True(form.HasErrors);
        Assert.Equal([form.TitleError], form.GetErrors(nameof(form.Title)).Cast<string>());
        Assert.Equal([form.TitleError], form.GetErrors(null).Cast<string>());
        Assert.Empty(form.GetErrors(nameof(form.Description)));
        Assert.Contains(nameof(form.Title), changed);
    }

    private static async Task AssertErrorAsync(TextEditor editor, string? error)
    {
        await WindowHarness.SettleAsync();

        Assert.Equal(error is not null, editor.HasValidationError);
        Assert.Equal(error, editor.ValidationErrorMessage);
        Assert.Equal(error is not null, ErrorLine(editor).IsVisible);
    }

    private static TextBlock ErrorLine(TextEditor editor)
        => editor.GetVisualDescendants().OfType<TextBlock>().Single(block => block.Name == "PART_ErrorMessage");

    private static double CentreY(Visual visual, Visual relativeTo)
        => (visual.TranslatePoint(new Point(0, visual.Bounds.Height / 2), relativeTo) ?? throw new InvalidOperationException("Not in the form.")).Y;

    /// <summary>
    /// A form in a window of a dialog's width, with the application's styles.
    /// </summary>
    private sealed class FormWindow : IDisposable
    {
        private readonly Window _window;

        public FormWindow(Control content)
        {
            Content = content;
            _window = new Window { Content = content, Width = 520, Height = 720 };
            _window.Show();
            _window.UpdateLayout();
        }

        public Control Content { get; }

        public TextEditor Editor(string name)
            => Content.FindControl<TextEditor>(name) ?? throw new InvalidOperationException($"No {name}.");

        public void UpdateLayout() => _window.UpdateLayout();

        public void Dispose()
        {
            _window.Content = null;
            _window.Close();
        }
    }
}
