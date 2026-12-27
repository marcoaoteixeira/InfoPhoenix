using System.Globalization;
using System.Reflection;
using Microsoft.Win32;
using Nameless.InfoPhoenix.Tray.Web;

namespace Nameless.InfoPhoenix.Tray;

// "Verificar atualizações", with a fake updater and a fake Web that cannot be asked to stop.
public sealed partial class TrayApplicationContextTests {
    private const string NotAvailableText = "As atualizações só funcionam no InfoPhoenix instalado pelo instalador.";

    private const string UpToDateText = "O InfoPhoenix está atualizado.\n\nVersão instalada: 1.2.0";

    private const string CheckFailedText =
        "Não foi possível verificar se há uma nova versão. Nada foi alterado.\n\nVerifique a conexão com a internet e " +
        "tente de novo mais tarde. Os detalhes estão em \"Ver logs da aplicação\", \"Tray\".";

    private const string UpdateConfirmText =
        "Há uma nova versão do InfoPhoenix.\n\nVersão instalada: 1.2.0\nNova versão: 1.3.0\n\nAtualizar agora? O " +
        "InfoPhoenix fechará por alguns instantes e abrirá de novo sozinho. Se houver uma indexação em andamento, ela " +
        "será interrompida.\n\nAntes de atualizar, uma cópia do banco de dados será salva na pasta \"backups\".";

    private const string DownloadFailedText =
        "Não foi possível baixar a atualização. Nada foi alterado.\n\nVerifique a conexão com a internet e se há " +
        "espaço livre, e tente de novo. Os detalhes estão em \"Ver logs da aplicação\", \"Tray\".";

    private const string UpdateNotSavedText =
        "O InfoPhoenix não foi atualizado, porque não foi possível salvar antes uma cópia do banco de dados na pasta " +
        "\"backups\". Nada foi alterado.\n\nVerifique se há espaço livre. Os detalhes estão em \"Ver logs da " +
        "aplicação\", \"Tray\".";

    private const string UpdateFailedText =
        "Não foi possível instalar a atualização. O InfoPhoenix continua na versão 1.2.0, com os mesmos dados.\n\n" +
        "Tente de novo mais tarde. Os detalhes estão em \"Ver logs da aplicação\", \"Tray\".";

    private const string UpdateSucceededText = "O InfoPhoenix foi atualizado para a versão 1.2.0.";

    private const string UpdatePagesReopenText =
        "\n\nUma nova página será aberta ao fechar esta mensagem. Se havia páginas do InfoPhoenix abertas, feche-as: " +
        "elas pararam de funcionar.";

    private readonly FakeUpdater _updater = new();

