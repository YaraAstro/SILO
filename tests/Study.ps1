param([ValidateSet('Test','Enable','Disable')][string]$Mode = 'Test')
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot)
$bin = Join-Path $PWD 'artifacts/shell/Release/net10.0-windows'
$shell = New-Object -ComObject WScript.Shell

function Set-StudyShortcut([string]$Folder, [string]$Name, [string]$App) {
    $path = Join-Path $Folder "SILO Study $Name.lnk"
    $target = Join-Path $bin "Silo.$App.exe"
    $link = $shell.CreateShortcut($path)
    if ((Test-Path -LiteralPath $path) -and
        ($link.TargetPath -ne $target -or $link.Arguments -ne '--study')) {
        throw "Refusing to modify an unrelated $Name shortcut."
    }
    if ($Mode -eq 'Disable') {
        if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path }
        return
    }
    if (!(Test-Path -LiteralPath $target)) { throw 'Build Silo.slnx in Release first.' }
    $link.TargetPath = $target
    $link.Arguments = '--study'
    $link.Save()
}

if ($Mode -eq 'Test') {
    Set-StudyShortcut $bin Dashboard Desktop
    Set-StudyShortcut $bin Startup Agent
    $runner = Join-Path $PSScriptRoot 'Phase1/bin/Release/net10.0-windows/Phase1.exe'
    if (!(Test-Path -LiteralPath $runner -PathType Leaf)) { throw 'Build Silo.slnx in Release first.' }
    & $runner
    exit $LASTEXITCODE
}
Set-StudyShortcut ([Environment]::GetFolderPath('DesktopDirectory')) Dashboard Desktop
Set-StudyShortcut ([Environment]::GetFolderPath('Startup')) Startup Agent
