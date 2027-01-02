using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Launchpad.Core.Settings;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Enigma.Launchpad.Desktop.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

public sealed class ShellSettingsViewModelTests
{
    private readonly FakeSettingsService _settings = new();
    private readonly ShellSettingsViewModel _shell;

    public ShellSettingsViewModelTests() => _shell = new ShellSettingsViewModel(_settings);

    [Fact]
    public void EverySetter_ChangesItsOwnSetting()
    {
        _shell.ShowIcon = false;
        Assert.Equal(new ShellSettings { ShowIcon = false }, _settings.Current.Shell);
        _shell.ShowIcon = true;

        _shell.ShowTitle = false;
        Assert.Equal(new ShellSettings { ShowTitle = false }, _settings.Current.Shell);
        _shell.ShowTitle = true;

        _shell.ShowThemeButton = false;
        Assert.Equal(new ShellSettings { ShowThemeButton = false }, _settings.Current.Shell);
        _shell.ShowThemeButton = true;

        _shell.ShowAboutButton = false;
        Assert.Equal(new ShellSettings { ShowAboutButton = false }, _settings.Current.Shell);
        _shell.ShowAboutButton = true;

        _shell.ShowSettingsButton = false;
        Assert.Equal(new ShellSettings { ShowSettingsButton = false }, _settings.Current.Shell);
        _shell.ShowSettingsButton = true;

        _shell.NavigationSide = NavigationSide.Right;
        Assert.Equal(new ShellSettings { NavigationSide = NavigationSide.Right }, _settings.Current.Shell);
        _shell.NavigationSide = NavigationSide.Left;

        _shell.NavigationDisplay = NavigationDisplay.LargeIcon;
        Assert.Equal(new ShellSettings { NavigationDisplay = NavigationDisplay.LargeIcon }, _settings.Current.Shell);
        _shell.NavigationDisplay = NavigationDisplay.SmallIcon;

        _shell.CornerRadius = 12;
        Assert.Equal(new ShellSettings { CornerRadius = 12 }, _settings.Current.Shell);
    }

    [Theory]
    [InlineData(NavigationSide.Left, Dock.Left)]
    [InlineData(NavigationSide.Right, Dock.Right)]
    [InlineData(NavigationSide.Top, Dock.Top)]
    [InlineData(NavigationSide.Bottom, Dock.Bottom)]
    public void TheSide_IsGivenToTheWindow(NavigationSide side, Dock expected)
    {
        _shell.NavigationSide = side;

        Assert.Equal(expected, _shell.NavigationBarPlacement);
    }

    [Theory]
    [InlineData(NavigationDisplay.SmallIcon, NavigationDisplayMode.SmallIconWithTooltip)]
    [InlineData(NavigationDisplay.SmallIconAndTitle, NavigationDisplayMode.SmallIconWithTitleBeside)]
    [InlineData(NavigationDisplay.LargeIcon, NavigationDisplayMode.LargeIconWithTooltip)]
    [InlineData(NavigationDisplay.LargeIconAndTitle, NavigationDisplayMode.LargeIconWithTitleBelow)]
    public void TheDisplay_IsGivenToTheNavigationBar(NavigationDisplay display, NavigationDisplayMode expected)
    {
        _shell.NavigationDisplay = display;

        Assert.Equal(expected, _shell.NavigationBarDisplayMode);
    }

    [Fact]
    public void TheLists_OfferEveryChoice_TheDefaultFirst()
    {
        Assert.Equal(Enum.GetValues<NavigationSide>(), _shell.NavigationSides.Select(option => option.Value));
        Assert.Equal(Enum.GetValues<NavigationDisplay>(), _shell.NavigationDisplays.Select(option => option.Value));
        Assert.Same(_shell.NavigationSides[0], _shell.SelectedNavigationSide);
        Assert.Same(_shell.NavigationDisplays[0], _shell.SelectedNavigationDisplay);
    }

    [Fact]
    public void AListBeingTornDown_OrAnEmptyField_ChangesNothing()
    {
        _shell.SelectedNavigationSide = null!;
        _shell.SelectedNavigationDisplay = null!;
        _shell.CornerRadiusNumber = null;

        Assert.Equal(0, _settings.Updates);
    }

    [Fact]
    public void AChangeMadeElsewhere_IsAnnounced()
    {
        List<string?> changed = [];
        _shell.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        _settings.Update(current => current with { Shell = new ShellSettings { ShowTitle = false } });

        Assert.Equal([string.Empty], changed);
        Assert.False(_shell.ShowTitle);
    }
}

