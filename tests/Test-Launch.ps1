#requires -Version 7.4
param([ValidateRange(1,50)][int]$Pairs = 20)
$ErrorActionPreference = 'Stop'
$samples = foreach ($i in 1..(2 * $Pairs)) {
    $demo = $i % 2 -eq 0
    $line = & "$PSScriptRoot/Measure.ps1" -DemoParent:$demo
    $data = ConvertFrom-StringData (($line -replace '^Run \d+ READY ', '') -replace ' ', "`n")
    foreach ($field in 'storageMs','wpfMs','launchMs','closeMs','privateMiB','cpuMs','exit') {
        if (!$data.ContainsKey($field)) { throw "Missing measurement $field" }
    }
    [pscustomobject]@{
        run=$i
        demo=$demo
        storageMs=[int]$data.storageMs
        wpfMs=[int]$data.wpfMs
        launchMs=[int]$data.launchMs
        closeMs=[int]$data.closeMs
        privateMiB=$data.privateMiB
        cpuMs=[int]$data.cpuMs
        exit=[int]$data.exit
    }
}
$null = New-Item -ItemType Directory -Force -Path "$PSScriptRoot/TestResults"
$name = "Launch-$(Get-Date -Format yyyyMMdd-HHmmss).csv"
$samples | Export-Csv "$PSScriptRoot/TestResults/$name" -NoTypeInformation
"Saved TestResults/$name"
$samples | Format-Table
if ($samples.Count -ne (2 * $Pairs) -or ($samples | Where-Object {
    $_.launchMs -ge 2000 -or $_.closeMs -gt 1000 -or $_.exit -ne 0
})) { throw 'Launch or close target missed. Check all samples.' }
