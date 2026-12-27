# #124 – Name the release files InfoPhoenix – plan

Ticket: [#124](https://github.com/marcoaoteixeira/InfoPhoenix/issues/124) · Follow-up of [#71](71-release-workflow.md) ·
Split: **BACKEND-ONLY** (`build/pack.ps1` and one line in `CLAUDE.md`) · UX spec: not needed · ADR: none.

## `build/pack.ps1`

**The `.msi`** gets its new name right after `vpk`, before the corrections. The database of the `.msi` stays open after them, and an open file cannot be renamed (tried).

```powershell
$msi = "$PWD\artifacts\releases\InfoPhoenix-win.msi"
```

```powershell
    Assert-Success # of vpk pack
    Move-Item artifacts/releases/Nameless.InfoPhoenix-win.msi $msi -Force
```

`-Force` replaces the `.msi` of a previous run. In the `catch`, the `if (Test-Path $msi)` line becomes this one, for a failure before or after the new name:

```powershell
    Remove-Item artifacts/releases/*.msi -Force -ErrorAction Continue
```

**The packages**, at the end of the script, after the `catch`:

```powershell
# vpk names the files after the package id. The update downloads a package by its "FileName", so both change together.
Get-ChildItem artifacts/releases -Filter "Nameless.InfoPhoenix-$Version-*.nupkg" | Rename-Item -NewName { $_.Name.Replace('Nameless.', '') }
$index = "$PWD\artifacts\releases\releases.win.json"
[IO.File]::WriteAllText($index, [IO.File]::ReadAllText($index).Replace("Nameless.InfoPhoenix-$Version-", "InfoPhoenix-$Version-"))
```

- **Text, not `ConvertFrom-Json`**: only `FileName` has the id followed by the version, so `PackageId` does not change. Nothing else in the file is written again.
- **Not `Set-Content -Encoding utf8`**: in Windows PowerShell it adds a BOM. Velopack removes it when it reads from GitHub, but `WriteAllText` adds none.
- **The previous release** is in the json too, with the name of its file: `vpk` makes the list from the files in the folder. It is not touched, so the list stays right.
- `RELEASES`, `assets.win.json` and `Setup.exe` keep the old names: they are not uploaded, and the first two are written again by each `vpk pack`.

## `CLAUDE.md`

In "Releases": `build/pack.ps1` names the files `InfoPhoenix-*`, and `FileName` in `releases.win.json` must be the name of the package: with another one, the update fails.

`release.yml`, `README.md` and `docs/tutorial` do not change: they do not name the files.

## Velopack 1.2.161 and the names

- **`vpk`** reads id, version and channel inside the packages. From the name it takes only `-delta` or `-full`, which stay.
- **The Tray** downloads by `FileName`, keeps that name in `app\packages`, and cleans the other packages by path and version. It gives `Update.exe` the path of the package.
- **`Update.exe`** looks for `*-full.nupkg` only when it gets no path.

Tried with a small package of another identity, without installing it, from 0.1.0 (old names) to 0.2.0 and 0.3.0 (new names), the last two with these lines in Windows PowerShell 5.1:

- both deltas were created, and `vpk` still refuses a version that exists under the new name;
- `UpdateManager`, with an imitation of GitHub, updated old to new and new to new with the delta, old to new with two deltas, and without a local package with the full one. Only the new package stayed;
- with the old names in the json, the download failed: "Could not find asset".

Not tried: `vpk download github` from a release with the new names (it uses `FileName` too), and applying the package and restarting. The check below covers the second.

## Check

In a throwaway clone with a test identity: package id, title, `--aumid`, folder and file names in `pack.ps1`, mutex, data folder **in the code**, and `artifacts/releases` as the update source.

| # | Check | Expected |
|---|---|---|
| 1 | Pack 0.1.0 with the `pack.ps1` of `main`; keep its `Setup.exe`. Put an old file with the new name of the `.msi` in `artifacts/releases`. Pack 0.2.0 with the one of the branch. | `.msi`, full and delta of 0.2.0 with the new names; the old file replaced; the package of 0.1.0 with its old name. The `.msi` has the three corrections. |
| 2 | `releases.win.json` | Each `FileName` is a file of the folder, with its SHA-256. No BOM. |
| 3 | Install the `Setup.exe` 0.1.0 with `--silent --installto <temp folder>`, then update from the tray. It leaves a local package, so this first update uses the delta; the `.msi` does not. | The log of Velopack: the delta was applied, without falling back to the full package. The Tray restarts in 0.2.0, with only the new package in `packages`. |
| 4 | Misspell a property in the read-back and pack 0.3.0. After 3: it leaves packages with the old names in the update source. | Fails, and leaves no `.msi`. |
| 5 | Uninstall. | Nothing left but the test data; delete it. |

## Risk

A new version of Velopack may write other names. When it is updated, repeat checks 1 and 2.

## Result of the check

2026-12-27, real `build/pack.ps1` with a test identity: 0.1.0 packed with the script of `main`, 0.2.0 with the one of the branch. All five checks passed.

- A dummy `.msi` with the new name was replaced, the 0.1.0 package stayed as it was, and each `FileName` matched its file, hash and size.
- The installed 0.1.0 updated from the tray to 0.2.0 with the delta only, and only the new package stayed in `packages`.
- With a wrong correction, the whole script failed and left no `.msi`. Its packages keep the old names, as expected.

Not tried: an update from the real GitHub releases (the source was a local HTTP server), and `vpk download github` of a release with the new names.
