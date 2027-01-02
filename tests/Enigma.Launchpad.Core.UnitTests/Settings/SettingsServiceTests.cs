using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Enigma.Launchpad.Core.Persistence;
using Enigma.Launchpad.Core.Settings;
using Enigma.Launchpad.Core.UnitTests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Enigma.Launchpad.Core.UnitTests.Settings;

public sealed class SettingsServiceTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 10, 12, 8, 30, 15, TimeSpan.Zero);

    private readonly TempDirectory _temp = new();
    private readonly SettingsService _settings;

    public SettingsServiceTests() => _settings = NewService();

    public void Dispose() => _temp.Dispose();

    [Fact]
    public void Defaults_FollowTheSystem_AndDoNotMinimize()
    {
        Assert.Equal(ThemePreference.System, AppSettings.Defaults.Theme);
        Assert.False(AppSettings.Defaults.MinimizeAfterLaunch);
        Assert.Equal(AppSettings.CurrentVersion, AppSettings.Defaults.Version);
    }

    [Fact]
    public void FilePath_IsBesideTheLaunchpad()
        => Assert.Equal(Path.Combine(_temp.Path, SettingsService.FileName), _settings.FilePath);

    [Fact]
    public async Task LoadAsync_WithoutAFile_KeepsTheDefaults()
    {
        await _settings.LoadAsync(TestContext.Current.CancellationToken);

        Assert.Equal(AppSettings.Defaults, _settings.Current);
        Assert.False(File.Exists(_settings.FilePath));
    }

    [Fact]
    public async Task WithAFileInTheWayOfTheDataFolder_LoadsTheDefaults_AndAFailedSaveDoesNotThrow()
    {
        SettingsService settings = new(new AppPaths(_temp.CreateFile("blocked", "a file")), new FixedTimeProvider(Now), NullLogger<SettingsService>.Instance);

        await settings.LoadAsync(TestContext.Current.CancellationToken);
        settings.Update(current => current with { MinimizeAfterLaunch = true });
        await settings.FlushAsync();

        Assert.True(settings.Current.MinimizeAfterLaunch);
    }

    [Fact]
    public async Task AFailedSave_IsTriedAgainByTheFlush()
    {
        string blocked = _temp.CreateFile("blocked", "a file");
        SettingsService settings = new(new AppPaths(blocked), new FixedTimeProvider(Now), NullLogger<SettingsService>.Instance);
        settings.Update(current => current with { MinimizeAfterLaunch = true });
        await settings.FlushAsync();

        File.Delete(blocked);
        await settings.FlushAsync();
        DateTime written = File.GetLastWriteTimeUtc(settings.FilePath);
        await settings.FlushAsync();

        Assert.Contains("\"minimizeAfterLaunch\": true", await File.ReadAllTextAsync(settings.FilePath, TestContext.Current.CancellationToken), StringComparison.Ordinal);
        Assert.Equal(written, File.GetLastWriteTimeUtc(settings.FilePath));
    }

    [Fact]
    public async Task WithoutADataFolder_TheFirstChangeCreatesIt()
    {
        SettingsService settings = new(new AppPaths(_temp.Combine("not-yet")), new FixedTimeProvider(Now), NullLogger<SettingsService>.Instance);

        await settings.LoadAsync(TestContext.Current.CancellationToken);
        settings.Update(current => current with { MinimizeAfterLaunch = true });
        await settings.FlushAsync();

        Assert.True(File.Exists(settings.FilePath));
    }

    [Fact]
    public async Task Update_IsSaved_AndReadBackByTheNextStart()
    {
        _settings.Update(current => current with { Theme = ThemePreference.Light, MinimizeAfterLaunch = true });
        await _settings.FlushAsync();

        SettingsService next = NewService();
        await next.LoadAsync(TestContext.Current.CancellationToken);

        Assert.Equal(ThemePreference.Light, next.Current.Theme);
        Assert.True(next.Current.MinimizeAfterLaunch);
    }

    [Fact]
    public async Task Update_WritesReadableJson_WithTheThemeByName()
    {
        _settings.Update(current => current with { Theme = ThemePreference.Dark });
        await _settings.FlushAsync();

        string json = await File.ReadAllTextAsync(_settings.FilePath, TestContext.Current.CancellationToken);

        Assert.Contains("\"version\": 1", json, StringComparison.Ordinal);
        Assert.Contains("\"theme\": \"dark\"", json, StringComparison.Ordinal);
        Assert.Contains("\"minimizeAfterLaunch\": false", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Update_RaisesChangedOnce_WithTheNewSettings()
    {
        List<AppSettings> raised = [];
        _settings.Changed += (_, e) => raised.Add(e.Settings);

        AppSettings result = _settings.Update(current => current with { Theme = ThemePreference.Dark });

        Assert.Equal(ThemePreference.Dark, Assert.Single(raised).Theme);
        Assert.Same(result, _settings.Current);
    }

    [Fact]
    public async Task Update_ThatChangesNothing_NeitherWritesNorRaises()
    {
        int raised = 0;
        _settings.Changed += (_, _) => raised++;

        _settings.Update(current => current with { Theme = ThemePreference.System });
        await _settings.FlushAsync();

        Assert.Equal(0, raised);
        Assert.False(File.Exists(_settings.FilePath));
    }

    [Fact]
    public async Task Update_PutsAnUnknownThemeBackToTheDefault()
    {
        _settings.Update(current => current with { Theme = ThemePreference.Dark });
        _settings.Update(current => current with { Theme = (ThemePreference)42 });
        await _settings.FlushAsync();

        Assert.Equal(ThemePreference.System, _settings.Current.Theme);
    }

    [Fact]
    public async Task ManyUpdates_LeaveTheLatestSettingsOnDisk()
    {
        ThemePreference[] themes = [ThemePreference.Dark, ThemePreference.Light, ThemePreference.System, ThemePreference.Dark];

        foreach (ThemePreference theme in themes)
        {
            _settings.Update(current => current with { Theme = theme, MinimizeAfterLaunch = !current.MinimizeAfterLaunch });
        }

        await _settings.FlushAsync();

        SettingsService next = NewService();
        await next.LoadAsync(TestContext.Current.CancellationToken);

        Assert.Equal(_settings.Current, next.Current);
        Assert.Equal([_settings.FilePath], Directory.GetFiles(_temp.Path));
    }

    [Fact]
    public async Task LoadAsync_ReadsAFileMissingFields_WithTheirDefaults()
    {
        _temp.CreateFile(SettingsService.FileName, "{ \"theme\": \"light\" }");

        await _settings.LoadAsync(TestContext.Current.CancellationToken);

        Assert.Equal(ThemePreference.Light, _settings.Current.Theme);
        Assert.False(_settings.Current.MinimizeAfterLaunch);
    }

    [Fact]
    public async Task LoadAsync_PutsANumericUnknownThemeBackToTheDefault()
    {
        _temp.CreateFile(SettingsService.FileName, "{ \"version\": 1, \"theme\": 7 }");

        await _settings.LoadAsync(TestContext.Current.CancellationToken);

        Assert.Equal(ThemePreference.System, _settings.Current.Theme);
    }

    [Fact]
    public void Defaults_ShowEverything_WithSmallIconsOnTheLeft()
        => Assert.Equal(
            new ShellSettings
            {
                ShowIcon = true,
                ShowTitle = true,
                ShowThemeButton = true,
                ShowAboutButton = true,
                ShowSettingsButton = true,
                NavigationSide = NavigationSide.Left,
                NavigationDisplay = NavigationDisplay.SmallIcon,
                CornerRadius = 6,
            },
            AppSettings.Defaults.Shell);

    [Fact]
    public async Task LoadAsync_ReadsAFileOf17_WithTheDefaultShell()
    {
        _temp.CreateFile(SettingsService.FileName, "{ \"version\": 1, \"theme\": \"light\", \"minimizeAfterLaunch\": true }");

        await _settings.LoadAsync(TestContext.Current.CancellationToken);

        Assert.Equal(new AppSettings { Theme = ThemePreference.Light, MinimizeAfterLaunch = true }, _settings.Current);
    }

    [Fact]
    public async Task TheShell_IsWrittenByName_AndReadBackByTheNextStart()
    {
        ShellSettings shell = new()
        {
            ShowIcon = false,
            ShowTitle = false,
            ShowThemeButton = false,
            ShowAboutButton = false,
            ShowSettingsButton = false,
            NavigationSide = NavigationSide.Bottom,
            NavigationDisplay = NavigationDisplay.LargeIconAndTitle,
            CornerRadius = 0,
        };

        _settings.Update(current => current with { Shell = shell });
        await _settings.FlushAsync();

        string json = await File.ReadAllTextAsync(_settings.FilePath, TestContext.Current.CancellationToken);
        Assert.Contains("\"navigationSide\": \"bottom\"", json, StringComparison.Ordinal);
        Assert.Contains("\"navigationDisplay\": \"largeIconAndTitle\"", json, StringComparison.Ordinal);

        SettingsService next = NewService();
        await next.LoadAsync(TestContext.Current.CancellationToken);
        Assert.Equal(shell, next.Current.Shell);
    }

    [Fact]
    public void ChangingTheTheme_KeepsTheShell()
    {
        _settings.Update(current => current with { Shell = current.Shell with { NavigationSide = NavigationSide.Top } });
        _settings.Update(current => current with { Theme = ThemePreference.Dark });

        Assert.Equal(NavigationSide.Top, _settings.Current.Shell.NavigationSide);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{ \"navigationSide\": 9, \"navigationDisplay\": -1, \"cornerRadius\": 17 }")]
    [InlineData("{ \"cornerRadius\": -1 }")]
    public async Task LoadAsync_PutsAShellItCannotActOnBackToTheDefaults(string shell)
    {
        _temp.CreateFile(SettingsService.FileName, $"{{ \"theme\": \"dark\", \"shell\": {shell} }}");

        await _settings.LoadAsync(TestContext.Current.CancellationToken);

        Assert.Equal(ThemePreference.Dark, _settings.Current.Theme);
        Assert.Equal(ShellSettings.Defaults, _settings.Current.Shell);
    }

    [Theory]
    [InlineData("{ not json")]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("{ \"theme\": \"purple\" }")]
    [InlineData("[]")]
    public async Task LoadAsync_MovesAnUnreadableFileAside_AndUsesTheDefaults(string contents)
    {
        _temp.CreateFile(SettingsService.FileName, contents);

        await _settings.LoadAsync(TestContext.Current.CancellationToken);

        string movedTo = Path.Combine(_temp.Path, "settings.corrupt-20261012083015.json");
        Assert.Equal(AppSettings.Defaults, _settings.Current);
        Assert.False(File.Exists(_settings.FilePath));
        Assert.Equal(contents, await File.ReadAllTextAsync(movedTo, TestContext.Current.CancellationToken));
    }

    private SettingsService NewService()
        => new(new AppPaths(_temp.Path), new FixedTimeProvider(Now), NullLogger<SettingsService>.Instance);
}
