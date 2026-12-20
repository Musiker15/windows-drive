using Proton.Drive.Shared.Threading;

namespace Proton.Drive.Update.Updates;

/// <summary>
/// Checks for a new release and notifies about the state change.
/// </summary>
/// <remarks>
/// The release feed belongs to the official client. This fork only reports a new release, it neither downloads
/// nor installs it, because that would replace the fork with the official client.
/// </remarks>
internal class NotifyingAppUpdate : INotifyingAppUpdate
{
    private readonly CoalescingAction _checkForUpdate;

    private IAppUpdate _update;
    private AppUpdateStatus _status;
    private bool _earlyAccess;
    private bool _manual;
    private volatile bool _requestedEarlyAccess;
    private volatile bool _requestedManual;

    public NotifyingAppUpdate(IAppUpdate update)
    {
        _update = update;

        _checkForUpdate = new CoalescingAction(SafeCheckForUpdate);
    }

    public event EventHandler<IAppUpdateState>? StateChanged;

    public void StartCheckingForUpdate(bool earlyAccess, bool manual)
    {
        if (_checkForUpdate.Running)
        {
            if (_requestedEarlyAccess == earlyAccess && _requestedManual == manual)
            {
                return;
            }

            _checkForUpdate.Cancel();
        }

        _requestedEarlyAccess = earlyAccess;
        _requestedManual = manual;
        _checkForUpdate.Run();
    }

    public void StartUpdating(bool auto)
    {
        _update.StartUpdating(auto);

        // The state change to Updating triggers the app to exit.
        // State is changed to Updating only if update has been successfully started (not raised an exception).
        OnStateChanged(AppUpdateStatus.Updating);
    }

    public Task<bool> TryInstallDownloadedUpdateAsync()
    {
        return Task.FromResult(false);
    }

    private async Task SafeCheckForUpdate(CancellationToken cancellationToken)
    {
        try
        {
            await UnsafeCheckForUpdate(cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            HandleCancellation();
        }
        catch (AppUpdateException)
        {
            HandleFailure();
        }
    }

    private async Task UnsafeCheckForUpdate(CancellationToken cancellationToken)
    {
        _earlyAccess = _requestedEarlyAccess;
        _manual = _requestedManual;
        _status = AppUpdateStatus.Checking;

        HandleSuccess(await _update.GetLatestAsync(_earlyAccess, _manual).ConfigureAwait(false), cancellationToken);

        _status = _update.IsAvailable ? AppUpdateStatus.Ready : AppUpdateStatus.UpToDate;
        OnStateChanged();
    }

    private void HandleSuccess(IAppUpdate update, CancellationToken cancellationToken)
    {
        _update = update;
        cancellationToken.ThrowIfCancellationRequested();

        OnStateChanged();
    }

    private void HandleCancellation()
    {
        _status = AppUpdateStatus.UpToDate;
        OnStateChanged();
    }

    private void HandleFailure()
    {
        switch (_status)
        {
            case AppUpdateStatus.Checking:
                _status = AppUpdateStatus.CheckFailed;
                break;
            case AppUpdateStatus.Downloading:
                _status = AppUpdateStatus.DownloadFailed;
                break;
            default:
                _status = AppUpdateStatus.UpToDate;
                break;
        }

        OnStateChanged();
    }

    private void OnStateChanged()
    {
        OnStateChanged(_status);
    }

    private void OnStateChanged(AppUpdateStatus status)
    {
        var eventArgs = new AppUpdateState(_update, status);
        StateChanged?.Invoke(this, eventArgs);
    }
}
