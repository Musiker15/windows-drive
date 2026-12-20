using Proton.Drive.Update.Updates;

namespace Proton.Drive.Update.Tests.Updates;

public sealed class NotifyingAppUpdateTests : IDisposable
{
    private readonly string _installerPath = Path.GetTempFileName();
    private readonly IAppUpdate _update = Substitute.For<IAppUpdate>();

    public NotifyingAppUpdateTests()
    {
        // A state in which the official client would download the release and install it on the next start
        _update.FilePath.Returns(_installerPath);
        _update.GetLatestAsync(default, default).ReturnsForAnyArgs(_update);
        _update.GetCachedLatest(default, default).ReturnsForAnyArgs(_update);
        _update.ValidateAsync().Returns(_update);
        _update.DownloadAsync().Returns(_update);
    }

    [Theory]
    [InlineData(true, AppUpdateStatus.Ready)]
    [InlineData(false, AppUpdateStatus.UpToDate)]
    public async Task StartCheckingForUpdate_ReportsReleaseWithoutDownloadingIt(bool releaseIsAvailable, AppUpdateStatus expectedStatus)
    {
        _update.IsAvailable.Returns(releaseIsAvailable);

        var status = await CheckForUpdateAsync();

        status.Should().Be(expectedStatus);
        await _update.DidNotReceive().DownloadAsync();
        _update.DidNotReceiveWithAnyArgs().StartUpdating(default);
    }

    [Fact]
    public async Task TryInstallDownloadedUpdate_DoesNotInstall_EvenIfInstallerIsPresentAndValid()
    {
        _update.IsAvailable.Returns(true);
        _update.IsReady.Returns(true);

        var installationStarted = await CreateSubject().TryInstallDownloadedUpdateAsync();

        installationStarted.Should().BeFalse();
        _update.DidNotReceiveWithAnyArgs().StartUpdating(default);
    }

    public void Dispose()
    {
        File.Delete(_installerPath);
    }

    private NotifyingAppUpdate CreateSubject()
    {
        return new NotifyingAppUpdate(_update);
    }

    private async Task<AppUpdateStatus> CheckForUpdateAsync()
    {
        var completion = new TaskCompletionSource<AppUpdateStatus>(TaskCreationOptions.RunContinuationsAsynchronously);
        var subject = CreateSubject();

        subject.StateChanged += (_, state) =>
        {
            if (state.Status is not (AppUpdateStatus.Checking or AppUpdateStatus.Downloading))
            {
                completion.TrySetResult(state.Status);
            }
        };

        subject.StartCheckingForUpdate(earlyAccess: false, manual: true);

        return await completion.Task.WaitAsync(TimeSpan.FromSeconds(10));
    }
}