/// <summary>
/// The shell's settings in the real window: read from the file at the start, and followed while it runs.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class ShellSettingsWindowTests
{
    private const string EverythingElse =
        """
        {
          "theme": "dark",
          "shell": {
            "showIcon": false,
            "showTitle": false,
            "showThemeButton": false,
            "showAboutButton": false,
            "showSettingsButton": false,
            "navigationSide": "bottom",
            "navigationDisplay": "largeIconAndTitle",
            "cornerRadius": 12
          }
        }
        """;

    private readonly HeadlessAvaloniaFixture _fixture;

    public ShellSettingsWindowTests(HeadlessAvaloniaFixture fixture) => _fixture = fixture;

    [Fact]
    public void WithoutAFile_TheWindowHasTheDefaults()
        => _fixture.Run(() =>
        {
            using WindowHarness harness = new();

            AssertWindow(harness, shown: true, Dock.Left, NavigationDisplayMode.SmallIconWithTooltip, 6);
        });

    [Fact]
    public void TheSettingsOfTheFile_AreAppliedAtTheStart()
        => _fixture.Run(() =>
        {
            using WindowHarness harness = new(settings: EverythingElse);

            AssertWindow(harness, shown: false, Dock.Bottom, NavigationDisplayMode.LargeIconWithTitleBelow, 12);
        });

    [Fact]
    public void AChange_IsFollowedWhileTheWindowIsOpen_AndBack()
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new();
            ISettingsService settings = harness.Provider.GetRequiredService<ISettingsService>();

            settings.Update(current => current with
            {
                Shell = new ShellSettings
                {
                    ShowIcon = false,
                    ShowTitle = false,
                    ShowThemeButton = false,
                    ShowAboutButton = false,
                    ShowSettingsButton = false,
                    NavigationSide = NavigationSide.Right,
                    NavigationDisplay = NavigationDisplay.SmallIconAndTitle,
                    CornerRadius = 0,
                },
            });
            await WindowHarness.SettleAsync();
            AssertWindow(harness, shown: false, Dock.Right, NavigationDisplayMode.SmallIconWithTitleBeside, 0);

            settings.Update(current => current with { Shell = ShellSettings.Defaults });
            await WindowHarness.SettleAsync();
            AssertWindow(harness, shown: true, Dock.Left, NavigationDisplayMode.SmallIconWithTooltip, 6);
        });

    [Theory]
    [InlineData(NavigationSide.Left)]
    [InlineData(NavigationSide.Right)]
    [InlineData(NavigationSide.Top)]
    [InlineData(NavigationSide.Bottom)]
    public void TheNavigationBar_IsDrawnOnItsSideOfThePage(NavigationSide side)
        => _fixture.RunAsync(async () =>
        {
            using WindowHarness harness = new(settings: $"{{ \"shell\": {{ \"navigationSide\": \"{side.ToString().ToLowerInvariant()}\" }} }}");
            await WindowHarness.SettleAsync();
            harness.Window.UpdateLayout();

            NavigationView bar = Assert.IsType<NavigationView>(harness.Window.NavigationBar);
            Rect barBounds = Bounds(harness, bar);
            Rect pageBounds = Bounds(harness, harness.Window.FindControl<ContentControl>("PageHost") ?? throw new InvalidOperationException("No page."));

            Assert.Equal(side is NavigationSide.Top or NavigationSide.Bottom ? NavigationOrientation.Horizontal : NavigationOrientation.Vertical, bar.Orientation);
            Assert.True(side switch
            {
                NavigationSide.Left => barBounds.Right <= pageBounds.Left,
                NavigationSide.Right => barBounds.Left >= pageBounds.Right,
                NavigationSide.Top => barBounds.Bottom <= pageBounds.Top,
                _ => barBounds.Top >= pageBounds.Bottom,
            });
        });

    private static void AssertWindow(WindowHarness harness, bool shown, Dock side, NavigationDisplayMode display, double radius)
    {
        harness.Window.UpdateLayout();

        Assert.Equal(shown, Part<ContentPresenter>(harness, "PART_TitleBarIcon").IsVisible);
        Assert.Equal(shown, Part<TextBlock>(harness, "PART_Title").IsEffectivelyVisible);

        foreach (string name in new[] { "ThemeButton", "AboutButton", "SettingsButton" })
        {
            Assert.Equal(shown, harness.Window.FindControl<ShellTitleBarButton>(name)?.IsVisible);
        }

        Assert.Equal(side, harness.Window.NavigationBarPlacement);
        Assert.Equal(display, Assert.IsType<NavigationView>(harness.Window.NavigationBar).DisplayMode);
        Assert.Equal(new CornerRadius(radius), harness.Window.CornerRadius);
    }

    private static T Part<T>(WindowHarness harness, string name)
        where T : Control
        => harness.Window.GetVisualDescendants().OfType<T>().Single(part => part.Name == name);

    private static Rect Bounds(WindowHarness harness, Visual visual)
        => new(visual.TranslatePoint(default, harness.Window) ?? throw new InvalidOperationException("Not in the window."), visual.Bounds.Size);
}
