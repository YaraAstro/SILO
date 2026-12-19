# SILO Windows Native App
## 03 / Phase checklist

**Goal** — Run a private Windows beta in which a parent can set up a child’s PC, review its activity and share a schedule.

Start with phase 0. Change an empty box to `[x]` after checking the result. Tick a phase in the table of contents only after its final test passes. Record the build, date and evidence in the log at the end. All work starts unchecked.

## Progress

- [x] 0 · Confirm the tools and test PCs (Windows development PASS with deferred checks below)
- [ ] 1 · Open and close the native app reliably
- [ ] 2 · Create a parent account and sign in
- [ ] 3 · Detect and link this PC
- [ ] 4 · Record activity offline
- [ ] 5 · Upload reports and show them to the parent
- [ ] 6 · Share schedules and finish the dashboards
- [ ] 7 · Install, test and approve the private beta

The order puts parent sign-in ahead of activity tracking. Screen codes refer to guide 02. Each phase builds on the previous one. The first working demonstration ends with phase 3.

## Phase 0 · Confirm the tools and test PCs

- [ ] Record the low-spec test PC’s Windows edition, version, processor, memory, storage and display scaling. Confirm the proposed Windows 11 x64 target fits the actual PC.
- [ ] Choose a second Windows test PC for parent review. Prepare two unrelated test families using fictional data.
- [x] Build a small C# app with .NET 10 and WPF. Record the working development tools and exact SDK version.
- [x] Set up a separate Appwrite test project. Record its endpoint, project ID and API version. Keep privileged keys on the server.
- [x] Prove a test parent can sign in from Windows and a limited device can reconnect independently after restart.
- [x] Agree on supported profiles, idle cutoff, history limits, maximum offline upload age and the treatment of expired records.
- [x] Record how to measure memory, CPU, launch and close time. Decide how to verify schedule origin and expiry.

**Pass when** a fresh build runs on the chosen PC and both sign-ins work separately. Record any changes to the proposed technology choices.

## Phase 1 · Open and close the native app reliably

- [x] Create the WPF dashboard, background app and a small local message channel. Add a repeatable Windows build and test command.
- [x] Show A1 on a new installation. Do not collect activity or enable automatic startup during setup.
- [ ] For a test profile with startup enabled, start one background app without showing a window. Restore its tray icon if Windows Explorer restarts.
- [x] Open the dashboard from the tray and shortcut. Repeated clicks should focus the same window.
- [x] Keep the window responsive while local or online work is slow. Cancel window requests on close.
- [ ] Reject remote, wrong-user, oversized and unknown local requests. Test sign-out and shutdown without a network connection.

**Pass when** opening and closing the window ten times leaves one background app on the configured test profile. Immediate close takes at most one second. A fresh installation still shows Welcome.

## Phase 2 · Create a parent account and sign in

- [ ] Build Welcome, Create parent account and Sign in as parent in the Windows app (A1–A3).
- [ ] Add email confirmation, resend, password recovery and a way back to sign-in. Test existing email, wrong password, expired link and lost connection.
- [ ] Have the server establish one family for a verified new owner. Retrying setup must return the same family.
- [ ] Load a returning parent’s family after checking access. Reject device credentials used for parent actions.
- [ ] Keep the parent session in dashboard memory. Clear it on sign-out, close and expiry. Cancel outstanding parent requests.
- [ ] Test offline first launch. Offer Retry and Exit without enabling collection or showing private cached information.

**Pass when** a new parent can create an account, close SILO and sign in again to the same family. An unrelated account cannot access it. PC identification starts only after successful sign-in.

## Phase 3 · Detect and link this PC

- [ ] Build A4. Show this PC and the current Windows profile separately from the list of linked family devices.
- [ ] Offer **Use for parent access only**. Open P1 without creating a child identity or starting collection. Remember the mode across launches.
- [ ] Build A5–A6. Confirm the Windows profile, friendly name, optional nickname, privacy notice and startup choice. Support Back and Cancel.
- [ ] Create a single-use approval that expires and limits repeated attempts. Reject reuse, expired requests and approval for a different installation.
- [ ] Give the agent its own restricted identity. Protect the saved credential under the selected Windows user. Check the saved link before showing A7.
- [ ] Clear parent access at handover. Open My day with an honest empty state. Enable quiet startup only if selected.
- [ ] Test a repeated click, lost confirmation, app restart during setup, two PCs with the same name, a reinstall and an existing link owned by another family.
- [ ] Add explicit owner recovery. Never transfer an existing link or create a second one automatically.

**Pass when** the parent-only PC lists exactly one study laptop. Reboot the laptop and open SILO as the child without a parent password. Confirm the parent dashboard requires a fresh login.

