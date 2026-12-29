# Privacy

Last updated: December 29, 2026

Taskbar Calendar does not collect personal data and has no servers. Nothing is sent to the developer.

- **Your calendars.** The app downloads the calendars you add, directly from their provider (for example Google) to your PC, over https, to show your meetings and notify you. With a Google account, the app asks for read-only access to the list of your calendars and to their events, and to nothing else.
- **What is stored.** `%APPDATA%\TaskbarCalendar\settings.json` holds your choices, the names and colors of your calendars and, for a Google account, its email address. Calendar links and the Google sign-in are encrypted with Windows DPAPI for your user account.
- **What is not stored.** Meeting titles, times and links stay in memory and are gone when the app closes. The local log (`log.txt`) contains none of them.
- **What is shared.** Nothing. No telemetry, no analytics, no ads, no sale or transfer of data. Google user data is used only to show your meetings on your PC, in line with the Google API Services User Data Policy, including its Limited Use requirements.
- **Deleting your data.** Remove a calendar in the app and its link or sign-in is deleted; for a Google account the access is also revoked at Google. Uninstalling the Store version deletes everything. You can also revoke access at https://myaccount.google.com/permissions.
- **Updates.** The version from GitHub also asks GitHub for new versions and downloads them, which shows GitHub your IP address, as any download does. You can turn this off in the settings. The Store version is updated by Microsoft Store.
- **Links.** Join, Google Calendar, GitHub and Donate open your browser only when you click them. Those sites have their own privacy policies.

## How your data is protected

These security measures protect your Google user data and other sensitive data:

- **Encrypted in transit.** The app talks to Google only over https (TLS) and refuses any connection that is not encrypted.
- **Encrypted at rest.** The Google sign-in token and calendar links are encrypted on your PC with Windows DPAPI. Only your Windows user account on that PC can decrypt them.
- **Kept in memory only.** Meeting details and short-lived Google access tokens are never written to disk.
- **Secure sign-in.** You sign in on Google's own page in your browser, using OAuth 2.0 with PKCE. The app never sees your password.
- **Least access.** Access to Google Calendar is read-only. The app cannot create, change or delete anything in your calendars.
- **No outside access.** The app has no servers, so neither the developer nor anyone else receives your Google data. The settings file sits in your Windows user folder, protected by Windows file permissions.

Questions: open an issue at https://github.com/rpradocamargo/taskbar-calendar/issues