    [Theory]
    [InlineData("not installed", true)]
    [InlineData("not installed", false)]
    [InlineData("up to date", true)]
    [InlineData("up to date", false)]
    [InlineData("no internet", true)]
    [InlineData("no internet", false)]
    public void Update_WhenThereIsNothingToInstall_ThenSaysSoAndChangesNothing(string situation, bool wasRunning) {
        // arrange
        CreateDatabase();
        using var fake = new FakeWeb(NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        var webProcess = wasRunning ? StartWeb(context) : (WebProcess)Field("_webProcess").GetValue(context)!;
        var process = wasRunning ? ProcessOf(webProcess) : null;
        var (text, icon, log, calls) = situation switch {
            "not installed" => (NotAvailableText, MessageBoxIcon.Information, "Updates are not available",
                                Array.Empty<string>()),
            "up to date" => (UpToDateText, MessageBoxIcon.Information, "InfoPhoenix is up to date.", ["check"]),
            _ => (CheckFailedText, MessageBoxIcon.Error, "[ERR] Could not check for updates.", ["check"])
        };

        if (situation == "not installed") {
            _updater.InstalledVersion = null;
        }
        else if (situation == "no internet") {
            _updater.CheckResult = () => Task.FromException<string?>(new HttpRequestException("No network."));
        }

        // act
        Update(context);

        // assert
        Assert.Equal([(text, icon)], _desktop.Messages);
        Assert.Equal(calls, _updater.Calls);
        Assert.Equal(wasRunning, webProcess.IsRunning);
        Assert.Same(process, wasRunning ? ProcessOf(webProcess) : null);
        Assert.Equal(wasRunning ? 1 : 0, fake.Starts);
        Assert.False(Directory.Exists(_paths.BackupsDirectory));
        Assert.Contains(log, ReadTrayLog(), StringComparison.Ordinal);

        if (situation == "no internet") {
            Assert.Contains("HttpRequestException: No network.", ReadTrayLog(), StringComparison.Ordinal);
        }

        AssertIdle(context);
    }

    [Fact]
    public void Update_WhenTheUserRefuses_ThenNothingIsDownloaded() {
        // arrange
        CreateDatabase();
        using var fake = new FakeWeb(NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        var webProcess = StartWeb(context);
        var process = ProcessOf(webProcess);
        OfferNewVersion();
        var question = "";
        _desktop.ConfirmResult = text => {
            question = text;

            return false;
        };

        // act
        Update(context);

        // assert
        Assert.Equal(UpdateConfirmText, question);
        Assert.Equal(["check"], _updater.Calls);
        Assert.Empty(_desktop.Progresses);
        Assert.Empty(_desktop.Messages);
        Assert.Empty(_desktop.Balloons);
        Assert.Same(process, ProcessOf(webProcess));
        Assert.False(Directory.Exists(_paths.BackupsDirectory));
        Assert.Contains("The update was refused.", ReadTrayLog(), StringComparison.Ordinal);
        AssertIdle(context);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Update_WhenTheDownloadFailsOrIsCancelled_ThenNothingChanges(bool cancelled) {
        // arrange
        CreateDatabase();
        using var fake = new FakeWeb(NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        var webProcess = StartWeb(context);
        var process = ProcessOf(webProcess);
        OfferNewVersion();
        _desktop.CancelDownload = cancelled;

        if (!cancelled) {
            _updater.Download = (_, _) => Task.FromException(new HttpIOException(HttpRequestError.ResponseEnded, "Cut."));
        }

        // act
        Update(context);

        // assert
        Assert.Equal(cancelled ? [] : [(DownloadFailedText, MessageBoxIcon.Error)], _desktop.Messages);
        Assert.Equal(["check", "download"], _updater.Calls);
        Assert.Same(process, ProcessOf(webProcess));
        Assert.True(webProcess.IsRunning);
        Assert.False(Directory.Exists(_paths.BackupsDirectory));
        Assert.Empty(_desktop.Balloons);
        Assert.Contains(cancelled ? "The download of the update was cancelled." : "[ERR] Could not download the update.",
                        ReadTrayLog(), StringComparison.Ordinal);

        if (!cancelled) {
            Assert.Contains("HttpIOException: Cut.", ReadTrayLog(), StringComparison.Ordinal);
        }

        AssertIdle(context);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void Update_WhenDownloaded_ThenInstallsWithTheWebStoppedAndTheDatabaseSaved(bool hasDatabase,
                                                                                     bool wasRunning) {
        // arrange
        if (hasDatabase) {
            CreateDatabase();
        }

        using var fake = new FakeWeb(NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        var webProcess = wasRunning ? StartWeb(context) : (WebProcess)Field("_webProcess").GetValue(context)!;
        var exited = false;
        context.ThreadExit += (_, _) => exited = true;
        OfferNewVersion();
        var running = true;
        string[] copies = [];
        _updater.OnInstall = () => {
            running = webProcess.IsRunning;
            copies = Directory.Exists(_paths.BackupsDirectory)
                ? Directory.GetFiles(_paths.BackupsDirectory, "*.bkp")
                : [];
        };

        // act
        Click(context, "Verificar atualizações");
        PumpUntil(() => exited);

        // assert
        Assert.Equal(["check", "download", "install"], _updater.Calls);
        Assert.False(running);
        Assert.Equal(hasDatabase ? 1 : 0, copies.Length);
        Assert.False(NotifyIconOf(context).Visible);
        Assert.Empty(_desktop.Messages);
        Assert.Empty(_desktop.Opened);
        Assert.Equal(["Baixando a versão 1.3.0"], _desktop.Progresses);
        Assert.Equal([("Atualização do InfoPhoenix", "Atualizando o InfoPhoenix. Ele fechará por alguns instantes. Uma mensagem avisará quando terminar.",
                       ToolTipIcon.Info)], _desktop.Balloons);
        var log = ReadTrayLog();
        Assert.Contains("Checking for updates.", log, StringComparison.Ordinal);
        Assert.Contains("Installed version 1.2.0; found version 1.3.0.", log, StringComparison.Ordinal);
        Assert.Contains("Downloading the version 1.3.0.", log, StringComparison.Ordinal);
        Assert.Contains("Version 1.3.0 downloaded.", log, StringComparison.Ordinal);
        Assert.All(copies, copy => Assert.Contains($"Database saved to {copy} before the update.", log,
                                                   StringComparison.Ordinal));
        Assert.Contains("Installing the version 1.3.0.", log, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Update_WhenTheDatabaseCannotBeSaved_ThenNothingIsInstalled(bool wasRunning) {
        // arrange
        CreateDatabase();
        var bytes = File.ReadAllBytes(_paths.DatabasePath);
        using var fake = new FakeWeb(NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        var webProcess = wasRunning ? StartWeb(context) : (WebProcess)Field("_webProcess").GetValue(context)!;
        var exited = false;
        context.ThreadExit += (_, _) => exited = true;
        OfferNewVersion();
        _desktop.ConfirmResult = _ => {
            File.WriteAllText(_paths.BackupsDirectory, "");

            return true;
        };

        // act
        Update(context);

        // assert
        Assert.Equal([(UpdateNotSavedText + (wasRunning ? PagesReopenText : ""), MessageBoxIcon.Error)],
                     _desktop.Messages);
        Assert.Equal(["check", "download"], _updater.Calls);
        Assert.False(exited);
        AssertWebIsBackOnlyIfItWasRunning(fake, webProcess, wasRunning);
        Assert.Equal(bytes, File.ReadAllBytes(_paths.DatabasePath));
        Assert.Contains("[ERR] Could not save the database before the update.", ReadTrayLog(), StringComparison.Ordinal);
        AssertIdle(context);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Update_WhenItCannotBeInstalled_ThenTheTrayStaysInTheInstalledVersion(bool wasRunning) {
        // arrange
        CreateDatabase();
        using var fake = new FakeWeb(NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        var webProcess = wasRunning ? StartWeb(context) : (WebProcess)Field("_webProcess").GetValue(context)!;
        var exited = false;
        context.ThreadExit += (_, _) => exited = true;
        OfferNewVersion();
        _updater.OnInstall = () => throw new InvalidOperationException("No Update.exe.");

        // act
        Update(context);

        // assert
        Assert.Equal([(UpdateFailedText + (wasRunning ? PagesReopenText : ""), MessageBoxIcon.Error)],
                     _desktop.Messages);
        Assert.False(exited);
        Assert.True(NotifyIconOf(context).Visible);
        AssertWebIsBackOnlyIfItWasRunning(fake, webProcess, wasRunning);
        Assert.Contains("[ERR] Could not install the update.", ReadTrayLog(), StringComparison.Ordinal);
        Assert.Contains("No Update.exe.", ReadTrayLog(), StringComparison.Ordinal);
        AssertIdle(context);
    }

    [Fact]
    public void Update_WhileItRuns_ThenNothingElseCanBeDone() {
        // arrange
        CreateDatabase();
        using var fake = new FakeWeb(NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        var webProcess = (WebProcess)Field("_webProcess").GetValue(context)!;
        var exited = false;
        context.ThreadExit += (_, _) => exited = true;
        var download = new TaskCompletionSource();
        OfferNewVersion();
        _updater.Download = (_, _) => download.Task;
        _updater.OnInstall = () => throw new InvalidOperationException("No Update.exe.");
        var enabled = new List<bool>();

        void TryEverything() {
            enabled.Add(NotifyIconOf(context).ContextMenuStrip!.Enabled);
            Click(context, "Abrir InfoPhoenix");
            Click(context, "Verificar atualizações");
            Click(context, "Fazer backup do banco de dados");
            Click(context, "Restaurar banco de dados");
            Click(context, "Fechar");
            DoubleClick(context);
        }

        _desktop.ConfirmResult = _ => {
            TryEverything();

            return true;
        };
        _desktop.OnShowMessage = TryEverything;

        // act: the download is pending when the click returns
        Click(context, "Verificar atualizações");
        TryEverything();
        download.SetResult();
        PumpUntil(() => NotifyIconOf(context).ContextMenuStrip!.Enabled);

        // assert
        Assert.Equal([false, false, false], enabled);
        Assert.Equal(["check", "download", "install"], _updater.Calls);
        Assert.Empty(_desktop.FolderRequests);
        Assert.Empty(_desktop.FileRequests);
        Assert.False(webProcess.IsRunning);
        Assert.Equal(0, fake.Starts);
        Assert.False(exited);
    }

    [Fact]
    public void Update_WhenWindowsClosesTheTrayDuringTheDownload_ThenNothingIsInstalled() {
        // arrange
        CreateDatabase();
        using var fake = new FakeWeb(NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        StartWeb(context);
        var exited = false;
        context.ThreadExit += (_, _) => exited = true;
        var download = new TaskCompletionSource();
        OfferNewVersion();
        _updater.Download = (_, _) => download.Task;
        Click(context, "Verificar atualizações");

        // act
        typeof(TrayApplicationContext).GetMethod("OnSessionEnding", BindingFlags.Instance | BindingFlags.NonPublic)!
                                      .Invoke(context, [context, new SessionEndingEventArgs(SessionEndReasons.Logoff)]);
        PumpUntil(() => exited);
        download.SetResult();
        PumpUntil(() => NotifyIconOf(context).ContextMenuStrip!.Enabled);

        // assert
        Assert.Equal(["check", "download"], _updater.Calls);
        Assert.False(Directory.Exists(_paths.BackupsDirectory));
        Assert.Empty(_desktop.Messages);
    }

    [Fact]
    public void Update_WhileTheWebIsStartingAndThereIsNoNewVersion_ThenItsPageOpens() {
        // arrange
        using var fake = new FakeWeb(SlowStart, NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        var check = new TaskCompletionSource<string?>();
        _updater.CheckResult = () => check.Task;
        Click(context, "Abrir InfoPhoenix");

        // act
        Click(context, "Verificar atualizações");
        PumpUntil(() => _desktop.Opened.Count == 1);
        check.SetResult(null);
        PumpUntil(() => NotifyIconOf(context).ContextMenuStrip!.Enabled);

        // assert
        Assert.Equal([(UpToDateText, MessageBoxIcon.Information)], _desktop.Messages);
    }

    [Fact]
    public void Update_WhileTheWebIsStartingAndTheUpdateStopsIt_ThenOnlyTheNewPageOpens() {
        // arrange
        using var fake = new FakeWeb(SlowStart, NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        OfferNewVersion();
        _updater.OnInstall = () => throw new InvalidOperationException("No Update.exe.");
        Click(context, "Abrir InfoPhoenix");

        // act
        Update(context);

        // assert
        PumpUntil(() => _desktop.Opened.Count > 0); // the page opens after the menu is enabled again
        Assert.Single(_desktop.Opened);
        PumpUntil(() => fake.Starts == 2);
    }

    [Theory]
    [InlineData("1.2.0", UpdateSucceededText, MessageBoxIcon.Information, "InfoPhoenix was updated to 1.2.0.")]
    [InlineData("9.9.9", UpdateFailedText, MessageBoxIcon.Error, "The update to 9.9.9 was not installed.")]
    public void ReportUpdate_ThenStartsTheWebSaysWhatHappenedAndOpensThePage(string version, string text,
                                                                           MessageBoxIcon icon, string log) {
        // arrange
        CreateDatabase();
        using var fake = new FakeWeb(NothingListens, FakeWeb.Wait);
        using var context = CreateContext(fake.ExecutablePath);
        var openedBeforeTheMessage = -1;
        _desktop.OnShowMessage = () => openedBeforeTheMessage = _desktop.Opened.Count;

        // act
        context.ReportUpdate(version);
        PumpUntil(() => _desktop.Opened.Count == 1);

        // assert
        Assert.Equal([(text + UpdatePagesReopenText, icon)], _desktop.Messages);
        Assert.Equal(0, openedBeforeTheMessage);
        PumpUntil(() => fake.Starts == 1);
        Assert.Contains(log, ReadTrayLog(), StringComparison.Ordinal);
        AssertIdle(context);
    }

    [Fact]
    public void ReportUpdate_WhenTheWebCannotStart_ThenTheMessageSaysSo() {
        // arrange
        using var context = CreateContext(Path.Combine(_directory, "missing", "web.exe"));

        // act
        context.ReportUpdate("1.2.0");
        PumpUntil(() => _desktop.Messages.Count > 0 && NotifyIconOf(context).ContextMenuStrip!.Enabled);

        // assert
        Assert.Equal([(UpdateSucceededText + WebNotRestartedText, MessageBoxIcon.Information)], _desktop.Messages);
        Assert.Empty(_desktop.Opened);
        AssertIdle(context);
    }

    private void OfferNewVersion() {
        _updater.CheckResult = () => Task.FromResult<string?>("1.3.0");
        _desktop.ConfirmResult = _ => true;
    }

    private static void Update(TrayApplicationContext context) {
        Click(context, "Verificar atualizações");
        PumpUntil(() => NotifyIconOf(context).ContextMenuStrip!.Enabled);
    }

    private void AssertWebIsBackOnlyIfItWasRunning(FakeWeb fake, WebProcess webProcess, bool wasRunning) {
        Assert.Equal(wasRunning, webProcess.IsRunning);
        PumpUntil(() => fake.Starts == (wasRunning ? 2 : 0));

        // The page opens after the menu is enabled again.
        PumpUntil(() => _desktop.Opened.Count == (wasRunning ? 1 : 0));
    }
}
