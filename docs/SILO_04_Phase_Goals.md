# SILO Windows native app · Phase goals

Run one prompt at a time in Codex from the SILO repository. Start with Phase 0. Each fenced block is a complete prompt for a fresh session. If a phase is blocked, resume that same goal after resolving the missing dependency. Advance only on a recorded PASS.

| Milestone | What you can demonstrate |
| --- | --- |
| 0–1 | A reproducible native build, separate identities and a responsive tray app |
| 2–3 | A parent links a study laptop and reviews it from another PC |
| 4–5 | Offline activity survives restart and reaches the parent exactly once |
| 6–7 | Both PCs agree on reminders and the owner can make a private beta decision |

The prompts refer to the three supplied guides at their original location. Phase 0 creates a working checklist in the repository. Keep the originals unchanged.

## Phase 0 · Validate the Windows and Appwrite setup

```text
Goal: Complete SILO Windows native Phase 0 only. Prove that the proposed stack works on the intended low-spec Windows PC before building product screens.

Read README.md and the three guides in D:/Devs/project_silo/dec_26/assets/ (SILO_01_Blueprint.md, SILO_02_Project_Map.md, SILO_03_Phase_Checklist.md). Use guide 01 for scope, 02 for ownership and routing, and every Phase 0 item in 03 for acceptance. Inspect existing work and preserve unrelated changes. Start from the actual repository state. Keep this beta limited to monitoring and reminders. Use fictional test data and keep secrets out of source, logs and reports.

Inspect the repository and installed tools. Create docs/phase-checklist.md from guide 03 if missing, preserving prior progress. Put a minimal C# .NET 10 WPF proof and repeatable build, launch and test instructions under tests. Record the exact SDK and tools, Windows edition/version/architecture, CPU, RAM, storage and display scaling. Identify the actual low-spec target and second parent PC. Distinguish the development machine from the targets. Document any mismatch with Windows 11 x64.

Use an isolated Appwrite test project and two unrelated fictional families. Record endpoint, project ID and API version. Prove parent email sign-in and recovery through REST, then prove a separately restricted device can reconnect after restart without a parent session and cannot perform parent actions. Keep privileged keys server-side. If access is missing, finish the local proof and provide the precise setup or test still required.

In docs, record confirmed decisions and open questions separately. Cover one owner, one managed profile per installation, one identity per linked device, five-minute idle cutoff, local detail (30 days), cloud daily totals (90 days), diagnostics (7 days), restricted admin history (180 days), raw cloud history, receipt lifetime, maximum upload age and expired records. Define schedule verification and expiry, proposed at seven days maximum. Specify repeatable timing, CPU and private memory measurements against guide 01. Get owner input on unsettled limits before treating them as agreed.

Pass when a fresh build runs on the chosen PC, both identities work independently, and the required decisions and test setup are documented. Include exact reproduction commands and sanitized results.

Implement and run the checks. Update only verified boxes in docs/phase-checklist.md. Log date, build, tester, evidence and remaining issues. Separate automated results from real-PC checks. Finish with PASS, FAIL or BLOCKED, changed files, commands, measured results and any exact remaining steps. Never mark unrun tests passed. Stop before the next phase.
```

## Phase 1 · Build the desktop and tray lifecycle

```text
Goal: Complete SILO Windows native Phase 1 only. Build a native shell that opens quickly and closes predictably while a configured background agent keeps running.

Read README.md and the three guides in D:/Devs/project_silo/dec_26/assets/ (SILO_01_Blueprint.md, SILO_02_Project_Map.md, SILO_03_Phase_Checklist.md). Use guide 01 for scope, 02 for ownership and routing, and every Phase 1 item in 03 for acceptance. Inspect existing work and preserve unrelated changes. Verify Phase 0 has a recorded PASS in docs/phase-checklist.md before implementing this phase. If missing, report the unmet prerequisite. Keep this beta limited to monitoring and reminders. Use fictional test data and keep secrets out of source, logs and reports.

Create the WPF Desktop, Agent, Contracts and Windows projects in the locations from guide 02. Add repeatable Windows build and test commands. Route a fresh install to A1 Welcome with no collection, device identification or startup registration. Use a test fixture for a configured profile with startup enabled. Start one quiet agent per intended profile, restore its tray icon after Explorer restarts and focus the same dashboard on repeated tray or shortcut launches. Include Open SILO, Sync now and Exit background app. Clearly disable unavailable actions and explain what exiting does.

Use bounded local Windows named-pipe messages. Reject remote, wrong-user, oversized and unknown requests. Keep slow operations off the UI thread and cancel outstanding window requests on close. Test concurrent launches, Explorer restart, offline sign-out and shutdown.

Pass when ten open/close cycles leave exactly one agent on the configured profile, each immediate close finishes within one second under slow I/O, and a clean install still opens Welcome. Record timings, process counts and access test results.

Implement and run the checks. Update only verified boxes in docs/phase-checklist.md. Log date, build, tester, evidence and remaining issues. Separate automated results from real-PC checks. Finish with PASS, FAIL or BLOCKED, changed files, commands, measured results and any exact remaining steps. Never mark unrun tests passed. Stop before the next phase.
```

