# #119 – Install the applications inside the data folder – plan

Ticket: [#119](https://github.com/marcoaoteixeira/InfoPhoenix/issues/119) · Follow-up of [#71](71-release-workflow.md) and [#73](73-tray-updates.md) ·
Split: **BACKEND-ONLY** (`build/pack.ps1` and `CLAUDE.md`) · UX spec: not needed · ADR: none (the decision goes in `CLAUDE.md`).

The `.msi` takes its folder from `[LocalAppDataFolder][ApplicationFolderName]`, with the wizard and with `/qn`. Changing this one property to
`InfoPhoenix\app` moves the installation. The plans of #71 and #73 stay as they are: they describe the old folder, and this plan replaces only that.

## What could delete the data now

The uninstall and the upgrade delete `[INSTALLFOLDER]` and `%LOCALAPPDATA%\<RustAppId>`. The first one is now inside the data folder.

| Mistake | What is deleted |
|---|---|
| `RustAppId` stays as Velopack writes it, the title | `%LOCALAPPDATA%\InfoPhoenix`: everything, as before |
| `ApplicationFolderName` is `InfoPhoenix`, without `\app` | The same |
| The condition of `SetQuietDefaultInstallFolder` is not corrected | `<drive>:\InfoPhoenix`, as before |
| `ApplicationFolderName` keeps the package id | Nothing: it only installs in the old folder |

So the three values are read back **whole**. An `UPDATE` that finds no row does not fail; only the reading shows it.

## `build/pack.ps1`

After the `UPDATE` of `RustAppId`:

```powershell
$database.OpenView("UPDATE ``Property`` SET ``Value`` = 'InfoPhoenix\app' WHERE ``Property`` = 'ApplicationFolderName'").Execute()
```

After `Commit()`, one loop replaces the two blocks that read back:

```powershell
# An UPDATE that finds no row does not fail, so the corrections are read back.
foreach ($correction in
    "``Property`` WHERE ``Property`` = 'RustAppId' AND ``Value`` = 'Nameless.InfoPhoenix'",
    "``Property`` WHERE ``Property`` = 'ApplicationFolderName' AND ``Value`` = 'InfoPhoenix\app'",
    "``InstallExecuteSequence`` WHERE ``Action`` = 'SetQuietDefaultInstallFolder' AND ``Condition`` = 'NOT VELOPACK_INSTALLDIR AND (Installed OR UILevel<5)'") {
    $view = $database.OpenView("SELECT * FROM $correction")
    $view.Execute()
    if (-not $view.Fetch()) { throw "The .msi was not corrected: $correction" }
}
```

The `catch` stays, without `$row`. Tried on copies of a test `.msi`: it accepts the right values, and it fails and leaves no `.msi` with `InfoPhoenix` alone and
with each of the three `UPDATE`s finding no row.

Comments to correct:

- Above `$msi`: the `.msi` installs in `%LOCALAPPDATA%\<package id>`, and the script changes it to a folder inside the data folder. It must be a subfolder, because the uninstall deletes all of it.
- `--packId`: "Never `InfoPhoenix`: the uninstall also deletes `%LOCALAPPDATA%\<package id>`, and that would be the data folder."

## `CLAUDE.md`

- **Install layout**: the tree of the ticket, with `app\`. An update keeps the folder of the installation: 0.2.1 or older moves to `app` only with the new `.msi`.
- **Package id**: the same rule and reason. It is no longer the installation folder, but the uninstall still deletes `%LOCALAPPDATA%\<package id>`.
- **The `.msi` is only made by `pack.ps1`**: it also sets the folder, always a subfolder of the data folder; "corrects both" becomes the three values.

## Nothing else changes

- The Tray finds the Web next to itself, and both take the data folder from `%LOCALAPPDATA%`, not from their own folder. They use only `data`, `logs` and `backups`, by name.
- Velopack takes its folder from where `Update.exe` and `current` are, so `packages` is in `app` too. It removes old `app-*` folders of Squirrel, but only **inside** its folder: `app` has no hyphen and is not inside it (source).
- `release.yml`: the update packages do not have the folder in them.

## Checks

With a throwaway identity, whose data folder is **in the code**: the last page of the wizard starts the Tray without our environment variables. Installation, update and uninstallation with `/qn` were already
tried in the investigation.

| # | Check | Expected |
|---|---|---|
| 1 | `pack.ps1` in a throwaway clone, four times, without `artifacts/releases`: as it is; `ApplicationFolderName` misspelled in the `UPDATE`; the value `InfoPhoenix`; `RustAppId` misspelled. | The first has an `.msi` with the three values. The others fail, name the correction, and leave no `.msi`. |
| 2 | Wizard: Welcome > Next > Install > Finish, with the box ticked. | Installed in `<title>\app`, nothing in `<drive>:\<title>` or in `%LOCALAPPDATA%\<package id>`. The Tray and the Web run from `app\current`, and both shortcuts point to `app`. |
| 3 | `.msi` with the old folder 0.1.0, update from the tray to 0.2.0, then the **new `.msi` 0.2.0**: the same version, as the user will do. | Old folder gone, data kept, one entry with 0.2.0. `app\current` has every file of `artifacts/app` that the package has: Windows Installer can skip files that it finds in the same version. The Web opens. |
| 4 | Then uninstall it. | No folder `app`, no shortcuts, no entry `MSI:<package id>` in `HKCU\...\Uninstall`: this is where velopack#1004 would show. |
| 5 | A collection with real documents, indexed. Uninstall with the Web open, then install again. | The files of `data\index` are the same after the uninstall. After the installation, the same search has the same results without indexing again. |

velopack#1004 is **not expected** in 3 and 4. The entry stays when it has a value that the `.msi` did not write (read in the correction, velopack#1012), and the update from the tray only changes `DisplayVersion`, which the `.msi`
writes. If it does show, the applications and the data are not affected: record it, and tell the user to uninstall the old version before running the new `.msi`.

## Result of the checks

Done on Windows with the real `build/pack.ps1` of the branch and a test identity.

- **1**: `pack.ps1` ran twice in clones, with the three values right. The failures were run on the part of the script after `vpk`, not on the whole script: each left no `.msi`.
- **2**: the wizard installed in `app`, the Tray ran from `app\current`, and both shortcuts pointed to `app`. A `/qn` uninstallation kept data and backups.
- **3**: after the update from the tray (still the old folder), the new `.msi` removed the old folder and left one entry at `app`, with every file of the package. The same search had the same result. Data, logs and backups were compared by size and time.
- **4**: after an update from the tray, the uninstallation left no `app`, shortcuts or entry: velopack#1004 did not show. Index and backups had the same hashes.
- **5**: installing again over the kept data gave the same search result without indexing again.
- A newer `.msi` over `app`, with InfoPhoenix open and `/qn`, stayed in `app` with one entry, and the index and backups had the same hashes.
- With InfoPhoenix open, the wizard shows the "Files in Use" page of Windows Installer. Closing the applications worked; the option that needs a restart was not tried.

## Risks

- Anything that the user puts in `app` is deleted by the uninstall, as it was in the old folder.
- A shortcut pinned to the taskbar still points to the old folder after the new `.msi`: pin it again.
- When Velopack is updated, check the three values again. velopack#1012 corrects `RustAppId`, not the folder.
