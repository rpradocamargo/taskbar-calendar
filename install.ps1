# Installs Better Meeting Notifications for the current user (no admin rights). Use -Uninstall to remove it.
param([switch]$Uninstall, [switch]$RemoveSettings)
$ErrorActionPreference = 'Stop'
$dir = Join-Path $env:LOCALAPPDATA 'Programs\BetterMeetingNotifications'
$exe = Join-Path $dir 'BetterMeetingNotifications.exe'
$lnk = Join-Path ([Environment]::GetFolderPath('Programs')) 'Better Meeting Notifications.lnk'
$run = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

if (Test-Path -LiteralPath $exe) {
    & $exe --quit | Out-Null
    for ($i = 0; $i -lt 50 -and (Get-Process BetterMeetingNotifications -ErrorAction SilentlyContinue | Where-Object Path -eq $exe); $i++) { Start-Sleep -Milliseconds 100 }
}

if ($Uninstall) {
    Remove-ItemProperty $run -Name BetterMeetingNotifications -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $lnk, $exe -ErrorAction SilentlyContinue
    if ((Test-Path -LiteralPath $dir) -and -not (Get-ChildItem -LiteralPath $dir -Force)) { Remove-Item -LiteralPath $dir }
    if ($RemoveSettings) {
        'settings.json', 'settings.bad.json', 'log.txt' | ForEach-Object { Remove-Item -LiteralPath (Join-Path $env:APPDATA "BetterMeetingNotifications\$_") -ErrorAction SilentlyContinue }
    }
    'Better Meeting Notifications was removed.'
    return
}

New-Item -ItemType Directory -Force $dir | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'dist\BetterMeetingNotifications.exe') -Destination $exe -Force
$s = (New-Object -ComObject WScript.Shell).CreateShortcut($lnk)
$s.TargetPath = $exe
$s.Description = 'Shows your next meeting on the taskbar'
$s.Save()
Set-ItemProperty $run -Name BetterMeetingNotifications -Value "`"$exe`""
Start-Process -FilePath $exe
"Installed to $exe"