## Phase 2 · Create and authenticate a parent

```text
Goal: Complete SILO Windows native Phase 2 only. Deliver A1–A3 so a verified owner can create or return to exactly one family in the Windows app.

Read README.md and the three guides in D:/Devs/project_silo/dec_26/assets/ (SILO_01_Blueprint.md, SILO_02_Project_Map.md, SILO_03_Phase_Checklist.md). Use guide 01 for scope, 02 for ownership and routing, and every Phase 2 item in 03 for acceptance. Inspect existing work and preserve unrelated changes. Verify Phase 1 has a recorded PASS in docs/phase-checklist.md before implementing this phase. If missing, report the unmet prerequisite. Keep this beta limited to monitoring and reminders. Use fictional test data and keep secrets out of source, logs and reports.

Add the Application, Infrastructure and backend components as needed. Implement account creation, email verification and resend, parent sign-in, password recovery and return from email links. Handle an existing email, incorrect password, expired link and connection loss. On offline first launch offer Retry and Exit without exposing cached family data or starting collection.

Have the server create one family per verified new owner even on concurrent retries. Check membership on every protected request. Reject unrelated parents and device credentials for parent actions. Hold parent sessions only in dashboard memory. Cancel requests and clear private state on sign-out, close or expiry. Ignore late responses. Defer PC identification and device lookup until successful authentication. Leave a tested handoff for A4.

Pass when a new parent verifies, signs in, closes SILO and signs in again to the same family. Demonstrate that retries create no duplicate, an unrelated family cannot access it and no parent session survives close.

Implement and run the checks. Update only verified boxes in docs/phase-checklist.md. Log date, build, tester, evidence and remaining issues. Separate automated results from real-PC checks. Finish with PASS, FAIL or BLOCKED, changed files, commands, measured results and any exact remaining steps. Never mark unrun tests passed. Stop before the next phase.
```

## Phase 3 · Link the study laptop and demonstrate handover

```text
Goal: Complete SILO Windows native Phase 3 only. Complete the first two-PC demo with A4–A7, a minimal P1 Devices list and an empty C1 My day.

Read README.md and the three guides in D:/Devs/project_silo/dec_26/assets/ (SILO_01_Blueprint.md, SILO_02_Project_Map.md, SILO_03_Phase_Checklist.md). Use guide 01 for scope, 02 for ownership and routing, and every Phase 3 item in 03 for acceptance. Inspect existing work and preserve unrelated changes. Verify Phase 2 has a recorded PASS in docs/phase-checklist.md before implementing this phase. If missing, report the unmet prerequisite. Keep this beta limited to monitoring and reminders. Use fictional test data and keep secrets out of source, logs and reports.

After parent sign-in, show this installation, Windows profile and link status separately from family devices. Never scan the network or trust a matching PC name. Remember parent-only mode and require sign-in on return. It must create no child identity or activity. For child setup, confirm profile, friendly name, optional nickname, privacy notice and opt-in startup. Support Back, Cancel and a final review before linking.

Bind a rate-limited, expiring, single-use approval to the family and installation. Pass only that approval to the agent for exchange. Protect the restricted device credential under the chosen Windows user, outside SQLite. Verify independent access and server activation before clearing parent data and showing A7. Show truthful startup and collection states. Do not start tracking in this phase.

Test double clicks, expired or reused approval, wrong installation, lost replies, restart mid-setup, duplicate names, reinstall, another Windows user and a conflicting family. Resume the original request after fresh sign-in. Offer Open existing device or explicit owner-confirmed Recover link as appropriate. Preserve pending data separately during recovery. Never silently duplicate, transfer or reveal another family’s link.

Pass when the parent-only PC lists exactly one Study laptop, the rebooted laptop opens My day offline without a parent password, and Parent access requires fresh online authentication. Record the two-PC walkthrough.

Implement and run the checks. Update only verified boxes in docs/phase-checklist.md. Log date, build, tester, evidence and remaining issues. Separate automated results from real-PC checks. Finish with PASS, FAIL or BLOCKED, changed files, commands, measured results and any exact remaining steps. Never mark unrun tests passed. Stop before the next phase.
```

