namespace Nameless.InfoPhoenix.Tray.Updates;

/// <summary>
///     Updates of the installed application. A seam, so tests need no installation and no network.
/// </summary>
internal interface IUpdater {
    /// <summary>
    ///     The installed version; <c>null</c> when InfoPhoenix was not installed with the installer.
    /// </summary>
    string? InstalledVersion { get; }

    /// <summary>
    ///     Looks for a newer version; <c>null</c> when there is none.
    /// </summary>
    Task<string?> CheckAsync();

    /// <summary>
    ///     Downloads the version found by the last <see cref="CheckAsync" />.
    /// </summary>
    Task DownloadAsync(IProgress<int> progress, CancellationToken cancellationToken);

    /// <summary>
    ///     Installs the downloaded version once the Tray has ended, which must happen within 60 seconds.
    /// </summary>
    void InstallAfterExit();
}
