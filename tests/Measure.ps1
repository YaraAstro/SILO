param([ValidateRange(1,100)][int]$Runs = 1, [switch]$TwoLogicalProcessors, [switch]$DemoParent)
$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot 'Phase0/bin/Release/net10.0-windows/Phase0.exe'
foreach ($i in 1..$Runs) {
    $info = [Diagnostics.ProcessStartInfo]::new($exe, '--probe')
    if ($DemoParent) { $info.Arguments += ' --demo-parent' }
    $info.UseShellExecute = $false
    $info.RedirectStandardOutput = $true
    # Windows inherits processor affinity at creation. Restore the harness immediately.
    $hostProcess = [Diagnostics.Process]::GetCurrentProcess()
    $original = $hostProcess.ProcessorAffinity
    try {
        if ($TwoLogicalProcessors) {
            if (($original.ToInt64() -band 3) -ne 3) { throw 'Logical processors 0 and 1 unavailable' }
            $hostProcess.ProcessorAffinity = [IntPtr]3
        }
        $timer = [Diagnostics.Stopwatch]::StartNew()
        $p = [Diagnostics.Process]::Start($info)
    } finally {
        if ($TwoLogicalProcessors) { $hostProcess.ProcessorAffinity = $original }
        $hostProcess.Dispose()
    }
    try {
        $line = $p.StandardOutput.ReadLineAsync()
        if (!$line.Wait(15000) -or $line.Result -notlike 'READY SQLite=*') { throw 'Render or storage failed' }
        $launch = $timer.ElapsedMilliseconds
        if (!$line.Result.EndsWith("demo=$($DemoParent.IsPresent)")) { throw 'Unexpected demo state' }
        Start-Sleep -Milliseconds 500
        $p.Refresh()
        $mask = $p.ProcessorAffinity.ToInt64()
        if ($TwoLogicalProcessors -and $mask -ne 3) { throw 'Child CPU affinity was not inherited' }
        $memory = [math]::Round($p.PrivateMemorySize64 / 1MB, 2)
        $cpu = [math]::Round($p.TotalProcessorTime.TotalMilliseconds)
        $timer.Restart()
        if (!$p.CloseMainWindow() -or !$p.WaitForExit(5000) -or $p.ExitCode -ne 0) { throw 'Close failed' }
        $close = $timer.ElapsedMilliseconds
        "Run $i $($line.Result) launchMs=$launch closeMs=$close privateMiB=$memory cpuMs=$cpu affinity=$mask exit=0"
    } finally {
        if (!$p.HasExited) { $p.Kill() }
        $p.Dispose()
    }
}
