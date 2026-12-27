# #120 – Show InfoPhoenix as the sender of the notifications – plan

Ticket: [#120](https://github.com/marcoaoteixeira/InfoPhoenix/issues/120) · Follow-up of [#71](71-release-workflow.md) and [#73](73-tray-updates.md) ·
Split: **BACKEND-ONLY** (`build/pack.ps1` and the Tray) · UX spec: not needed (the ticket has the texts) · ADR: none.

## `build/pack.ps1`

Add `--aumid InfoPhoenix` to `vpk pack`, after `--packTitle InfoPhoenix`, and this above the command, with the comment about the package id:

```powershell
# --aumid: Windows shows this id as the sender of the notifications, so it is the plain name, not "Company.Product".
```

- `vpk` 1.2.161 accepts the option, which its help does not show, and writes `<shortcutAumid>InfoPhoenix</shortcutAumid>` in the package (tried, without installing it).
- **Not `SetAppUserModelId("InfoPhoenix")` in `Program.cs`**: it changes only the process. An update would still write `velopack.Nameless.InfoPhoenix` in the
  shortcuts, and Microsoft asks for the same id in the process and in the shortcuts. The option gives one id to both.
- **The form of the id**: Microsoft documents `CompanyName.ProductName`, at most 128 characters and no spaces. Windows does not enforce the first part: a plain
  name worked in the tests of the ticket. The cost is that another application with the id `InfoPhoenix` would be taken for this one.
- **Shortcuts**: those of the `.msi` have no id until the first update, as today; until then the sender is the id of the process. After an update the shortcuts have the same id,
  and Windows shows the name and the icon of the Start menu shortcut, which is also `InfoPhoenix`. Velopack also corrects the ones pinned to the taskbar.

## Tray

| File | Change |
|---|---|
| `Resources/Strings.resx`, `Strings.cs` (written by hand) | `Update_Title` = "Atualização do InfoPhoenix"; `UpdateTitle`. |
| `IDesktop.cs`, `Desktop.cs` | `void Notify(NotifyIcon icon, string title, string text, ToolTipIcon kind);` `Desktop` gives `title` to `ShowBalloonTip`. |
| `TrayApplicationContext.cs` | `private void Notify(string text, ToolTipIcon icon, string title = "InfoPhoenix")`. Only the update gives a title: `Notify(Strings.UpdateInProgress, ToolTipIcon.Info, Strings.UpdateTitle)`. The other five calls do not change. |

## Tests

No new test. `FakeDesktop.Balloons` also records the title, `(string Title, string Text, ToolTipIcon Kind)`, and the five assertions that compare it say which one:

- "Atualização do InfoPhoenix": the update (`TrayApplicationContextTests.Update.cs`).
- "InfoPhoenix": backup, "could not open" and log not found (`TrayApplicationContextTests.cs`), and restore (`.Restore.cs`).

"Could not open the log file" has no test of its notification today; it uses the same default title.

## Documents

Nothing to change in `CLAUDE.md`, in the plans of #71, #73 and #119, or in `docs/tutorial`: none of them names the sender or the title, and no image shows a notification.

## Check in an installed application

With the real `pack.ps1` in a clone, two versions, and a test identity: package id, title, **`--aumid`**, data folder, mutex and update source. The id must not be
`InfoPhoenix`: Windows keeps the notification settings by id. "Do not disturb" must be off. Sender and title are read through UI Automation.

| # | Check | Expected |
|---|---|---|
| 1 | `sq.version` inside both packages. | `shortcutAumid` is the test id. |
| 2 | Install the `.msi` 0.1.0 and make a backup. | Sender: the test id. Title: "InfoPhoenix". |
| 3 | Update to 0.2.0 from the tray. | Same sender. Title: "Atualização do InfoPhoenix". |
| 4 | In 0.2.0, make a backup. | Title: "InfoPhoenix". Both shortcuts now have the test id, and the notification still has an icon. The Start menu shortcut has the id, so Windows may show its name (the test title) as the sender: the test id and the test title are both right, `velopack.<package id>` is wrong. |
| 5 | Uninstall. | Nothing left but the data. Delete the test data and `HKCU\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings\<test id>`. |

In 3 the notification can be gone in a moment, because the Tray closes: start the reading before clicking "OK", and use a large database, whose copy takes some seconds.

## Result of the check

- Done on Windows 11 with the real `pack.ps1` and a test identity, from 0.1.0 to 0.2.0; both packages had the id in `shortcutAumid`.
- Before the update the sender was the id and the title "InfoPhoenix"; the update notification had the title "Atualização do InfoPhoenix", with no icon beside the sender.
- After the update both shortcuts had the id; the sender was the name of the Start menu shortcut, with the application's icon.
- Uninstalling removed the application, the shortcuts and the entry, and kept data, logs and backups.
- Not tried: an installation whose shortcuts already have the old id `velopack.Nameless.InfoPhoenix`.

## Risks

- Settled (check 4): after an update Windows takes the sender's name and icon from the Start menu shortcut. In the real package its name and the id are both `InfoPhoenix`.
- The first update to this version still shows the old sender and title, and notification settings of the old sender are not kept (ticket).
