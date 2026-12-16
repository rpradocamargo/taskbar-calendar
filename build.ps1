# Builds BetterMeetingNotifications.exe with the C# compiler that ships inside Windows. Nothing to download.
param([switch]$Test)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$out = Join-Path $root 'dist'
New-Item -ItemType Directory -Force $out | Out-Null
$refs = 'System.dll', 'System.Core.dll', 'System.Xml.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll', 'System.Security.dll', 'System.Web.Extensions.dll' | ForEach-Object { "/r:$_" }
$wpf = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\WPF'
$refs += 'PresentationCore.dll', 'PresentationFramework.dll', 'WindowsBase.dll', 'WindowsFormsIntegration.dll', 'UIAutomationProvider.dll', 'UIAutomationTypes.dll' | ForEach-Object { "/r:$wpf\$_" }
$refs += '/r:System.Xaml.dll'
# The windows are plain XAML, embedded as they are and loaded when first opened.
$refs += Get-ChildItem (Join-Path $root 'ui') -File | ForEach-Object { "/resource:$($_.FullName),$($_.Name)" }
$refs += "/resource:$root\icon.ico,icon.ico"
# The app's registration at Google (client ID and secret, one per line). Without it everything works except "Connect Google".
$client = Join-Path $root 'google-client.txt'
if (Test-Path $client) { $refs += "/resource:$client,google-client.txt" } else { Write-Warning 'google-client.txt not found: "Connect Google" will not work in this build.' }
$src = Get-ChildItem (Join-Path $root 'src') -Filter *.cs | ForEach-Object FullName

if ($Test) {
    # Tests use the same sources; only the entry point differs.
    $exe = Join-Path ([IO.Path]::GetTempPath()) "BetterMeetingNotifications.Tests.$PID.exe"
    & $csc /nologo /utf8output /codepage:65001 /optimize+ /warn:4 "/out:$exe" /main:BetterMeetingNotifications.Tests @refs @src (Join-Path $root 'tests\Tests.cs')
    if ($LASTEXITCODE) { throw 'Test build failed' }
    try { & $exe @args; $code = $LASTEXITCODE } finally { Remove-Item $exe -ErrorAction SilentlyContinue }
    exit $code
}

& $csc /nologo /utf8output /codepage:65001 /target:winexe /optimize+ /warn:4 /platform:x64 /highentropyva+ `
    "/out:$out\BetterMeetingNotifications.exe" "/win32manifest:$root\app.manifest" "/win32icon:$root\icon.ico" /main:BetterMeetingNotifications.Program @refs @src
if ($LASTEXITCODE) { throw 'Build failed' }
Get-Item "$out\BetterMeetingNotifications.exe" | Select-Object Name, Length
