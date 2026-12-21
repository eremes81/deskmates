param([switch]$Test)
# Builds dist\DeskMates.exe (pictures and texts embedded) and dist\DeskMates-Setup-0.3.5.exe (installer carrying the app).
# Needs only the C# compiler that ships with Windows (.NET Framework 4.x).
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) { throw 'Windows .NET Framework 4.x C# compiler was not found.' }
$root = $PSScriptRoot
$dist = Join-Path $root 'dist'
New-Item -ItemType Directory -Force -Path $dist | Out-Null
$icon = Join-Path $root 'assets\app.ico'
if (-not (Test-Path -LiteralPath $icon)) { & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $root 'tools\make_icon.ps1') }
$manifest = Join-Path $root 'installer\app.manifest'
$common = @('/nologo', '/warnaserror+', '/target:winexe', '/optimize+', '/utf8output', '/codepage:65001', '/platform:anycpu', "/win32icon:$icon", "/win32manifest:$manifest")

$app = Join-Path $dist 'DeskMates.exe'
$sources = Get-ChildItem -LiteralPath (Join-Path $root 'src') -Filter '*.cs' | ForEach-Object FullName
& $compiler @common "/out:$app" `
    "/resource:$(Join-Path $root 'assets\forest.png'),DeskMates.assets.forest.png" `
    "/resource:$(Join-Path $root 'assets\characters.png'),DeskMates.assets.characters.png" `
    "/resource:$(Join-Path $root 'assets\strings.json'),DeskMates.strings.json" `
    "/lib:$(Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\WPF')" /r:UIAutomationClient.dll /r:UIAutomationTypes.dll /r:WindowsBase.dll `
    /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll /r:System.Management.dll $sources
if ($LASTEXITCODE -ne 0) { throw 'App compilation failed.' }
Write-Output "Built $app"

$setup = Join-Path $dist 'DeskMates-Setup-0.3.5.exe'
& $compiler @common "/out:$setup" "/resource:$app,DeskMates.exe" "/resource:$(Join-Path $root 'assets\strings.json'),DeskMates.strings.json" `
    /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll `
    (Join-Path $root 'installer\Setup.cs') (Join-Path $root 'src\L10n.cs')
if ($LASTEXITCODE -ne 0) { throw 'Installer compilation failed.' }
Write-Output "Built $setup"

if ($Test) {
    $work = Join-Path $root 'test-work'
    New-Item -ItemType Directory -Force -Path $work | Out-Null
    $testFile = Join-Path $work 'test-results.txt'
    $proc = Start-Process -FilePath $app -ArgumentList @('--self-test', ('"' + $testFile + '"')) -WindowStyle Hidden -PassThru -Wait
    Get-Content -LiteralPath $testFile
    if ($proc.ExitCode -ne 0) { throw 'Self tests failed.' }
    $uiFile = Join-Path $work 'ui-test-results.txt'
    $proc = Start-Process -FilePath $app -ArgumentList @('--ui-test', ('"' + $uiFile + '"'), ('"' + (Join-Path $work 'ui') + '"')) -PassThru -Wait
    Get-Content -LiteralPath $uiFile
    if ($proc.ExitCode -ne 0) { throw 'Window tests failed.' }
}
