# #73 – Check for updates and update from the tray – plan

Ticket: [#73](https://github.com/marcoaoteixeira/InfoPhoenix/issues/73) · Stack: .NET 11, WinForms (`Nameless.InfoPhoenix.Tray`) ·
Split: **BACKEND-ONLY** (one .NET developer; the Web does not change) · UX spec: not needed (one menu item, standard dialogs, texts below) ·
ADR: none (decisions go in `CLAUDE.md`).

"Verified" means tried with a WinForms prototype of another identity (118 MB, packed with `vpk` 1.2.161, installed with `Setup.exe`, a local HTTP server that
imitates GitHub). "Source" means read in the code of Velopack 1.2.161. The prototype did not try the flow in the Tray itself; the local update below did.

**Local update of the Tray** (throwaway clone with another identity, `Setup.exe`, a local HTTP server as the source; real dialogs, `Update.exe` and Web), 12 scenarios, all as expected:
no server; refused; cancelled during the download; cut connection; `backups` as a file; Tray closed and reopened after a failed copy (old version, package not downloaded again);
a file of `current` held (old version back after 17 s, with the failure message); success with the Web running (11 s, same collection and preferences, one new `.bkp`, one entry in the installed programs);
up to date; a delta of 216 KB with the Web stopped (16 s); Windows closing the Tray during the download (no copy, no installation); development run.
It showed that the message after an update said that open pages had stopped also when the Web had been stopped; hence `Update_PagesReopen`, added after the test.

Not tried: the real GitHub releases, an installation from the `.msi`, and the uninstallation through `msiexec` after an update.

## The update, in this order

"Verificar atualizações" runs inside `RunAlone`: the menu is disabled, and an unfinished restore is undone first.

| | Step | If it fails |
|---|---|---|
| 1 | Not installed with the installer → message, end | |
| 2 | **Check** the GitHub releases, 30 s at most. Nothing newer → message, end | Message. Nothing changed. |
| 3 | **Ask**, with both versions | "Cancelar": nothing, no message. |
| 4 | **Download**, with the Web running and a window with progress and "Cancelar" | Message; no message when cancelled. The Web was not touched. |
| 5 | Stop the Web | Killed, as in a backup |
| 6 | **Copy the database** to `backups`; skipped when there is no database | Message. The Web starts again if it was running. |
| 7 | **Start `Update.exe`**, which waits for the Tray to end | Message. The Web starts again if it was running. |
| 8 | `Close()`: icon removed, log written, process ended | |
| 9 | `Update.exe` replaces `current` and starts the Tray with `--updated <version>` | It starts the **old** Tray with the same arguments. |
| 10 | The Tray starts the Web, says if the update worked, and opens the page | |

Steps 8 to 10 took 3 s in the prototype (verified).

## What Velopack does

| Question | Answer |
|---|---|
| Which call | `WaitExitThenApplyUpdates`: it starts `Update.exe`, which waits for our process to end, so the Tray closes by its normal path and the mutex is free: no "already running" (verified). After 60 s it goes on and kills what runs in the folder (source), so it is called only after the copy. `ApplyUpdatesAndRestart` calls `Environment.Exit`: `Main` would not end, and the log would not be closed. |
| `IsInstalled` | `false` when run from `bin` (verified). Installed: it needs `Update.exe` above the folder and `sq.version` in it. Verified with `Setup.exe`; the `.msi` has both files (verified in the file). |
| `SetAutoApplyOnStartup(false)` | Needed. Without it, a downloaded package is installed on the next start (verified). With it, starting the Tray by its `.exe`, by the shortcut and by `Update.exe start` leaves the package alone (verified). No other path installs it: `start` never does, and only the Tray runs `apply` (source). |
| Downloaded, not installed | The package stays, and the next "Verificar atualizações" does not download it again (verified: only the list of releases was requested). A newer release is then downloaded instead. |
| Errors of the check | No network: `HttpRequestException` in 0.1 to 4 s. Rate limit: the same, with status 403. No answer: Velopack waits 30 **minutes** (source) and the check has no cancellation, so `WaitAsync(30 s)` gives `TimeoutException` (all verified, with 6 s). |
| Rate limit | One request of the 60 per hour for each check, two when it fails; the files do not count (source). |
| Release without files | Ignored: the answer is "up to date" (verified). The workflow publishes only after uploading every file. |
| Errors of the download | Cut connection: `HttpIOException`. Wrong checksum: `ChecksumFailedException`. The incomplete file is deleted (verified). |
| Stalled download | It waits with no limit (source); "Cancelar" ends it at once (verified). |
| Cancel | At most 40 ms while downloading. With a delta, `Update.exe` rebuilds the package for some seconds and does not stop: the window closes at once, and the operation ended 2 s later (verified). |
| Size | From an `.msi` installation, the first update is the full package (81 MB), then deltas (about 0.2 MB). A failed or cancelled download deletes the local package, so the next one is full again (verified). Accepted. |
| `Update.exe` cannot replace the files | With a file held by another program, it tried for 10 s, kept the old version and started it with our arguments (verified). A damaged package is deleted, and the old version starts (verified); the next check downloads again. |
| `OnRestarted` | **Not a proof of success**: it also runs after a failed update, in the old version (verified). So the Tray compares versions. |
| Environment variables | The new Tray inherits them, `InfoPhoenix__DataDirectory` included (verified with other variables). |

## Decisions

| Topic | Decision | Alternative (rejected) |
|---|---|---|
| How the new Tray knows | `--updated <version>` from the old Tray, compared with the installed version. Equal → it worked; different → it did not. | `OnRestarted`: true in both cases. A file with the version: one more file to clean. |
| Web after an update | It always starts, before the message, through the existing `RestartWebAsync`: the message is about a Web that already runs in the new version, and says so if it does not start. The page opens after the message, as after a restore. | Only when it was running: one more argument between versions. |
| Progress and cancel | A `TaskDialog` with a progress bar and "Cancelar". Standard Windows look, Esc and X also cancel, about 20 lines. The interface stayed responsive (verified: longest pause 0.16 s, while the window opens). | Balloon and icon text, as in the backup: nowhere to cancel. A form of our own. |
| Feedback during the check | None: it takes about 1 s (1.1 s on the real releases, verified). In the worst case, the menu is disabled for 30 s. | A window for something that usually ends at once. |
| Icon text | Changes only at step 5. `OpenWeb` compares it: changed before, a page that was opening would be lost. | – |
| Window of `Update.exe` | `silent: true`. Its texts follow the language of Windows, not our resources, and it would be there for 3 s. The question and the balloon already say that InfoPhoenix closes and comes back. | `silent: false`. |
| Package already there and no internet | The message of no internet. | Offering to install it: a second path for a rare case. |
| Tests | `IUpdater`, a thin seam as `IDesktop`, with a fake. | A real `UpdateManager` with a fake source and locator: tests of Velopack. |
| Another source, for tests by hand | **No production code.** A temporary edit in a throwaway clone (below), which needs one anyway for the package id and the mutex. | An environment variable: it would let anything that sets it choose what is installed. |

## API

```csharp
// Updates/IUpdater.cs – a seam, so tests need no installation and no network
internal interface IUpdater {
    string? InstalledVersion { get; }        // null: not installed with the installer
    Task<string?> CheckAsync();              // the newer version, or null
    Task DownloadAsync(IProgress<int> progress, CancellationToken cancellationToken);
    void InstallAfterExit();                 // the Tray must end within 60 seconds
}

// Updates/Updater.cs
internal sealed class Updater : IUpdater {
    // Without a limit of ours, a GitHub that does not answer would hold the menu for 30 minutes.
    private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(30);

    private readonly UpdateManager _manager = new(
        new GithubSource("https://github.com/marcoaoteixeira/InfoPhoenix", accessToken: null, prerelease: false));

    private UpdateInfo? _update;

    public string? InstalledVersion => _manager.CurrentVersion?.ToString();

    public async Task<string?> CheckAsync() {
        _update = await _manager.CheckForUpdatesAsync().WaitAsync(CheckTimeout);

        return _update?.TargetFullRelease.Version.ToString();
    }

    public Task DownloadAsync(IProgress<int> progress, CancellationToken cancellationToken) {
        return _manager.DownloadUpdatesAsync(_update!, progress.Report, cancellationToken);
    }

    public void InstallAfterExit() {
        var release = _update!.TargetFullRelease;
        _manager.WaitExitThenApplyUpdates(release, silent: true, restart: true, ["--updated", release.Version.ToString()]);
    }
}

// IDesktop
// Shows a window with the progress of an operation until it ends. OperationCanceledException when the user cancels.
Task ShowProgress(string text, Func<IProgress<int>, CancellationToken, Task> operation);

// TrayApplicationContext: IUpdater as a new constructor parameter, after IDesktop
public void ReportUpdate(string version);    // from Main, before Application.Run
```

`UpdateManager` throws in its constructor before `VelopackApp...Run()`: create `Updater` where the `Desktop` is created.

`Desktop.ShowProgress`, as in the prototype:

```csharp
using var owner = new Form { TopMost = true };
using var cancellation = new CancellationTokenSource();
var bar = new TaskDialogProgressBar();
var page = new TaskDialogPage {
    Caption = "InfoPhoenix", Heading = text, ProgressBar = bar,
    AllowCancel = true, Buttons = { new TaskDialogButton(Strings.UpdateCancel) }
};
var progress = new Progress<int>(percent => bar.Value = percent);
var task = Task.CompletedTask;

page.Created += async (_, _) => {
    task = Run();                      // Run awaits the operation: one that throws at once must also close the window
    await Task.WhenAny(task);          // its failure is thrown below
    page.BoundDialog?.Close();
};

TaskDialog.ShowDialog(owner, page);

if (!task.IsCompleted) {
    cancellation.Cancel();
}

await task;
// Velopack can finish the package after the cancellation, without an exception.
cancellation.Token.ThrowIfCancellationRequested();

return;

async Task Run() {
    await operation(progress, cancellation.Token);
}
```

Tried with the `Desktop.cs` of the Tray in a throwaway program: the window closes when the operation ends or fails at once, also when it throws synchronously; a report of progress after it is closed does nothing.

`Main(string[] args)`:

```csharp
// A downloaded update is only installed by the Tray, after the copy of the database.
VelopackApp.Build().SetAutoApplyOnStartup(false).Run();
...
// Contract with the Tray of the previous version. Also given when the update failed and the old version came back.
if (args is ["--updated", var version]) {
    context.ReportUpdate(version);
}
```

`TrayApplicationContext`:

- Take the step "save the database in `backups`" out of `RestoreDatabaseAsync` (`File.Exists`, `CreateDirectory`, `Create`, log), and use it in both. The tests of the restore must pass unchanged.
- `UpdateAsync`: the table above. `OperationCanceledException` of the download → log, return `null`.
- After the download: `if (!_notifyIcon.Visible) { return null; }`. Windows is closing the Tray, and an update must not start then.
- One `try` around steps 6 and 7 is not enough: they have different messages.
- After `InstallAfterExit()`: `Close()`, return `null`. The Web is already stopped, so the Tray ends at once.
- `ReportUpdate`: `RunAlone`, with `RestartWebAsync(wasRunning: true, text, icon, "update", Strings.UpdatePagesReopen)`. The text shows `InstalledVersion`, never the argument.

**Log**, one line each: check started; up to date, or versions installed and found; refused; download started, finished, cancelled; database saved to {Path}; installing {Version}; updated to {Version}, or
"the update to {Version} was not installed". Failures with the exception. The details of `Update.exe` are in `%LOCALAPPDATA%\velopack\velopack_Nameless.InfoPhoenix.log`, which Velopack writes by itself: name it in the log of the last failure.

**Closing**: the menu is disabled, so "Fechar" cannot be clicked during a download; the user cancels first. When Windows closes the Tray, the window closes and the process ends (verified with `ExitThread` during the
download). An incomplete file is deleted by the next download.

## Texts (`Strings.resx` of the Tray)

| Key | Text |
|---|---|
| `Tray_Update` | Verificar atualizações |
| `Update_NotAvailable` | As atualizações só funcionam no InfoPhoenix instalado pelo instalador. |
| `Update_UpToDate` | O InfoPhoenix está atualizado.⏎⏎Versão instalada: {0} |
| `Update_CheckFailed` | Não foi possível verificar se há uma nova versão. Nada foi alterado.⏎⏎Verifique a conexão com a internet e tente de novo mais tarde. Os detalhes estão em "Ver logs da aplicação", "Tray". |
| `Update_Confirm` | Há uma nova versão do InfoPhoenix.⏎⏎Versão instalada: {0}⏎Nova versão: {1}⏎⏎Atualizar agora? O InfoPhoenix fechará por alguns instantes e abrirá de novo sozinho. Se houver uma indexação em andamento, ela será interrompida.⏎⏎Antes de atualizar, uma cópia do banco de dados será salva na pasta "backups". |
| `Update_Downloading` | Baixando a versão {0} |
| `Update_Cancel` | Cancelar |
| `Update_DownloadFailed` | Não foi possível baixar a atualização. Nada foi alterado.⏎⏎Verifique a conexão com a internet e se há espaço livre, e tente de novo. Os detalhes estão em "Ver logs da aplicação", "Tray". |
| `Update_InProgress` (balloon) | Atualizando o InfoPhoenix. Ele fechará por alguns instantes. Uma mensagem avisará quando terminar. |
| `Update_InProgressIcon` | InfoPhoenix – atualizando |
| `Update_NotSaved` | O InfoPhoenix não foi atualizado, porque não foi possível salvar antes uma cópia do banco de dados na pasta "backups". Nada foi alterado.⏎⏎Verifique se há espaço livre. Os detalhes estão em "Ver logs da aplicação", "Tray". |
| `Update_Failed` | Não foi possível instalar a atualização. O InfoPhoenix continua na versão {0}, com os mesmos dados.⏎⏎Tente de novo mais tarde. Os detalhes estão em "Ver logs da aplicação", "Tray". |
| `Update_Succeeded` | O InfoPhoenix foi atualizado para a versão {0}. |
| `Update_PagesReopen` | Uma nova página será aberta ao fechar esta mensagem. Se havia páginas do InfoPhoenix abertas, feche-as: elas pararam de funcionar. |

⏎ is a line break. `Update_Failed` is used in steps 7 and 10. `Update_CheckFailed` is the failure text given to `RunAlone`, so the check needs no `try` of its own; every later step has one. `RestartWebAsync` adds `Backup_PagesReopen` or `Backup_WebNotRestarted`; in step 10 it adds `Update_PagesReopen` instead of `Backup_PagesReopen`, because the new Tray does not know whether any page was open.
Icons: Information; Error for a failure. `Update_Confirm` uses `IDesktop.Confirm`, where "Cancelar" is the default button.

Menu: Abrir InfoPhoenix · ─ · Ver logs da aplicação · **Verificar atualizações** · ─ · Fazer backup do banco de dados · Restaurar banco de dados · ─ · Fechar.

## Developer tasks (build order)

1. **Velopack**: `SetAutoApplyOnStartup(false)`, `IUpdater`, `Updater`. (AC: development, never installed without the copy)
2. **Window**: `IDesktop.ShowProgress`, `Desktop`, `FakeDesktop`. (AC: progress and cancel)
3. **Menu and flow**: the shared step of the copy, `UpdateAsync`, `ReportUpdate`, `Main`, texts. (the other AC)
4. **Documents**: `CLAUDE.md`, decision "Updates": the Tray never installs a package without the copy (`SetAutoApplyOnStartup(false)`), and `--updated <version>` is a contract between versions that must stay.
   `README.md`: Velopack is also for the updates.

## Test strategy

`TrayApplicationContextTests.Update.cs`, with a `FakeUpdater` (results as functions, list of calls), `FakeDesktop` and `FakeWeb`. `FakeDesktop.ShowProgress` runs the operation, or cancels it.

| AC | Test |
|---|---|
| Newer release, no newer release, no internet, not installed | The message, and the Web in the same process. Also with the Web stopped, and it stays stopped. |
| Told before starting | The text of `Confirm` has both versions. Refused: no download. |
| Download fails or is cancelled | Same Web process, no file in `backups`, no `InstallAfterExit`. |
| Database cannot be copied (a file named `backups`) | No `InstallAfterExit`; the Web runs again only if it was running. |
| Order | When `InstallAfterExit` is called, the Web is stopped and the `.bkp` exists. Then the thread exits and the icon is hidden. Without a database: no copy, and it installs. |
| `InstallAfterExit` throws | The message, the Web runs again, the Tray stays. |
| Nothing else during the update | `TryEverything` of the backup, in `Confirm`, during the download and in the message. |
| A page that is opening | "Abrir InfoPhoenix", then a check that finds nothing: the page opens. |
| Windows closes the Tray during the download | The download then ends well: no copy and no `InstallAfterExit`. |
| Result | `ReportUpdate` with the installed version and with another one; the Web starts, one message, the page opens after it. A Web that does not start: the message says so. |
| Unfinished restore | A `.previous` left by a kill: undone before the check. |

`Updater`, `ShowProgress` and `SetAutoApplyOnStartup` have no unit test; the local update covers them.

### A real update on this machine, without the real identity

In a throwaway clone outside the repository. **Never with `packId` `Nameless.InfoPhoenix` or title `InfoPhoenix`, and never the `.msi`.**

1. Edit: in `pack.ps1`, `--packId Nameless.IPUpdate --packTitle IPUpdate`, remove `--msi` with its two options and everything about the `.msi` after `vpk pack`; in `Program.cs`, the name of the mutex; in `Updater.cs`,
   `new UpdateManager(@"<clone>\artifacts\releases")`, a folder.
2. `./build/pack.ps1 -Version 0.1.0`. Keep a copy of its `Setup.exe`. Then `-Version 0.2.0`.
3. In a console with `$env:InfoPhoenix__DataDirectory = "<temp folder>"`: `<Setup of 0.1.0> --silent --installto <temp folder 2>`, then start `<temp folder 2>\current\Nameless.InfoPhoenix.Tray.exe` **from this console**: the
   shortcuts would use the real data.
4. Create a collection, update, and check: message, "Configurações" shows 0.2.0, same collection, one `.bkp`.
5. Repeat with: `backups` as a file; a program that holds a file of `current` open; the Tray closed after a failed copy and opened again (still the old version).
6. `<temp folder 2>\Update.exe --uninstall --silent`. It deletes that folder, its shortcuts and its entry in the installed programs (source).

A folder is copied at once, so progress and cancel need a slow source: `python -m http.server` with a limited speed, or the real release in the VM.

### After the merge, by the owner, in the VM

| Check | Expected |
|---|---|
| Install the first version with this feature from the `.msi`, publish another, update with the Web open and with it closed. | Same collections, themes and documents. One new `.bkp`. Tray and Web in the new version. |
| Cancel at the middle of the download; disconnect the network during it and before the check. | Nothing changes. |
| Installed programs after the update | One entry, with the new version: Velopack detects the `.msi` installation and updates that entry (source). |
| Uninstall after the update | It works through `msiexec`: applications and shortcuts are gone, `data`, `logs` and `backups` stay. **Not verified.** Copy `%LOCALAPPDATA%\InfoPhoenix` before. |

## Security

- The address is fixed in the code and uses HTTPS. Each downloaded file is checked against the SHA-256 of the release (verified); a package rebuilt from a delta is not checked again as a whole (source). Both come from GitHub and nothing is signed: whoever can publish a release controls what is installed. Protect the account and the tags.
- No token in the application. The only data sent is the version of Velopack (`User-Agent`).
- `--updated` is the only new input. Anyone can start the Tray with it; it only shows a message with the installed version and opens the page. The value goes to the log, not to the message.
- The updater runs as the user, in a folder of the user, without elevation.

## Risks

- **0.1.0 has no "Verificar atualizações"**: the version with it must be installed by hand. Uninstall 0.1.0 first (the data stays), because of velopack#1004.
- **The new version does not start the Web** (30 s limit, or a migration that fails): the message says so. The way back is by hand: previous installer and the `.bkp`.
- **`Update.exe` stops in the middle of the exchange** (power cut between two renames): `current` can be missing, and nothing starts. The data is in another folder. Installing again corrects it.
- **The user starts the Tray by hand in those 3 s**: it can be closed by `Update.exe`, or the new one says that it is already running. Accepted.
- An antivirus that holds a file ends as `Update_Failed`; trying again does not download again.
- Each update leaves one more `.bkp` in `backups`, as each restore does.
- When Velopack is updated, check again: `SetAutoApplyOnStartup`, and the arguments that the old version receives after a failure.
