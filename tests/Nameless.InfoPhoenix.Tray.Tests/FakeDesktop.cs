namespace Nameless.InfoPhoenix.Tray;

/// <summary>
///     Records what the Tray asks of the desktop; nothing is shown or started.
/// </summary>
internal sealed class FakeDesktop : IDesktop {
    public Func<string, string?> ChooseFolderResult { get; set; } = _ => null;

    public Func<string?> ChooseFileResult { get; set; } = () => null;

    public Func<string, bool> ConfirmResult { get; set; } = _ => false;

    public List<(string Title, string Filter, string InitialFolder)> FileRequests { get; } = [];

    public Action OnShowMessage { get; set; } = () => { };

    public List<(string Title, string InitialFolder)> FolderRequests { get; } = [];

    /// <summary>
    ///     The user cancels the progress window: the operation gets a token that is already cancelled.
    /// </summary>
    public bool CancelDownload { get; set; }

    public List<string> Progresses { get; } = [];

    public List<(string Text, MessageBoxIcon Icon)> Messages { get; } = [];

    public List<string> Opened { get; } = [];

    public List<(string Title, string Text, ToolTipIcon Kind)> Balloons { get; } = [];

    public string? ChooseFolder(string title, string initialFolder) {
        FolderRequests.Add((title, initialFolder));

        return ChooseFolderResult(initialFolder);
    }

    public string? ChooseFile(string title, string filter, string initialFolder) {
        FileRequests.Add((title, filter, initialFolder));

        return ChooseFileResult();
    }

    public bool Confirm(string text) {
        return ConfirmResult(text.ReplaceLineEndings("\n"));
    }

    public void ShowMessage(string text, MessageBoxIcon icon) {
        // The resx keeps the line breaks of the checkout.
        Messages.Add((text.ReplaceLineEndings("\n"), icon));
        OnShowMessage();
    }

    public async Task ShowProgress(string text, Func<IProgress<int>, CancellationToken, Task> operation) {
        Progresses.Add(text);
        var token = new CancellationToken(CancelDownload);

        await operation(new Progress<int>(), token);
        token.ThrowIfCancellationRequested();
    }

    public void Notify(NotifyIcon icon, string title, string text, ToolTipIcon kind) {
        Balloons.Add((title, text, kind));
    }

    public void Open(string target) {
        Opened.Add(target);
    }
}