## Phase 4 · Record activity offline

- [ ] Save activity in SQLite with the agent as the only writer. Save each time block together with its pending upload.
- [ ] Track the app in front. Stop at lock, sleep or idle. Resume only after observing activity. Use elapsed time so clock changes do not add hours.
- [ ] Start with five-minute time blocks and a five-minute idle cutoff. Test reading and video playback. Explain the estimate in My day.
- [ ] Build C1–C2 with today’s totals, daily history, missing periods and a clear distinction between zero use and missing data.
- [ ] Simulate a crash, explicit exit, restart, full storage and a failed database upgrade. Keep pending reports and show repair or storage warnings.
- [ ] Inspect saved records, logs and exports. Remove any window titles, paths, URLs, typed content, passwords or sign-in secrets.

**Pass when** three active minutes in one app, two in another and ten minutes locked produce about five active minutes. Restart offline and confirm committed totals remain visible.

## Phase 5 · Upload reports and show them to the parent

- [ ] Start with a delayed first upload and roughly 15-minute intervals. Send small batches. Prevent overlapping uploads.
- [ ] Give each block a stable ID. Check device ownership on the server. Count each block once and acknowledge each saved item.
- [ ] Wait longer between temporary failures. Handle expired credentials separately. Set aside invalid items so valid reports can still upload.
- [ ] Build P1–P2 and C3. Show last contact, report coverage, pending uploads and Sync now. Keep stale information clearly labeled.
- [ ] Test that family A cannot read or change family B’s data and a child cannot read a sibling’s reports.
- [ ] Add confirmed revocation and deletion in P4. Reject old uploads after deletion. Test offline reconnection, local cleanup and backup expiry.
- [ ] Run retention jobs for local and cloud history. Verify late reports follow the limits agreed in phase 0.

**Pass when** a saved upload loses its reply and the retry leaves daily totals unchanged. A disconnected laptop can restart and later catch up. Replaying a deleted report cannot restore it.

## Phase 6 · Share schedules and finish the dashboards

- [ ] Build P3 with weekdays, start, end, time zone and next-change preview. Warn when another edit has already changed the schedule.
- [ ] Sign each schedule on the server. Check the signature, device, version and expiry before using it. Reject altered, expired and older copies.
- [ ] Separate Saved, Waiting for PC, Received and Failed. Show **Reminders only** on both sides.
- [ ] Show the next change on C1. Test overnight schedules, time-zone changes, sleep, missed uploads and expiry while offline.
- [ ] Finish C4 and P5. Test parent access from a child PC and sign out while a report is still loading. No parent data should reappear.
- [ ] Test keyboard navigation, visible focus, large text, high display scaling and status labels without relying on colour.

**Pass when** a parent changes bedtime while the laptop is offline. The laptop receives the correct version on reconnect. Both dashboards agree about receipt and neither claims apps are blocked.

## Phase 7 · Install, test and approve the private beta

- [ ] Prepare a versioned installer and trusted manual upgrade. Test clean install, reinstall, upgrade, interrupted upgrade and uninstall.
- [ ] Verify removal clears startup registration and offers a clear local data choice. Document how to recover a broken link or failed upgrade.
- [ ] Measure quiet startup, idle CPU and memory, cold and warm launches, close time, active collection and upload bursts against guide 01.
- [ ] Run for 24 hours. Record memory growth, crashes, lost records and incorrect totals.
- [ ] Repeat the full two-PC journey from guide 01 on a clean build. Repeat the access and privacy tests in the original security specification.
- [ ] Prepare a short family guide covering privacy, limitations, support, recovery and how to stop collection. Check that exported diagnostics contain no private activity.
- [ ] With the owner’s approval, run a seven-day household trial. Record issues and retest each fix on the release build.

**Pass when** the trial has no unresolved crashes, data loss, privacy failures, growing memory use or startup and closing blockers. Document remaining limitations and record the owner’s private beta decision.

## Completion log

Fill one row after each phase. Evidence can be a test report, a short recording using fictional data or measured figures. Keep passwords and real household activity out of this log.

