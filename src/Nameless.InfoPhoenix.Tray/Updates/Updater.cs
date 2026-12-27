using Velopack;
using Velopack.Sources;

namespace Nameless.InfoPhoenix.Tray.Updates;

/// <inheritdoc />
internal sealed class Updater : IUpdater {
    // Without a limit of ours, a GitHub that does not answer would hold the menu for 30 minutes.
    private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(30);

    private readonly UpdateManager _manager = new(
        new GithubSource("https://github.com/marcoaoteixeira/InfoPhoenix", accessToken: null, prerelease: false));

    private UpdateInfo? _update;

    /// <inheritdoc />
    public string? InstalledVersion => _manager.CurrentVersion?.ToString();

    /// <inheritdoc />
    public async Task<string?> CheckAsync() {
        _update = await _manager.CheckForUpdatesAsync().WaitAsync(CheckTimeout);

        return _update?.TargetFullRelease.Version.ToString();
    }

    /// <inheritdoc />
    public Task DownloadAsync(IProgress<int> progress, CancellationToken cancellationToken) {
        return _manager.DownloadUpdatesAsync(_update!, progress.Report, cancellationToken);
    }

    /// <inheritdoc />
    public void InstallAfterExit() {
        var release = _update!.TargetFullRelease;
        // The arguments are a contract with the Tray of the new version: see Program.UpdatedVersion.
        _manager.WaitExitThenApplyUpdates(release, silent: true, restart: true,
                                          ["--updated", release.Version.ToString()]);
    }
}
