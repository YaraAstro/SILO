# Copy only the runtime files needed for the Phase 1 checks. Do not transfer .lnk files.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root = Split-Path $PSScriptRoot
$destination = Join-Path $PSScriptRoot 'artifacts'
[void](New-Item -ItemType Directory -Path $destination -Force)
$zip = Join-Path $destination 'SILO-Phase1-0.1.0-r2.zip'
$files = @('LICENSE', 'docs/phase-1.md', 'tests/Study.ps1')
foreach ($folder in 'artifacts/shell/Release/net10.0-windows','tests/Phase1/bin/Release/net10.0-windows') {
    $files += "$folder/Silo.Windows.dll", "$folder/Silo.Contracts.dll"
    $apps = if ($folder.StartsWith('tests/')) { 'Phase1' } else { 'Silo.Desktop', 'Silo.Agent' }
    foreach ($app in $apps) {
        foreach ($suffix in 'exe','dll','deps.json','runtimeconfig.json') {
            $files += "$folder/$app.$suffix"
        }
    }
}
foreach ($file in $files) {
    if (!(Test-Path -LiteralPath (Join-Path $root $file) -PathType Leaf)) {
        throw "Missing $file. Build Silo.slnx in Release first."
    }
}
$archive = [IO.Compression.ZipFile]::Open($zip, [IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($file in $files) {
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, (Join-Path $root $file), $file)
    }
} finally {
    $archive.Dispose()
}
Write-Output "$($files.Count) files, SHA-256 $((Get-FileHash -LiteralPath $zip).Hash)"