| Phase | Date | Build | Tested by | Result or evidence | Remaining issues |
| --- | --- | --- | --- | --- | --- |
| 0 | 2026-12-20 | 0.0.3 Release x64 | Codex | PASS for Windows development · [Closure review and owner decisions](phase-0.md#closure-review) · [Commands](../tests/README.md) · ASUS fresh build, independent parent and device sessions, physical restart verified on 0.0.2, [80/80 launches under two seconds](phase-0-launch-003.csv) plus 4/4 at closure. | [Deferred checks](phase-0.md#deferred-verification) include low-spec and second PCs, recovery, A→B retest and first launch after reboot on 0.0.3. Compatibility beyond the ASUS remains unverified. |
| 1 | 2026-12-20 | 0.1.0 Release x64 | Codex | BLOCKED · [Automated evidence and real-PC steps](phase-1.md) · Checkout 10/10 closes in 348.4–361.7 ms, one agent each, Welcome 2/2. Native menu, focus, exit choices and anonymous pipe denials verified. | Earlier launch outliers. Verify actual sign-in, Explorer restart, second user, remote access and offline logoff/shutdown. |
| 2 | | | | | |
| 3 | | | | | |
| 4 | | | | | |
| 5 | | | | | |
| 6 | | | | | |
| 7 | | | | | |

Phase 0 transfer check · 2026-12-19 · Codex · 0.0.1 Release x64. The eight files in tests/artifacts/SILO-Phase0.zip matched source before building. ZIP SHA-256 `42D61AEA2F8E36C68CCFE0E92C0DD9118AE301A0BD60D80CE440DDE94F181A3B`. From the extraction root, `pwsh -NoProfile -File tests/Test-PC.ps1 -Role Development -Runs 1` built with zero warnings/errors, launched in 3455 ms and closed in 277 ms, private 57.4 MiB, CPU 3875 ms, exit 0. Extracted DLL hash `8B5C4953978614A7CD2FE1B686B44FFA631951D1519ADF120BD3C5A2F7095A89` differed from the checkout build. Source equality verified, binary reproducibility across directories unproven. No physical target result.

Phase 0 transfer retest · 2026-12-19 · Codex · 0.0.2 Release x64. The nine files in tests/artifacts/SILO-Phase0-0.0.2.zip matched source. ZIP SHA-256 `34590A9C3A011850485C4D5721B25B9E38D2A02ED974CA11159C4096DA20C5ED`. The extracted default build succeeded with zero warnings/errors. Its DLL hash `384B2F5D074750A3F69FFBB3B8D7AE1E5296B63178E3BA3B8101EFB5E6C96A4B` still differed from the checkout. Running `dotnet build tests/Phase0 -c Release --no-incremental -v:q -p:DebugType=None -p:IncludeSourceRevisionInInformationalVersion=false -o tests/Phase0/bin/Compare` from both roots produced identical comparison DLLs, SHA-256 `E107DD76597E3B2CC88F5811334C9C423AB211C5E895DBC834A0C34659C576E9`. Measurements use the normal checkout build.

Phase 1 transfer check · 2026-12-20 · 0.1.0 Release x64 · Codex · Windows development PC. After building, `pwsh -NoProfile -File tests/Export-Study.ps1` created `tests/artifacts/SILO-Phase1-0.1.0.zip`, SHA-256 `7A966866D61EB61743EAB93C6B546DB22314914A27F8F6ABA936EE314A5922EA`. The exporter requires an unused output filename. All 19 extracted files matched. From the extraction root `pwsh -NoProfile -File tests/Study.ps1 -Mode Test` exited 0 without rebuilding. Welcome rendered in 1508/1276 ms and closed in 373.2/353.9 ms with zero agents. Configured render times in ms were 1339, 1356, 1291, 1301, 1299, 1301, 1324, 1306, 1328, 1274. Respective closes took 363.0, 347.9, 354.7, 360.5, 361.0, 345.9, 360.6, 347.7, 347.1, 352.5 ms, always one agent and zero dashboards afterward. Live anonymous denials, ACL and malformed message tests, concurrent starts, menu and focus checks passed again. Simulated logoff/shutdown took 372/352 ms. The same real-PC checks remain open.

Phase 1 Windows PowerShell verification · 2026-12-20 · Codex · 0.1.0 Release x64 revision 2. Built with zero warnings/errors. After two foreground failures with the original archive and one intermediate timeout, both checkout and extracted revision 2 passed under Windows PowerShell 5.1.26100.10248. All 19 files from `tests/artifacts/SILO-Phase1-0.1.0-r2.zip` matched (ZIP SHA-256 `0D1D727C0172531DA000F98AE6F5C06D2EAC9F42B3F6A19C49077995997D6A97`). From extraction root `powershell.exe -NoProfile -File .\tests\Study.ps1 -Mode Test` exited 0. Configured renders 1252–1360 ms, 10/10 closes 346.1–363.2 ms with one agent and zero dashboards each. Welcome 1413/1294 ms. Access, menu, focus and concurrent launch checks passed. Simulated logoff/shutdown 408/351 ms. Real-PC checks and consistency of activation remain open.

## After the private beta

These decisions do not count toward the eight phases. Assess actual blocking separately, including permissions, recovery without internet and cleanup on removal. Assess automatic updates separately, including package verification and rollback. Keep the release labeled as monitoring and reminders until those capabilities pass their own tests.
