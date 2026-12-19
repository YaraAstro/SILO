# Phase 0 evidence and decisions

**PASS for Windows development · 2026-12-20 · Codex · 0.0.3 Release x64** · [Reproduction and handoff](../tests/README.md) · [Acceptance](phase-checklist.md). No product screens, collection, startup registration, blocking or installer. No stack replacement. Windows SQLite is a proof dependency only.

## Closure review

The owner chose to apply the development decision across the Windows project and carry the deferred checks forward. Phase 1 can begin under this decision. Only the ASUS was physically tested. Windows 11 x64 remains the proposed baseline. Compatibility with other PCs, OS versions and architectures is unverified.

Guide 03's final test passed on the selected PC. The fresh build ran, both fictional owners signed in independently of the restricted device, and the device reconnected after a Windows restart with zero parent sessions. All eleven owner decisions are recorded below. Five checklist items are fully verified. The two hardware items remain unchecked.

On 2026-12-20 Codex reviewed checkout `08bab0f`, verified that the installed proof DLL hash matched the measured 0.0.3 build, recalculated the 80 launch results and confirmed that the REST script was unchanged since the physical restart test. The following checks ran again without a new reboot.

```powershell
pwsh -NoProfile -File tests/Appwrite.ps1 -Mode Reconnect -RequireWindowsRestart
pwsh -NoProfile -File tests/Test-Launch.ps1 -Pairs 2
```

Account and device row reads returned 200. Both owner reads returned 404. Writes to both owner rows and the device row returned 401. Four additional launches took 1504, 1416, 1329 and 1367 ms. Close times were 108, 87, 79 and 88 ms respectively. Peak sampled window private memory was 39.34 MiB. All four processes exited 0. The background agent's ten-minute resource budget remains a later measurement.

## Confirmed scope and routing

- On 2026-12-20 the owner approved one owner per family, one managed Windows profile per installation and one unique identity per linked device. The family owner can sign in from any child installation. Other Windows profiles remain unmonitored and cannot access the managed profile's local history or device credentials through SILO.
- Monitoring and reminders only. The owner selected the available ASUS for testing now and retained the dual-core, 4 GB hardware target. Windows 11 x64 is the candidate baseline. The owner explicitly deferred recovery until a private test inbox is available.
- Owner clarification supersedes the parent-only setup choice in README and guides 01–02. Every managed installation is a child instance. Use a second such PC for parent review. No dedicated parent device. Fresh setup still waits for authentication and consent before linking or collecting. A linked installation opens C1. Parent access from any child instance requires fresh online A3 authentication and server-side family authorization before P1. Closing or signing out removes parent state and returns to the local child view. Parent access does not change the device identity.
- Guide 02 ownership remains in place. Parent sessions belong only in dashboard memory. The agent owns SQLite and the limited credential under Windows user protection. Local requests use same-user named pipes later. Server functions own enrollment, authorization, receipts and schedule signing. No privileged key in Windows. Phase 0 uses separate PowerShell processes and Appwrite row permissions as stand-ins, with no product enrollment or functions.
- The owner confirmed the supplied SILO project is for tests only and authorized three fictional accounts and restricted rows.

### Estimated active time

On 2026-12-20 the owner approved a **five-minute idle cutoff**. Count the foreground app until five minutes have elapsed since the last input. Stop immediately on Windows lock or sleep. Resume automatically on renewed activity while awake and unlocked. Measure inactivity without recording keystrokes or mouse coordinates.

Label usage as *estimated active time*. Reading or watching a video without input can be undercounted. Test both cases before considering any media playback exception. No exception is approved for the first beta.

## Confirmed retention decisions

- On 2026-12-19 the owner approved **30 days of detailed local activity history** on each managed PC.
- On 2026-12-20 the owner approved **90 days of cloud daily summaries**. Count from the activity date. A delayed upload does not restart the 90-day period.
- On 2026-12-20 the owner approved **7 days of raw cloud activity history**. This covers app names, time periods and active durations. Expiring the detailed records leaves the daily summaries intact.
- On 2026-12-20 the owner approved **7 days of local diagnostic logs with a 5 MiB cap per device**. Remove the oldest entries sooner if needed to stay within the cap.
- On 2026-12-20 the owner approved **180 days of restricted administrative history** from the date of each event.
- On 2026-12-20 the owner approved a **30-day maximum offline upload age**. An activity block is eligible through 30 days after it ended. Retrying cannot extend that deadline.
- On 2026-12-20 the owner approved **31 days for upload receipts** from first successful acceptance. Retries do not restart the clock. Keep only the identifiers and timestamps needed to prevent duplicate counting, without activity details.

