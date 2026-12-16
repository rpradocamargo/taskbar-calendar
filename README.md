<p align="center"><img src="ui/logo.png" width="96" alt=""></p>

<h1 align="center">Better Meeting Notifications</h1>

<p align="center">Your next meeting on the Windows 11 taskbar, with a notification before it starts and a Join button.</p>

<p align="center">
  <img src="docs/taskbar.png" width="720" alt="Next meeting with countdown on the Windows 11 taskbar and the list of upcoming meetings above it">
</p>

<p align="center">
  <img src="docs/window-dark.png" width="330" alt="Settings window, dark theme">
  <img src="docs/window-light.png" width="330" alt="Settings window, light theme">
</p>

A free, open-source meeting reminder for Windows 11 that works with Google Calendar and any iCal link. One 280 KB program,
no runtime to install, about 35 MB of memory in the background.

- **Taskbar:** title, countdown and start time in the empty space at the left. Amber from 10 minutes before, green while in progress.
- **Notification:** a small card before each meeting with a Join button. You choose when (from 15 minutes before to the moment it starts, or never). It doesn't take the keyboard focus and waits while a full-screen app or presentation is running.
- **Click the taskbar item:** your meetings for the next 14 days, with a join button for Google Meet, Zoom, Teams and Webex.
- **Several accounts:** switch calendars on and off, and choose whether the taskbar follows one calendar or all of them.
- **Right-click:** join, refresh, choose the calendar, settings, quit.
- **10 languages**, dark and light theme.

All-day events and meetings you declined are left out.

## Connect calendars

- **Google:** click *Connect Google*, choose your account in the browser and allow access. Access is read-only. Repeat for each account.
  A company administrator can block apps that Google hasn't verified.
- **Any other calendar:** click *Add link* and paste its https iCal (ICS) address.

> [!NOTE]
> **Google may show a warning when you connect.** Google is still to verify this app, so for now you may see *"Google hasn't verified this app"*.
> To continue, click **Advanced**, then **Go to Better Meeting Notifications**. If in doubt, check the source code first: the sign-in and everything
> the app reads from Google is in [`src/Google.cs`](src/Google.cs), and access is read-only. The warning goes away once Google verifies the app,
> which can take from a few weeks to several months. Until then, Google also limits the app to 100 users in total.

## Install

Requires 64-bit Windows 11. Download `BetterMeetingNotifications.exe` from
[Releases](https://github.com/rpradocamargo/better-meeting-notifications/releases) and run it. It isn't code-signed, so Windows
may say *"Windows protected your PC"*: click **More info**, then **Run anyway**. You can compare it with the `.sha256` file next to it.

Or build it yourself. The build uses the C# compiler included in Windows; there are no third-party libraries:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1          # add -Test to run the tests
powershell -ExecutionPolicy Bypass -File .\install.ps1        # installs for your user and starts with Windows
powershell -ExecutionPolicy Bypass -File .\install.ps1 -Uninstall -RemoveSettings
```

Your own build needs your own Google registration for *Connect Google*: put a "Desktop app" OAuth client ID and secret in
`google-client.txt`, one per line. Calendar links work without it.

## Security

- Calendar links and the Google sign-in are encrypted with Windows DPAPI for your user account, in `%APPDATA%\BetterMeetingNotifications\settings.json`. Programs running as you could still decrypt them.
- It only contacts Google and the calendar links you add, over https. No telemetry and no automatic updates.
- Details: [PRIVACY.md](PRIVACY.md).
- Meeting details stay in memory. The log (`log.txt`, same folder) has no links, tokens or meeting titles.
- Join opens only https links of the known meeting providers.
- No admin rights and no code injected into Explorer. The widget is a child window of the taskbar, positioned using accessibility data.

## Limits

- Primary monitor only. With left-aligned taskbar icons it sits beside the notification area instead.
- It hides when open apps leave less than about 90 pixels free.
- Microsoft offers no official way to add taskbar items, so a Windows update could move or hide it.
- Calendars refresh every 5 minutes. Google may take longer to update calendar links after a change.

## Support the project

[Donate with PayPal](https://www.paypal.com/donate/?hosted_button_id=7V8NP5HAPYMB6)

Not affiliated with Google, Microsoft, Zoom or Cisco. Their names are trademarks of their owners.

## License

[MIT](LICENSE)
