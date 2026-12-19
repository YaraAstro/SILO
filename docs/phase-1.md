# Phase 1 · Windows shell

**BLOCKED for full sign-off** · 2026-12-20 · 0.1.0 Release x64 · Codex · Windows development PC · .NET SDK 10.0.401. Phase 0 development PASS and its hardware deferrals remain unchanged.

## Reproduce the automated checks

Use an interactive Windows x64 desktop, .NET 10 SDK with Windows Desktop, Windows PowerShell 5.1 or PowerShell 7 and Windows Script Host. Exit any existing SILO test processes first. From the repository root run

```powershell
dotnet build Silo.slnx -c Release -m:1 -v:q
powershell.exe -NoProfile -File .\tests\Study.ps1 -Mode Test
```

The commands use built-in Windows PowerShell. PowerShell 7 users may substitute `pwsh` for `powershell.exe`. The build produced zero warnings and errors. Test stages two .lnk files under the ignored artifacts/shell/Release/net10.0-windows directory. It leaves the Windows Startup and Desktop folders alone. Run Silo.Desktop.exe without arguments for A1. The fictional Study laptop shortcuts pass `--study` to select My day or start the agent. An unconfigured agent refuses to run. No account, identity enrollment, database, tracking, synchronization, reminders or blocking is implemented. The Windows SID only scopes local permissions and single-instance objects.

## Running the checked binaries on a test PC

The optional local transfer archive is `tests/artifacts/SILO-Phase1-0.1.0-r2.zip`. Extract to a new directory and open PowerShell there. The x64 .NET 10 Desktop Runtime, Windows PowerShell 5.1 or PowerShell 7 and Windows Script Host suffice. Skip the build and run `powershell.exe -NoProfile -File .\tests\Study.ps1 -Mode Test` to use the exact binaries. Leave the directory in place through testing and removal of fixture shortcuts. For the interactive checks below, use the extraction root in place of the checkout. The dashboard is `artifacts/shell/Release/net10.0-windows/Silo.Desktop.exe`.

## Windows PowerShell compatibility

On 2026-12-20 Codex ran the checkout through Windows PowerShell 5.1.26100.10248. The original archive started under 5.1 but failed the synthetic foreground check twice. Revision 2 requests foreground ownership on tray double-click, waits for foreground activation and reports focus state. One intermediate retest still timed out. The subsequent full checkout run passed with 10/10 closes in 345.7–373.2 ms. Keep the interactive desktop unlocked and avoid other input during the test. A foreground failure remains a failed run. To export a fresh archive from the checkout, use `powershell.exe -NoProfile -File .\tests\Export-Study.ps1` with an unused output filename.

## Original automated Windows run

2026-12-20 · Codex · 0.1.0 Release x64 · SDK 10.0.401. The build and Test commands above exited 0. After staging the shortcuts, the tray test can also run independently with `dotnet run --project tests/Phase1 -c Release --no-build -- --menu`. Leave the mouse and keyboard idle during menu automation.

| Cycle | Render ms | Close ms | Remaining agents | Remaining dashboards |
| --- | ---: | ---: | ---: | ---: |
| 1 | 1345 | 354.2 | 1 | 0 |
| 2 | 1285 | 361.1 | 1 | 0 |
| 3 | 1300 | 348.4 | 1 | 0 |
| 4 | 1277 | 352.6 | 1 | 0 |
| 5 | 1341 | 351.1 | 1 | 0 |
| 6 | 1330 | 351.6 | 1 | 0 |
| 7 | 1268 | 361.7 | 1 | 0 |
| 8 | 1268 | 351.6 | 1 | 0 |
| 9 | 1303 | 352.9 | 1 | 0 |
| 10 | 1336 | 352.1 | 1 | 0 |

- The same agent acknowledged cancellation on all ten closes. Welcome rendered in 1320 and 1329 ms before and after the series and closed in 362.6 and 375.5 ms. Both left zero processes. Earlier outliers remain below.
- Four concurrent agent starts left one hidden agent. After deliberate icon removal the simulated TaskbarCreated broadcast restored registration. Four concurrent dashboard starts rendered one My day. Four duplicate starts, the actual shortcut and a simulated tray double-click restored the original foreground window.
- An anonymous Windows thread token received access denied on both live pipes. The distinct allowed SID, network ACL, invalid message and valid status checks below passed again.
- Both open processes accepted a cancelled session query. Following confirmed simulated logoff they exited in 370 ms. Simulated shutdown while a 4.5-second request was pending took 357 ms. Only the fixture windows received messages. Windows stayed signed in and connectivity was unchanged.
- Earlier menu automation timed out on selection and once on the exit prompt. After targeting the menu owner's input queue and using a native owned confirmation dialog, the standalone check, full run and two additional standalone checks passed. The harness invokes the tray right-click callback and operates the resulting real Windows menu. It verified Open SILO from closed and minimized states, foreground focus, disabled Sync now, pause wording, a responsive agent after No and zero agents after Yes. It did not physically click the Explorer icon.