### Automatic cleanup and storage

The owner approved automatic cleanup and a **100 MiB operational storage limit per installation** on 2026-12-20.

- Run cleanup daily, at startup if overdue and when local storage approaches the limit. Remove expired records according to the periods above. Keep daily summaries until their own expiry when removing raw cloud activity.
- Stop retrying expired uploads and remove their details. Show missing coverage as a gap, never as zero activity. Upload the remaining eligible records.
- Prevent late uploads from restoring history the parent deliberately deleted, even after upload receipts expire.
- Under storage pressure, remove expired records first, then clear eligible local history already uploaded. Preserve unexpired pending uploads. If space is still insufficient, pause collection and show a storage warning.

These are design decisions. Cleanup implementation and testing come later.

## Confirmed offline schedule rules

On 2026-12-20 the owner approved **up to seven days from server issuance** for a signed offline schedule. Refresh automatically while connected and on reconnect. Offline, use only the last verified schedule before its deadline. Receiving the same copy again or restarting Windows cannot extend that deadline.

At expiry stop reminders, display the expired state and age of the last verified schedule, and request a refresh. If time becomes unreliable, require online verification before resuming reminders. Activity monitoring continues independently. Apps and internet access remain unrestricted.

### Verification design

The server verifies the owner's family and device rights and signs canonical UTF-8 schedule bytes with a server-only signing key. Include key ID, device and link generation, monotonic version, time zone, weekly rules, issued UTC and expiry UTC. Verify with a pinned public key before storing and on every cache load. Reject unknown keys, invalid signatures, wrong targets, future issuance, nonpositive lifetimes, rollbacks or conflicting copies of a version. Identical retries do not extend validity. Persist the highest accepted version and acknowledge only after durable storage.

Reject validity over seven days. Compare trusted server time advanced by elapsed time to the signed deadline, including on wake. The server must issue a freshly signed version to extend validity. These are design decisions. No Phase 6 implementation or runtime schedule tests have been performed.

## Open implementation questions

The Phase 0 owner decisions are settled. For late uploads the proposed implementation uses server UTC to check age, rejects future timestamps, credits the original day's totals and retains raw cloud detail only until seven days after the activity occurred. Test clock skew and deletion cutoffs independently of receipt expiry when implementing uploads.

## Machines and tools

| Role | Observed configuration | Windows 11 x64 fit |
| --- | --- | --- |
| Development and current test PC | ASUS TUF Gaming A15 FA506NFR, Windows 11 Pro 26H2 10.0.26300.10251 x64, AMD Ryzen 7 7435HS, 8 cores, 16 logical processors, 16 GiB installed, 1,000,204,886,016-byte SSD. C free 1.30 GiB, D free 171.53 GiB at retest. WPF test display 100%. | OS matches. CPU and RAM exceed target. Low system disk space is a test condition. |
| Low-spec child | Dual-core and 4 GB requested. Actual model, edition, version, architecture, CPU, RAM, storage and scaling unknown. | Unverified. Check actual hardware and OS before adopting baseline. |
| Second child for parent review | Only the ASUS is available. Parent and device tests use separate processes on that PC. | No second machine verified. |

.NET SDK 10.0.401 (e34a38d2ae), MSBuild 18.9.11+e34a38d2a (18.9.11.42413), .NET and WindowsDesktop 10.0.12 win-x64, Windows winsqlite3 3.53.4, PowerShell 7.6.9, Git 2.51.0.windows.2. No Appwrite CLI on PATH. Used Console and REST. No extra workloads or NuGet dependencies.

## ASUS launch and local demo · 0.0.3

The owner deferred testing other PCs and recovering the email account. The current goal on the ASUS was strictly under 2000 ms including SQLite validation and the first WPF render. Two alternating series on the same Windows boot passed 80/80 launches. Clean Release build with 0 errors and 0 warnings, DLL SHA-256 `C30A2B1CB0443C49D5D4B18C8FD05D6621B4C97E392BA937D2212830B2CE0467`. [All 80 measurements](phase-0-launch-003.csv).