## Phase 4 · Measure active time offline

```text
Goal: Complete SILO Windows native Phase 4 only. Make My day useful without a network connection on a confirmed child profile. Add the Domain project for testable time rules.

Read README.md and the three guides in D:/Devs/project_silo/dec_26/assets/ (SILO_01_Blueprint.md, SILO_02_Project_Map.md, SILO_03_Phase_Checklist.md). Use guide 01 for scope, 02 for ownership and routing, and every Phase 4 item in 03 for acceptance. Inspect existing work and preserve unrelated changes. Verify Phase 3 has a recorded PASS in docs/phase-checklist.md before implementing this phase. If missing, report the unmet prerequisite. Keep this beta limited to monitoring and reminders. Use fictional test data and keep secrets out of source, logs and reports.

Let the agent alone write SQLite. Save each block and pending upload atomically with a stable ID. Count elapsed foreground app time in five-minute blocks using the agreed idle cutoff. Stop at lock, sleep or idle and resume only after observed activity. Test clock changes, reading, video playback and day boundaries. Avoid counting time while the agent was stopped.

Build C1–C2 with estimated active minutes, top apps, collection state, paged daily history and visible gaps distinct from zero usage. Test explicit exit, crash, offline restart, failed migration and full storage. At the proposed 100 MiB operational cap, clear eligible uploaded history first. If still full, pause visibly and preserve unsent reports.

Limit records to app names, duration, periods and essential health data. Inspect the database, logs and exports for titles, paths, files, URLs, messages, screenshots, clipboard contents, keystrokes and secrets. Exclude all of them. Verify parent-only and other Windows profiles remain untracked.

Pass when three active minutes in one app, two in another and ten locked minutes produce about five active minutes with the expected split. Restart offline and verify committed totals and pending blocks survive. Record observed values and explain any variance.

Implement and run the checks. Update only verified boxes in docs/phase-checklist.md. Log date, build, tester, evidence and remaining issues. Separate automated results from real-PC checks. Finish with PASS, FAIL or BLOCKED, changed files, commands, measured results and any exact remaining steps. Never mark unrun tests passed. Stop before the next phase.
```

## Phase 5 · Sync reports without double counting

```text
Goal: Complete SILO Windows native Phase 5 only. Deliver reliable uploads, parent reporting and device management across P1, P2, P4 and C3.

Read README.md and the three guides in D:/Devs/project_silo/dec_26/assets/ (SILO_01_Blueprint.md, SILO_02_Project_Map.md, SILO_03_Phase_Checklist.md). Use guide 01 for scope, 02 for ownership and routing, and every Phase 5 item in 03 for acceptance. Inspect existing work and preserve unrelated changes. Verify Phase 4 has a recorded PASS in docs/phase-checklist.md before implementing this phase. If missing, report the unmet prerequisite. Keep this beta limited to monitoring and reminders. Use fictional test data and keep secrets out of source, logs and reports.

Delay the first upload, then send small non-overlapping batches roughly every 15 minutes or on Sync now. Validate device identity and ownership on the server. Deduplicate by stable block identity and acknowledge each saved item. Clear only acknowledged pending items. Back off transient failures, handle expired credentials separately and isolate invalid items so valid reports progress.

Show device warnings, daily app totals, gaps, stale data and No report yet. Separate Last check-in from Usage reported through. Show network availability, server reachability, pending count, last successful upload and Blocking unavailable on the child PC. Prove family isolation for reads and writes and prevent sibling access.

Implement rename, confirmed revocation and separate confirmed history deletion. Explain offline delay. Stop collection when revocation arrives and require owner setup. Prevent stale queued reports from restoring deleted history. Implement and test local and server retention, late uploads, local cleanup and backup expiry against Phase 0 decisions.

Pass when a 12-minute upload whose receipt is lost still totals 12 minutes after retry, an offline restart catches up on reconnect, and replay after deletion restores nothing. Record client queue counts and server totals before and after each test.

Implement and run the checks. Update only verified boxes in docs/phase-checklist.md. Log date, build, tester, evidence and remaining issues. Separate automated results from real-PC checks. Finish with PASS, FAIL or BLOCKED, changed files, commands, measured results and any exact remaining steps. Never mark unrun tests passed. Stop before the next phase.
```

## Phase 6 · Deliver shared reminder schedules