Build identifiers are SHA-256 prefixes of the tested DLLs. Agent `C6B33D2DB1159FCE`, Desktop `2560352B9138DB12`, Windows `7F2F7B78A6023D65`, Contracts `AC174484EF04ADD4`, Phase1 `10037A04BF949142`.

## Earlier automated Windows results

Both initial measurement series exited 0. Each series used the same agent process across its ten cycles. Every close left **one agent and zero desktops**. The clock starts before process creation and stops on receipt of the WPF ContentRendered signal. Close timing spans CloseMainWindow through successful process exit. The harness closes as soon as the agent confirms a pending 4.5-second status delay and checks that cancellation reaches the agent. No network service is involved.

| Cycle | A render ms | A close ms | B render ms | B close ms |
| --- | ---: | ---: | ---: | ---: |
| 1 | 1123 | 366.9 | 1524 | 357.8 |
| 2 | 1589 | 376.2 | 1041 | 353.7 |
| 3 | 2913 | 391.7 | 1087 | 360.9 |
| 4 | 1847 | 363.9 | 993 | 348.3 |
| 5 | 1125 | 364.4 | 1033 | 356.4 |
| 6 | 1517 | 368.4 | 1036 | 369.4 |
| 7 | 1057 | 358.1 | 995 | 348.8 |
| 8 | 1054 | 358.5 | 1067 | 356.7 |
| 9 | 1037 | 365.5 | 1022 | 363.6 |
| 10 | 1066 | 351.2 | 1022 | 352.6 |

20/20 closes met one second. 19/20 configured launches met the proposed two seconds. Cycle 3 of series A missed. An earlier development run also saw a 2790 ms Welcome. Consistent cold launch performance remains unproven. Welcome before and after the cycles rendered in 1295/1088 ms (A) and 1134/976 ms (B), closed in 363.9/361.2 and 354.8/355.2 ms, with zero agents and desktops after each close. These are default-route checks on a development build.

- Four agent starts produced one hidden agent. A staged Startup shortcut also opened one quiet agent. Removing its icon and sending TaskbarCreated restored registration. Simulated WM_QUERYENDSESSION and WM_ENDSESSION for logoff and shutdown exited cleanly.
- Four simultaneous cold desktop launches rendered one window. Four duplicate launches, a .lnk and the tray double-click callback restored the minimized original window. The final foreground handle matched. The latest run above extends this to the native popup menu.
- One-byte status succeeded. Unknown opcode 255, activation on the status endpoint, and 2- and 256-byte messages with a valid prefix received rejection. A pipe created by the same factory with an unrelated allowed SID denied connection. Readback of the Windows ACL confirmed network read/write denial. The native pipe also sets PIPE_REJECT_REMOTE_CLIENTS. No live second account or remote client was used.

## Remaining interactive checks

Use an isolated Windows test profile with fictional data. Keep identifiers, credentials and paths out of the evidence. Save work before session changes.

1. On a fresh profile run the build and Test commands above. Open the bare desktop executable. Confirm Welcome, disabled parent actions, no agent, no SILO Startup entry and no device prompt. Close it. Repeat the timing test after a reboot and investigate launches over two seconds.
2. Run `powershell.exe -NoProfile -File .\tests\Study.ps1 -Mode Enable` once in that test profile. This places the two shortcuts in its Startup and Desktop folders. Sign out and back in. Confirm one Silo.Agent, no dashboard and one icon, including the overflow area. In Task Manager restart Windows Explorer. Confirm one working icon returns without a second agent.
3. Select **Open SILO** from the tray with the dashboard closed. Minimize it and alternate the menu, double-click and Desktop shortcut. Verify foreground focus on one My day window. Check disabled **Sync now** and its explanation. Close the window and check one agent remains. Try **Exit background app**, decline once, then confirm the pause warning and verify zero agents. Relaunch the staged Startup shortcut.
4. With the agent running, test access from the owning profile first, then a second standard user via Switch user, then another PC on an authorized test network with an existing authenticated SMB connection. Use the snippet below, supplying the fixture owner's SID privately and either a dot for local or the fixture host for remote. Repeat with Activate while the dashboard is open. Expect local owner connection and access denial for the other two. Treat timeouts, missing endpoints and blocked transport as inconclusive. Do not weaken firewall settings.
5. Disconnect the test PC from the network. With the window and agent open, sign out, sign back in offline, then open the dashboard and shut down. Check neither operation hangs or prompts to force-close. After each new sign-in verify one agent and no window. Reconnect, exit the agent, then run `powershell.exe -NoProfile -File .\tests\Study.ps1 -Mode Disable` from the same checkout to remove the fixture shortcuts. Record results and update only verified boxes.

```powershell
$server = Read-Host 'Fixture host or .'
$owner = Read-Host 'Test profile SID'
$operation = Read-Host 'Status or Activate'
$pipe = [IO.Pipes.NamedPipeClientStream]::new($server, "Silo.v1.$owner.$operation")
try { $pipe.Connect(3000); 'Connected' }
catch [UnauthorizedAccessException] { 'Denied' }
catch { 'Inconclusive' }
finally { $pipe.Dispose() }
```
