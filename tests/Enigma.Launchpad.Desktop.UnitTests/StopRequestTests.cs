using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using Enigma.Launchpad.Desktop.UnitTests.Infrastructure;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Enigma.Launchpad.Desktop.UnitTests;

/// <summary>
/// What the application does when its host is asked to stop, as SIGTERM asks it.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class StopRequestTests
{
    private readonly HeadlessAvaloniaFixture _fixture;

    public StopRequestTests(HeadlessAvaloniaFixture fixture) => _fixture = fixture;

    [Fact]
    public void ARequestToStop_ClosesTheApplication_OnTheUiThread()
        => _fixture.RunAsync(async () =>
        {
            using IHost host = Host.CreateEmptyApplicationBuilder(null).Build();
            IHostApplicationLifetime lifetime = (IHostApplicationLifetime)host.Services.GetService(typeof(IHostApplicationLifetime))!;
            TaskCompletionSource<bool> closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
            App.CloseWhenStopping(lifetime, () => closed.SetResult(Dispatcher.UIThread.CheckAccess()));

            await WindowHarness.SettleAsync();
            Assert.False(closed.Task.IsCompleted);

            // A signal comes on a thread of its own.
            new Thread(lifetime.StopApplication).Start();

            Assert.True(await closed.Task.WaitAsync(TimeSpan.FromSeconds(10)));
        });
}
