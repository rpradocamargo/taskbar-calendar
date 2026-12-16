# Privacy

Better Meeting Notifications does not collect personal data and has no servers. Nothing is sent to the developer.

- **Your calendars.** The app downloads the calendars you add, directly from their provider (for example Google) to your PC, over https, to show your meetings and notify you. With a Google account, access is read-only.
- **What is stored.** `%APPDATA%\BetterMeetingNotifications\settings.json` holds your choices, the names and colors of your calendars and, for a Google account, its email address. Calendar links, the Google sign-in and the client secret in it are encrypted with Windows DPAPI for your user account.
- **What is not stored.** Meeting titles, times and links stay in memory and are gone when the app closes. The local log (`log.txt`) contains none of them.
- **What is shared.** Nothing. No telemetry, no analytics, no ads, no sale or transfer of data. Google user data is used only to show your meetings on your PC, in line with the Google API Services User Data Policy, including its Limited Use requirements.
- **Deleting your data.** Remove a calendar in the app and its link or sign-in is deleted; for a Google account the access is also revoked at Google. Uninstalling the Store version deletes everything. You can also revoke access at https://myaccount.google.com/permissions.
- **Links.** Join, Google Calendar, GitHub and Donate open your browser only when you click them. Those sites have their own privacy policies.

Questions: open an issue at https://github.com/rpradocamargo/better-meeting-notifications/issues
