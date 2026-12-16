# Installs Taskbar Calendar for the current user (no admin rights). Use -Uninstall to remove it.
param([switch]$Uninstall, [switch]$RemoveSettings)
$ErrorActionPreference = 'Stop'
$dir = Join-Path $env:LOCALAPPDATA 'Programs\TaskbarCalendar'
$exe = Join-Path $dir 'TaskbarCalendar.exe'
$lnk = Join-Path ([Environment]::GetFolderPath('Programs')) 'Taskbar Calendar.lnk'
$run = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

if (Test-Path -LiteralPath $exe) {
    & $exe --quit | Out-Null
    for ($i = 0; $i -lt 50 -and (Get-Process TaskbarCalendar -ErrorAction SilentlyContinue | Where-Object Path -eq $exe); $i++) { Start-Sleep -Milliseconds 100 }
}

# Up to 1.1.1 the app was called Better Meeting Notifications: removes that copy. The app itself takes over its settings.
$oldDir = Join-Path $env:LOCALAPPDATA 'Programs\BetterMeetingNotifications'
$oldExe = Join-Path $oldDir 'BetterMeetingNotifications.exe'
if (Test-Path -LiteralPath $oldExe) {
    & $oldExe --quit | Out-Null
    for ($i = 0; $i -lt 50 -and (Get-Process BetterMeetingNotifications -ErrorAction SilentlyContinue | Where-Object Path -eq $oldExe); $i++) { Start-Sleep -Milliseconds 100 }
    Remove-Item -LiteralPath $oldExe
    if (-not (Get-ChildItem -LiteralPath $oldDir -Force)) { Remove-Item -LiteralPath $oldDir }
}
Remove-Item -LiteralPath (Join-Path ([Environment]::GetFolderPath('Programs')) 'Better Meeting Notifications.lnk') -ErrorAction SilentlyContinue
Remove-ItemProperty $run -Name BetterMeetingNotifications -ErrorAction SilentlyContinue

if ($Uninstall) {
    Remove-ItemProperty $run -Name TaskbarCalendar -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $lnk, $exe -ErrorAction SilentlyContinue
    if ((Test-Path -LiteralPath $dir) -and -not (Get-ChildItem -LiteralPath $dir -Force)) { Remove-Item -LiteralPath $dir }
    if ($RemoveSettings) {
        'settings.json', 'settings.bad.json', 'log.txt' | ForEach-Object { Remove-Item -LiteralPath (Join-Path $env:APPDATA "TaskbarCalendar\$_") -ErrorAction SilentlyContinue }
    }
    'Taskbar Calendar was removed.'
    return
}

New-Item -ItemType Directory -Force $dir | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'dist\TaskbarCalendar.exe') -Destination $exe -Force
$s = (New-Object -ComObject WScript.Shell).CreateShortcut($lnk)
$s.TargetPath = $exe
$s.Description = 'Shows your next Google Calendar meeting on the taskbar'
$s.Save()
Set-ItemProperty $run -Name TaskbarCalendar -Value "`"$exe`""
Start-Process -FilePath $exe
"Installed to $exe"
