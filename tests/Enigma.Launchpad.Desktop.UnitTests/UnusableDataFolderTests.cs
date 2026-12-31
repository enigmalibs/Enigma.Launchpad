using System;
using System.IO;
using System.Threading.Tasks;
using Enigma.Launchpad.Core.Persistence;
using Enigma.Launchpad.Core.Settings;
using Enigma.Launchpad.Desktop.Services;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

/// <summary>
/// A data folder that cannot be used: the launchpad works, says so, and closes in good order.
/// </summary>
public sealed class UnusableDataFolderTests : IDisposable
{
    private readonly TempDirectory _temp = new();

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task WithAFileInTheWay_TheLaunchpadStarts_AndSaysThatChangesAreNotSaved()
    {
        string blocked = Path.Combine(_temp.Path, "blocked");
        await File.WriteAllTextAsync(blocked, "a file", TestContext.Current.CancellationToken);
        RecordingNotifications notifications = new();
        JsonLaunchpadStore store = new(new AppPaths(blocked), TimeProvider.System, NullLogger<JsonLaunchpadStore>.Instance);
        LaunchpadSession session = new(store, notifications, NullLogger<LaunchpadSession>.Instance);

        await session.LoadAsync();
        session.AddProfile("Work");
        await session.FlushAsync();

        Assert.Contains(session.Profiles, profile => profile.Name == "Work");
        Assert.Contains(notifications.Shown, shown => shown.Severity == "Error");
    }

    [Fact]
    public async Task ShutDown_SavesTheSettings_EvenWhenSavingTheShortcutsFails()
    {
        FakeLaunchpadStore store = new() { SaveFailure = new InvalidOperationException("not an I/O error") };
        HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(null);
        App.ConfigureServices(builder.Services);
        builder.Services.AddSingleton<IAppPaths>(new AppPaths(_temp.Path));
        builder.Services.AddSingleton<ILaunchpadStore>(store);
        RecordingLogger<App> logger = new();
        builder.Services.AddSingleton<ILogger<App>>(logger);
        IHost host = builder.Build();
        await host.StartAsync(TestContext.Current.CancellationToken);
        ILaunchpadSession session = host.Services.GetRequiredService<ILaunchpadSession>();
        ISettingsService settings = host.Services.GetRequiredService<ISettingsService>();
        await session.LoadAsync();
        session.AddProfile("Work");
        settings.Update(current => current with { MinimizeAfterLaunch = true });

        App.ShutDown(host);

        Assert.True(File.Exists(Path.Combine(_temp.Path, SettingsService.FileName)));
        Assert.Equal(LogLevel.Error, Assert.Single(logger.Entries).Level);
        Assert.Throws<ObjectDisposedException>(() => host.Services.GetRequiredService<ISettingsService>());
    }
}
