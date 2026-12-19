# SILO · Windows Native App

SILO is a planned Windows app for families who want to understand screen time and agree on device schedules. A parent manages linked PCs. Each child can see their own app usage, schedule and last successful upload.

**Status — Phase 1 native shell.** See the [Windows build, test commands and verification record](docs/phase-1.md). The remaining product flows below describe the planned beta. Account actions and sync are disabled in the shell. There is no installer yet.

## First launch

1. Open SILO under the Windows profile that will use this PC.
2. Create a parent account or sign in as a parent inside the Windows app.
3. Once signed in, check the detected PC name, Windows profile and existing family devices.
4. Choose **Parent access only** to review family devices without tracking this PC, or **Set up for a child** to link it.
5. For a child PC, review the device name, information collected and startup preference. Confirm the link. SILO should end the parent session before handing the PC to the child.

After setup, the child should be able to open **My day** without a parent password. A parent can sign in again to manage the family. The initial scope is one owner per family and one managed Windows profile per installation.

## What the beta should do

- Start quietly at Windows sign-in when enabled. Closing the dashboard leaves the background app running.
- Estimate active time for each foreground app. Show gaps when the computer sleeps, locks or stops reporting.
- Save summaries locally and send pending reports to Appwrite when connected. Retrying an upload must never double the total.
- Show when the PC last checked in and how current its reports are.
- Display weekly schedules and reminders. Blocking applications or internet access is outside this beta.

## Planned components

| Component | Responsibility |
| --- | --- |
| C# and .NET | Windows application and background agent |
| WPF and MVVM | On-demand dashboard with separate parent and child views |
| Windows named pipes | Local requests between the dashboard and agent |
| SQLite | Activity summaries, schedules and pending uploads |
| Appwrite Auth, database and functions | Parent sign-in, device enrollment, family permissions and cloud reports |

Start by validating .NET 10, WPF and SQLite on a low-spec Windows 11 x64 test PC. Measure resource use before committing to the baseline.

## Development order

1. Test the Windows toolchain, quiet startup and isolated Appwrite sessions.
2. Build the native dashboard, tray application and parent sign-in.
3. Demonstrate linking a child PC and reopening it after a restart.
4. Add offline collection, reliable uploads and parent review.
5. Add schedule reminders, packaging, recovery tests and a private household trial.

For the first demo, sign in on two PCs, link only one as a child device, restart it and confirm the parent sees exactly one linked device.

## Privacy and development data

Use fictional test families. Keep parent sessions in memory and keep privileged Appwrite keys on the server. Never commit credentials, signing keys, real activity databases, logs or exports. Keep sanitized configuration examples and database migrations in version control.

Do not collect keystrokes, screenshots, messages, clipboard contents, browser history, document paths or window titles. Avoid real account or household details in issues and test reports.

## License

See [LICENSE](LICENSE) for the custom SILO Commercial Source Publication License. This is a source-available project with a commercial publication requirement.

Commercial users must publicly release the complete source of the product or service using SILO, even if SILO itself is unchanged. This includes internal commercial use and hosted services. Publishing only a patch, the upstream SILO repository or a compiled installer is insufficient for a larger integrated product.

Keep personal information and secrets private. Independent third-party components retain their own licenses. Review the full terms before adopting SILO.
