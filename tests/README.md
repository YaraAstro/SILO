# SILO Phase 0 Windows proof

Use PowerShell 7.4+ on Windows x64 with the .NET 10 x64 SDK and Windows Desktop runtime. Start at the repository root in a writable checkout. No administrator key or production data. The only window is a fictional SQLite sample. See [results and decisions](../docs/phase-0.md).

## Local demo parent

Double-click [Demo-Parent.cmd](Demo-Parent.cmd) to open the proof as Rowan Vale, a fictional parent. On a clean checkout, the launcher builds the proof first. Rebuild after changing source. For the same mode from the repository root, run `./tests/Phase0/bin/Release/net10.0-windows/Phase0.exe --demo-parent`. Start without the flag to return to the plain sample.

The first demo launch creates `%LOCALAPPDATA%\SiloPhase0\demo-parent.json` for this Windows profile. Only the fictional name and reserved example email are needed. The proof checks these values on each demo launch. It has no sign-in or cloud permissions and never opens the protected device session. Closing the window ends demo mode. To remove the fixture, delete only `demo-parent.json` and avoid the demo flag. Demo tests will recreate it.

## Current ASUS test

From the checkout root in PowerShell 7.4+ use these commands for build 0.0.3.

```powershell
dotnet clean tests/Phase0 -c Release -v:q
dotnet build tests/Phase0 -c Release --no-incremental -v:q
pwsh -NoProfile -File tests/Test-Launch.ps1 -Pairs 20
```

The launch test alternates 20 normal and 20 demo processes, writes each measurement to a dated CSV under `tests/TestResults`, and fails if any first render takes 2000 ms or longer or a close exceeds 1000 ms. The process starts from scratch each time. Repeated launches share Windows caches. The first-run build in the launcher is outside the timer. For a test of just one mode with hardware inventory, use the first command below with or without `-DemoParent`.

```powershell
pwsh -NoProfile -File tests/Test-PC.ps1 -Role CurrentPC
pwsh -NoProfile -File tests/Measure.ps1 -Runs 10 -TwoLogicalProcessors
pwsh -NoProfile -File tests/Appwrite.ps1 -Mode Reconnect
```

The second command is an optional CPU comparison. It temporarily sets the launching PowerShell process affinity to logical processors 0 and 1 during process creation, restores it immediately and checks the child mask is 3. It leaves RAM and system settings unchanged. The third command uses the existing Windows profile's saved device credential and defaults to the approved test project.

For the Windows restart check, save work, use Start → Power → Restart and sign back into the same Windows profile. From the repository root run this before any new device or parent login.

```powershell
pwsh -NoProfile -File tests/Appwrite.ps1 -Mode Reconnect -RequireWindowsRestart
```

Exit 2 means the Windows boot time does not postdate the session file. Exit 0 requires a later boot and the live device read and denial checks. Keep the session file in place until done.

## One-command test on a physical PC

1. Extract the Phase 0 test archive to a writable folder on the PC. Open PowerShell 7 in the folder containing `tests`. Install the .NET 10 x64 SDK first if needed.
2. Run `pwsh -NoProfile -File tests/Test-PC.ps1 -Role LowSpec` on the dual-core PC. On the other PC use `-Role SecondChild`. The script cleans and builds only the proof, opens and closes ten sample windows, then prints a report.
3. Check the JSON under `tests/TestResults`. Share only this JSON and a fictional PC nickname. A role label is supplied by the tester. Confirm the real hardware, screen scale and whether the window appeared normally. A script exit of zero means sampling completed. Review both hardware flags and timing misses separately.

For a cold start use the separate procedure below. The one-command run includes a build before the first launch. Appwrite checks require the separate steps below and never run during local measurements.

## Inventory and local checks

Run on each PC. Record only model or nickname, role, versions, core counts, RAM, disk type/capacity/free space and the scale on the test display. Flag any OS other than Windows 11 x64 or mismatch with the dual-core 4 GB target. Never include serials, usernames, paths or device identifiers.

```powershell
dotnet --info
dotnet msbuild -version
git --version
$PSVersionTable.PSVersion.ToString()
Get-CimInstance Win32_OperatingSystem | Format-List Caption,Version,OSArchitecture
Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion' | Format-List DisplayVersion,UBR
[Runtime.InteropServices.RuntimeInformation]::OSArchitecture
Get-CimInstance Win32_ComputerSystem | Format-List Model,TotalPhysicalMemory
Get-CimInstance Win32_Processor | Format-List Name,NumberOfCores,NumberOfLogicalProcessors
Get-CimInstance Win32_PhysicalMemory | Measure-Object Capacity -Sum
Get-PhysicalDisk | Format-List MediaType,Size
Get-Volume | Format-Table DriveLetter,Size,SizeRemaining
dotnet clean tests/Phase0 -c Release
dotnet build tests/Phase0 -c Release --no-incremental
if ($LASTEXITCODE) { throw 'Build failed' }
Get-FileHash tests/Phase0/bin/Release/net10.0-windows/Phase0.dll
./tests/Measure.ps1 -Runs 3
./tests/Measure.ps1 -Runs 10
./tests/Phase0/bin/Release/net10.0-windows/Phase0.exe
```

First development build started with no bin or obj. The final command is for visual review. Confirm Pencil, 3 min and SQLite version, compare scale to Settings → System → Display, then close. Each run creates a unique database beside the executable, closes and reopens it, validates the row and removes the file. The harness throws on missing readiness, close timeout or nonzero exit. Review timing separately.

