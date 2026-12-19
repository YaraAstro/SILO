#requires -Version 7.4
param(
    [Parameter(Mandatory)][ValidateSet('Development','CurrentPC','LowSpec','SecondChild')]
    [string]$Role,
    [ValidateRange(1,100)][int]$Runs = 10,
    [switch]$DemoParent
)
$ErrorActionPreference = 'Stop'
if (!$IsWindows) { throw 'Requires Windows' }
Push-Location $PSScriptRoot
try {
    $os = Get-CimInstance Win32_OperatingSystem
    $windows = Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion'
    $arch = [Runtime.InteropServices.RuntimeInformation]::OSArchitecture.ToString()
    $processors = @(Get-CimInstance Win32_Processor)
    $cores = ($processors | Measure-Object NumberOfCores -Sum).Sum
    $ram = (Get-CimInstance Win32_PhysicalMemory | Measure-Object Capacity -Sum).Sum / 1GB
    $drives = @($env:SystemDrive[0], $PSScriptRoot[0]) | Sort-Object -Unique
    $volumes = Get-Volume -DriveLetter $drives | Select-Object DriveLetter,Size,SizeRemaining
    $disks = Get-PhysicalDisk | Select-Object MediaType,Size
    $sdk = dotnet --version
    if ($LASTEXITCODE -or $sdk -notlike '10.*') { throw 'Select a .NET 10 SDK before testing' }
    $msbuild = dotnet msbuild -version -nologo
    dotnet clean Phase0 -c Release -v:q
    if ($LASTEXITCODE) { throw 'Clean failed' }
    dotnet build Phase0 -c Release --no-incremental -v:q
    if ($LASTEXITCODE) { throw 'Build failed' }
    $output = 'Phase0/bin/Release/net10.0-windows'
    $hash = (Get-FileHash "$output/Phase0.dll").Hash
    $samples = @(./Measure.ps1 -Runs $Runs -DemoParent:$DemoParent)
    $launch = @()
    $close = @()
    foreach ($line in $samples) {
        if ($line -notmatch 'launchMs=(\d+) closeMs=(\d+)') { throw 'Incomplete measurement' }
        $launch += [int]$Matches[1]
        $close += [int]$Matches[2]
    }
    if ($samples.Count -ne $Runs) { throw 'Missing samples' }
    function Get-TimingSummary([int[]]$values, [int]$limit) {
        $sorted = @($values | Sort-Object)
        $mid = [int][math]::Floor($sorted.Count / 2)
        $median = ($sorted[$mid] + $sorted[$sorted.Count - 1 - $mid]) / 2
        [ordered]@{ medianMs=$median; worstMs=$sorted[-1]; limitMs=$limit; misses=@($values -gt $limit).Count }
    }
    # Allowlist fields. No machine names, account names, serials, paths or command transcripts.
    $report = [ordered]@{
        measuredAt = (Get-Date -Format o)
        role = $Role
        demoParent = $DemoParent.IsPresent
        os = "$($os.Caption) $($windows.DisplayVersion) $($os.Version).$($windows.UBR) $arch"
        windows11x64 = ($os.Caption -match 'Windows 11\b' -and $arch -eq 'X64')
        cpu = @($processors.Name.Trim())
        cores = $cores
        installedGiB = $ram
        dualCore4GiB = ($cores -eq 2 -and $ram -eq 4)
        disks = @($disks)
        volumes = @($volumes)
        sdk = $sdk
        msbuild = $msbuild
        powershell = $PSVersionTable.PSVersion.ToString()
        dllSHA256 = $hash
        launch = Get-TimingSummary $launch 1999
        close = Get-TimingSummary $close 1000
        samples = $samples
    }
    $name = "Phase0-$Role-$(Get-Date -Format yyyyMMdd-HHmmss).json"
    $null = New-Item -ItemType Directory -Path TestResults -Force
    $report | ConvertTo-Json -Depth 4 | Set-Content "TestResults/$name"
    "Saved TestResults/$name"
    $report | ConvertTo-Json -Depth 4
} finally {
    Pop-Location
}
