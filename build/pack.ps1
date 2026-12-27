# Publishes the Tray and the Web and packs them into the installer: ./build/pack.ps1 -Version 1.2.3
# Everything goes to artifacts/. The files for the release are in artifacts/releases.
param([Parameter(Mandatory)] [string] $Version)

$ErrorActionPreference = 'Stop'
Set-Location "$PSScriptRoot/.."

# Windows PowerShell does not stop when a program fails.
function Assert-Success { if ($LASTEXITCODE -ne 0) { throw "The last command failed with exit code $LASTEXITCODE." } }

Remove-Item artifacts/app, artifacts/tray -Recurse -Force -ErrorAction Ignore

dotnet tool restore
Assert-Success
dotnet publish src/Nameless.InfoPhoenix.Web -c Release "-p:Version=$Version" -o artifacts/app
Assert-Success
dotnet publish src/Nameless.InfoPhoenix.Tray -c Release -r win-x64 --self-contained "-p:Version=$Version" -o artifacts/tray
Assert-Success

# One folder and one copy of .NET. The Tray wins: its System.Drawing.dll and others are the complete ones.
foreach ($file in Get-ChildItem artifacts/tray -File) {
    $other = Get-Item "artifacts/app/$($file.Name)" -ErrorAction Ignore
    if ($other -and $file.VersionInfo.FileVersionRaw -lt $other.VersionInfo.FileVersionRaw) {
        throw "$($file.Name) of the Tray is older than the one of the Web."
    }
}
Copy-Item artifacts/tray/* artifacts/app -Recurse -Force

# Velopack 1.2.161 writes the title in "RustAppId", and the .msi deletes %LOCALAPPDATA%\<RustAppId> on uninstall and on
# upgrade: that is the data folder. It also deletes [INSTALLFOLDER], which is only set on installation: on uninstall it
# would be <drive>:\InfoPhoenix, whatever is in it. The shortcuts would show "[MsiDesktopShortcutDescription]" as their
# description.
# It installs in %LOCALAPPDATA%\<package id>: this changes it to a folder inside the data folder. It must be a
# subfolder, because the uninstall deletes all of it.
# The packing is inside the "try": vpk can fail after it has written the .msi, which then has none of these corrections.
$msi = "$PWD\artifacts\releases\InfoPhoenix-win.msi"
try {
    # Never "InfoPhoenix": the uninstall also deletes %LOCALAPPDATA%\<package id>, and that would be the data folder.
    # --aumid: Windows shows this id as the sender of the notifications, so it is the plain name, not "Company.Product".
    dotnet vpk pack --packId Nameless.InfoPhoenix --packTitle InfoPhoenix --aumid InfoPhoenix --packAuthors 'Marco Teixeira' `
        --packVersion $Version --packDir artifacts/app --mainExe Nameless.InfoPhoenix.Tray.exe --runtime win-x64 `
        --icon resources/icons/application.ico --noPortable `
        --msi --instLocation PerUser --instConclusion resources/installer/conclusion.txt `
        --outputDir artifacts/releases
    Assert-Success
    Move-Item artifacts/releases/Nameless.InfoPhoenix-win.msi $msi -Force

    $installer = New-Object -ComObject WindowsInstaller.Installer
    $database = $installer.OpenDatabase($msi, 1)
    $database.OpenView("UPDATE ``Property`` SET ``Value`` = 'Nameless.InfoPhoenix' WHERE ``Property`` = 'RustAppId'").Execute()
    $database.OpenView("UPDATE ``Property`` SET ``Value`` = 'InfoPhoenix\app' WHERE ``Property`` = 'ApplicationFolderName'").Execute()
    $database.OpenView("UPDATE ``Shortcut`` SET ``Description`` = 'InfoPhoenix'").Execute()
    $database.OpenView("UPDATE ``InstallExecuteSequence`` SET ``Condition`` = 'NOT VELOPACK_INSTALLDIR AND (Installed OR UILevel<5)' WHERE ``Action`` = 'SetQuietDefaultInstallFolder'").Execute()
    $database.Commit()

    # An UPDATE that finds no row does not fail, so the corrections are read back.
    foreach ($correction in
        "``Property`` WHERE ``Property`` = 'RustAppId' AND ``Value`` = 'Nameless.InfoPhoenix'",
        "``Property`` WHERE ``Property`` = 'ApplicationFolderName' AND ``Value`` = 'InfoPhoenix\app'",
        "``InstallExecuteSequence`` WHERE ``Action`` = 'SetQuietDefaultInstallFolder' AND ``Condition`` = 'NOT VELOPACK_INSTALLDIR AND (Installed OR UILevel<5)'") {
        $view = $database.OpenView("SELECT * FROM $correction")
        $view.Execute()
        if (-not $view.Fetch()) { throw "The .msi was not corrected: $correction" }
    }
}
catch {
    # The database is still open: the file cannot be deleted before the COM objects are gone.
    $view = $database = $installer = $null
    [GC]::Collect()
    [GC]::WaitForPendingFinalizers()
    Remove-Item artifacts/releases/*.msi -Force -ErrorAction Continue
    throw
}

# vpk names the files after the package id. The update downloads a package by its "FileName", so both change together.
Get-ChildItem artifacts/releases -Filter "Nameless.InfoPhoenix-$Version-*.nupkg" | Rename-Item -NewName { $_.Name.Replace('Nameless.', '') }
$index = "$PWD\artifacts\releases\releases.win.json"
[IO.File]::WriteAllText($index, [IO.File]::ReadAllText($index).Replace("Nameless.InfoPhoenix-$Version-", "InfoPhoenix-$Version-"))