### Repeatable guide 01 measurements

Use the same Release build, power mode, display and scaling without debugger. Record competing load. For cold launch reboot after build, wait two minutes after sign-in and run once with `./tests/Measure.ps1`. Then run ten warm starts. Report each result, median, worst and misses. The stopwatch starts before process creation and ends at the first ContentRendered signal with checked data (strictly under 2000 ms). Storage time includes checking the demo profile when requested. Sample process private bytes / 1048576 and cumulative CPU milliseconds 500 ms later. Time CloseMainWindow request to clean process exit (≤1000 ms). Repeat with a stalled network once a networked dashboard exists.

For the later background budget, close the dashboard, allow two quiet minutes, sample the agent every second for 600 elapsed seconds on AC without sleep. Record peak and mean PrivateMemorySize64 in MiB (peak ≤100). Average machine CPU percent = 100 × change in TotalProcessorTime seconds / (actual elapsed seconds × logical processors), strictly below 0.5%. Restart the interval if the PID changes or the PC sleeps. Record upload bursts separately. No agent exists in Phase 0. Do not substitute the window numbers.

## Appwrite setup and test

The approved project already contains the fixtures. Keep unrelated projects untouched. In Console → Databases → SILO Phase 0, database ID `phase0`, table ID `checks`, optional Text column `marker`, Security → row level security on, table permissions empty. For each row use Permissions → Add role → Custom. Grant only the listed checkboxes. The form may retain the previous role, so check before saving.

| Family | Auth user ID | Row ID | Sole role | Rights |
| --- | --- | --- | --- | --- |
| A | parentA | ownerA | user:parentA | Read, Update |
| A | deviceA | deviceA | user:deviceA | Read |
| B | parentB | ownerB | user:parentB | Read, Update |

Use fresh PowerShell processes to isolate sessions. Only public values go in command lines. Never run with tracing, record prompts or paste secrets into chat. Use a private test mailbox for recovery. The original random fixture passwords were discarded. For repeat sign-in set fresh private test passwords in Console → Auth → Users for the corresponding IDs. No need to recreate users. Use a separate private test project for any destructive changes.

```powershell
$base = 'https://sgp.cloud.appwrite.io/v1'
$project = '6b264f9500003d93cf6d'
$h = @{'X-Appwrite-Project'=$project}
(Invoke-RestMethod "$base/health/version" -Headers $h).version
(Invoke-WebRequest "$base/account" -Headers $h -SkipHttpErrorCheck).StatusCode
$p = @('-NoProfile','-File','tests/Appwrite.ps1','-Endpoint',$base,'-Project',$project,'-Mode')
pwsh @p ParentA
pwsh @p ParentB
pwsh @p Device
pwsh @p Reconnect
```

1. On the second PC run ParentA and ParentB separately. Use the fictional emails shown in Auth and local masked prompts. Repeat ParentA on the target. Expect identity match, own GET and PATCH 200, unrelated GET and PATCH denied, logout 204 then account denied. Only count a 404 read denial if the other owner has proved the row exists. A write must return 401 or 403. A 404 write now fails the test. Never count 429, network errors or a missing fixture.
2. On the target run Device once. For a development recheck with the saved session skip Device and run Reconnect. Only the secure device cookie is saved using Windows current-user DPAPI under `%LOCALAPPDATA%\SiloPhase0\<project>.session`. Never copy this file. Restart Windows, sign in as the same Windows user, open the checkout, redefine $base, $project and $p above and run `pwsh @p Reconnect` **without running any parent command**. Expect device identity and device row 200, both owner reads and writes denied and device update denied (401/403 for writes, confirmed hidden 404 also allowed for reads). After testing use `pwsh @p Logout` to revoke the device session and remove its protected copy. For expired sessions use Console to verify revocation before replacing the local session with Device.
3. For recovery change parentA's email in Console to a dedicated inbox you control, preserving the ID. Enable email/password and register a Web platform with hostname `localhost` in the test project. Run `pwsh @p RecoverA`. Enter the new email. Copy the actual reset URL from the inbox directly to the masked prompt without opening it or sharing it. Use a private machine without clipboard history or sync. The test reads the localhost callback parameters locally, submits PUT /account/recovery and signs in with the new password. Expect POST recovery 201, PUT 200, session 201 and all ParentA checks. Run `pwsh @p ParentA` again with that password. This checks REST recovery, not a browser-to-dashboard route. No product screen is provided. Record only dates, build, tester, status codes and outcomes. If it fails inspect the configured platform, delivery and response status privately. Revoke any leftover test sessions in Console.

The original one-time commands were `pwsh @p Device -CreateFixture -SignInOnly`, then `pwsh @p ParentA -CreateFixture -WaitForRow` and `pwsh @p ParentB -CreateFixture -WaitForRow` in separate processes during row creation, followed by `pwsh @p Reconnect` after setup. **Do not repeat creation on existing IDs.** SignInOnly skips row checks. WaitForRow polls while setting up and cannot prove that the opposite row exists. The client uses no server key and prints routes and status codes only.

References for the test protocol include [Appwrite REST](https://appwrite.io/docs/apis/rest), [email recovery](https://appwrite.io/docs/products/auth/email-password) and [TablesDB rows](https://appwrite.io/docs/references/cloud/client-rest/tablesDB).