| Mode | Launch median / 95th / worst ms | Worst close ms | Window private MiB | CPU ms through sample |
| --- | --- | --- | --- | --- |
| Normal, 40 | 1286.5 / 1446 / 1657 | 72 | 38.01–39.09 | 1031–1859 |
| Local demo parent, 40 | 1297 / 1428 / 1599 | 314 | 38.50–39.42 | 1094–1609 |

The proof now uses the single WPF window's modal message loop and process-local software rendering. No global rendering settings changed. In exploratory runs with the single window, four default-renderer launches took 1575–1789 ms and four software-renderer launches took 1386–1458 ms. This choice is specific to the static proof. Re-evaluate with future dashboard workloads.

Reproduce both series from the repository root using PowerShell 7. The first uses the raw harness. The second runs the automated threshold check. Both start a new process for every sample. No launches were dropped.

```powershell
dotnet clean tests/Phase0 -c Release -v:q
dotnet build tests/Phase0 -c Release --no-incremental -v:q
foreach ($i in 1..40) { ./tests/Measure.ps1 -DemoParent:($i % 2 -eq 0) }
pwsh -NoProfile -File tests/Test-Launch.ps1 -Pairs 20
```

The local demo profile was already present during these series. The launcher opened the local demo window separately and closed normally. The file contained only the fictional name and email. It supplies no authentication, family access or Appwrite permissions. Launch timing excludes launcher build work. Windows caches were available. The first launch after a new reboot remains unverified on 0.0.3. The prior 3012 ms post-reboot result below belongs to 0.0.2.

## Earlier current PC tests · 0.0.2

Clean build succeeded with zero warnings or errors. DLL SHA-256 `4C9DC1A5274DB036C26AFD249CF015C4E60BC738388AB3E8679A43B977AAFE34`. All 20 runs reopened and validated the fictional SQLite data, signaled first render at 100% scaling and exited 0. [Individual samples](phase-0-runs.csv). No reboot between tests.

| Configuration | Launch median / worst ms | Within 2 s | Close median / worst ms | Within 1 s | Private MiB range | Process CPU ms range |
| --- | --- | --- | --- | --- | --- | --- |
| Normal, 16 logical processors | 1770.5 / 2332 | 7/10 | 146.5 / 219 | 10/10 | 55.85–58.45 | 1828–2594 |
| Same PC, affinity limited to logical processors 0 and 1 | 1875.5 / 2240 | 7/10 | 171.5 / 204 | 10/10 | 55.99–58.02 | 1672–2172 |

The normal series ran first. The second series retained the same CPU model, memory, SSD and caches. Two logical processors can share a physical core. This cannot establish performance on a dual-core 4 GB machine. SQLite test time was 42–53 ms across both groups. WPF initialization through ContentRendered took 1405–1941 ms. The remaining launch time includes process and runtime startup and readiness signaling. The two-second launch target is still inconsistent. CPU figures are cumulative through the window sample, not settled idle measurements.

Before the Windows restart, the protected device session reconnected twice more on the ASUS. Both runs matched deviceA and returned 200 for its own row, 404 for owner reads and 401 for all updates. The reboot check correctly stopped before making requests while the boot time preceded the saved session.

### Physical Windows restart · PASS for independent reconnect

On 2026-12-19 the owner restarted the ASUS. Codex tested checkout `2648b39`, Release 0.0.2, under the same Windows profile. Run from the repository root before signing in as a parent.

```powershell
pwsh -NoProfile -File tests/Appwrite.ps1 -Mode Reconnect -RequireWindowsRestart
pwsh -NoProfile -File tests/Measure.ps1 -Runs 1
```

The first command verified that Windows booted after the saved session file was written, restored only the DPAPI-protected device cookie and exited 0 without an email login. GET /account matched deviceA (200). Reading deviceA returned 200. Reading ownerA and ownerB returned 404 each. PATCH on ownerA, ownerB and deviceA returned 401 each.

Separate read-only Appwrite checks confirmed zero sessions each for parentA and parentB and one for deviceA. The three fixture rows existed. Each owner row granted read and update exclusively to its corresponding parent. The device row granted only read to deviceA. A follow-up read of the checks table returned enabled=true, rowSecurity=true, an empty table permission list and one user column, marker. No table-wide permission extended the row grants. These checks support the device denials. They do not replace the pending direct parentA test against ownerB.

To reproduce the configuration check in the Appwrite project, open Databases → SILO Phase 0 → checks → Security. Confirm row level security is enabled and the table role list is empty. Under Rows, compare each row's Permissions tab with the [fixture matrix](../tests/README.md#appwrite-setup-and-test). In Auth → Users, check the session count for each fixture immediately after reconnect and before any subsequent parent login. Record only counts, never session details.