```text
Goal: Complete SILO Windows native Phase 6 only. Complete P3, C1, C4 and P5 so both PCs show the same verified schedule and accurate delivery status.

Read README.md and the three guides in D:/Devs/project_silo/dec_26/assets/ (SILO_01_Blueprint.md, SILO_02_Project_Map.md, SILO_03_Phase_Checklist.md). Use guide 01 for scope, 02 for ownership and routing, and every Phase 6 item in 03 for acceptance. Inspect existing work and preserve unrelated changes. Verify Phase 5 has a recorded PASS in docs/phase-checklist.md before implementing this phase. If missing, report the unmet prerequisite. Keep this beta limited to monitoring and reminders. Use fictional test data and keep secrets out of source, logs and reports.

Let a parent choose weekdays, start, end and time zone, preview the next change and resolve conflicting edits. Version and sign schedules server-side. Use established libraries to verify the signature, target device, version and expiry before saving and acknowledging receipt. Reject altered, wrong-device, older and expired copies. Display the last verified schedule’s age offline and mark it expired at the agreed deadline. Handle no schedule, overnight periods, daylight saving changes, travel, sleep and missed syncs.

Distinguish Saved, Waiting for PC, Received and Failed. Show Reminders only on both dashboards and the next change on My day. Finish child settings, startup status, privacy details, version, safe diagnostics and Parent access. Show the signed-in parent account and return to the correct local view on sign-out. Test closing or signing out during a report load. No late response may restore private data or break the child link. Check keyboard navigation, visible focus, large text, high scaling and non-colour status cues.

Pass when a parent saves a 9 pm bedtime while the laptop is offline, sees Waiting for PC, then sees Received only after the laptop reconnects and accepts that version. Verify matching status on both PCs and a reminder at the expected time with apps and internet still available.

Implement and run the checks. Update only verified boxes in docs/phase-checklist.md. Log date, build, tester, evidence and remaining issues. Separate automated results from real-PC checks. Finish with PASS, FAIL or BLOCKED, changed files, commands, measured results and any exact remaining steps. Never mark unrun tests passed. Stop before the next phase.
```

## Phase 7 · Qualify the private beta

```text
Goal: Complete SILO Windows native Phase 7 only. Prepare a versioned Windows installer, a trusted manual upgrade path and a documented private beta decision.

Read README.md and the three guides in D:/Devs/project_silo/dec_26/assets/ (SILO_01_Blueprint.md, SILO_02_Project_Map.md, SILO_03_Phase_Checklist.md). Use guide 01 for scope, 02 for ownership and routing, and every Phase 7 item in 03 for acceptance. Inspect existing work and preserve unrelated changes. Verify Phase 6 has a recorded PASS in docs/phase-checklist.md before implementing this phase. If missing, report the unmet prerequisite. Keep this beta limited to monitoring and reminders. Use fictional test data and keep secrets out of source, logs and reports.

Under packaging, cover clean install, reinstall, upgrade, interrupted upgrade, recovery and uninstall. Verify startup registration is removed and local data handling is clearly offered. Document recovery from broken links and failed upgrades. Write a short family guide covering privacy, limitations, support, recovery and stopping collection. Inspect exported diagnostics for private activity.

Measure quiet startup, cold and warm launch, close under slow network, active collection and upload bursts on the agreed low-spec PC. Compare with guide 01 and approved changes. Starting targets are at most 100 MiB private memory and under 0.5% average CPU over ten settled minutes with the dashboard closed, useful local content within two seconds and close within one second. Run a real 24-hour soak and record memory trends, crashes, missing records and incorrect totals.

Repeat the full clean two-PC journey, including offline restart, reconnect, schedule receipt and fresh parent authentication. Repeat privacy and access checks from earlier phases and the original security specification referenced by guide 03. If that specification is unavailable, identify the missing coverage explicitly and leave that check open.

Obtain explicit owner approval before starting a seven-day household trial. Record issues without household activity and retest fixes on the release build. Report pending elapsed-time checks honestly. Prepare a go/no-go recommendation and record the owner’s actual decision separately.

Pass only after the full trial and required checks, with no unresolved crashes, data loss, privacy failures, sustained memory growth or startup/close blockers. Document remaining limitations. Do not claim approval without the owner’s decision or distribute the build automatically.

Implement and run the checks. Update only verified boxes in docs/phase-checklist.md. Log date, build, tester, evidence and remaining issues. Separate automated results from real-PC checks. Finish with PASS, FAIL or BLOCKED, changed files, commands, measured results and any exact remaining steps. Never mark unrun tests passed. Stop before the next phase.
```
