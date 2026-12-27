using Nameless.InfoPhoenix.Tray.Updates;

namespace Nameless.InfoPhoenix.Tray;

/// <summary>
///     Stand-in for the updates: no installation and no network. By default, installed and up to date.
/// </summary>
internal sealed class FakeUpdater : IUpdater {
    public string? InstalledVersion { get; set; } = "1.2.0";

    public Func<Task<string?>> CheckResult { get; set; } = () => Task.FromResult<string?>(null);

    public Func<IProgress<int>, CancellationToken, Task> Download { get; set; } = (_, _) => Task.CompletedTask;

    public Action OnInstall { get; set; } = () => { };

    public List<string> Calls { get; } = [];

    public Task<string?> CheckAsync() {
        Calls.Add("check");

        return CheckResult();
    }

    public Task DownloadAsync(IProgress<int> progress, CancellationToken cancellationToken) {
        Calls.Add("download");

        return Download(progress, cancellationToken);
    }

    public void InstallAfterExit() {
        Calls.Add("install");
        OnInstall();
    }
}