The second command ran at 163 seconds of uptime with the previously built DLL hash verified. First measured post-reboot launch 3012 ms (missed 2000 ms), SQLite 34 ms, WPF through render 2208 ms, close 124 ms, private memory 76.99 MiB, cumulative CPU 1844 ms, scale 100%, affinity 65535, exit 0. This additional sample is separate from the 20-run comparison.

## Earlier development results · 0.0.1

Fresh build succeeded with 0 warnings and 0 errors. Phase0.dll SHA-256 `8D1E4303468C817C0FF3F9388628C75109C367059888ED3EBD671EEDB9F23A27`. All 13 runs re-read the fictional row, rendered and exited 0. First series before CPU sampling, then ten repeats. No reboot between runs.

| Series | Launch ms | Close ms | Window private MiB | Process CPU ms through sample |
| --- | --- | --- | --- | --- |
| Initial | 3624, 2374, 2251 | 209, 173, 223 | 57.02, 55.92, 57.55 | Unmeasured |
| Repeat | 2702, 2692, 2344, 1955, 1897, 1847, 1861, 2035, 1905, 2524 | 235, 169, 308, 157, 179, 149, 159, 146, 151, 172 | 57.01, 57.34, 56.07, 55.87, 55.89, 56.48, 56.36, 55.88, 57.48, 56.18 | 2828, 2688, 2438, 1891, 1844, 2047, 2000, 2125, 2078, 2562 |

**Launch missed 2 s in 8/13. Close met 1 s in 13/13.** SQLite creation and validation are included. No network work in the window. This does not measure slow-network close or a settled agent.

### Development retest on 2026-12-19

Codex ran `pwsh -NoProfile -File tests/Test-PC.ps1 -Role Development -Runs 3`. The clean build reproduced the DLL hash, with 0 warnings and 0 errors. The report correctly flagged the 8-core 16 GiB PC as outside the requested hardware class. Launch 3231/3043/3154 ms, close 255/301/263 ms, private 56.23/56.35/56.79 MiB, CPU 3734/3516/3562 ms. Three further launch misses. All three closed on time.

### Appwrite REST evidence

Endpoint `https://sgp.cloud.appwrite.io/v1`, project `6b264f9500003d93cf6d`, REST v1, GET /health/version 200 reported 2.8.1. Anonymous GET /account 401. Initial database_not_found 404 resolved by creating SILO Phase 0 / phase0, checks, optional Text marker and enabling row security with no table-wide grants. Console showed all three rows.

- Fictional families A and B each have a separate owner row. Account creation and email session POST returned 201 for parentA, parentB and deviceA. GET /account matched each ID (200). Owners read and updated their own marker (200/200). Both signed out (204), then account reads failed (401).
- B read/update of A returned 404/401. A read/update of B returned 404/404 **before B existed**, inconclusive. Rerun with both present.
- Before provisioning, device row read failed 404. After both parents signed out, four independent PowerShell restarts restored the device cookie without a password. Each account and own read returned 200, both owner reads 404, both owner writes and own write 401. The fourth run also asserted the device row ID and required explicit 401/403 write denials. Only these fixture actions tested. This is a distinct Appwrite account with row restrictions, not a production device enrollment or global account restriction.
- No recovery mail sent. Reserved example addresses cannot receive it. Test inbox and complete reset plus sign-in still required. No privileged key used.

## Deferred verification

These items remain open after the development decision. [Test instructions](../tests/README.md) include the setup and expected results.

1. On a physical dual-core 4 GB Windows PC run `pwsh -NoProfile -File tests/Test-PC.ps1 -Role LowSpec`. Record its inventory, check Windows 11 x64 fit, inspect the window and repeat device reconnect after a restart.
2. Select a second Windows PC, run the same command with `-Role SecondChild` and verify parent access there. No dedicated parent-only device is required.
3. With a private test inbox, run `pwsh -NoProfile -File tests/Appwrite.ps1 -Mode RecoverA` followed by `-Mode ParentA`. Confirm fresh sign-in and denial of reads and writes to the existing ownerB row. The fictional local demo cannot satisfy this check.
4. After restarting Windows with 0.0.3 built, wait two minutes after sign-in. Before opening the proof, run `pwsh -NoProfile -File tests/Measure.ps1 -Runs 1`. Record the first launch separately from warm starts.
