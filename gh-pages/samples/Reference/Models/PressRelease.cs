using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:history-cleanup>
// Keep every version for a week, then the latest version of each day for three months.
[UCFDocument("Press Release")]
[UCFHistoryCleanup(KeepAllVersionsNewerThanDays = 7, KeepLatestVersionPerDayForDays = 90)]
public partial class PressRelease;

// Never clean up old versions of legal notices.
[UCFDocument("Legal Notice")]
[UCFHistoryCleanup(PreventCleanup = true)]
public partial class LegalNotice;

// Use the global settings, and keep it that way even if someone changes it in the backoffice.
[UCFDocument("Landing Page")]
[UCFHistoryCleanup]
public partial class LandingPage;
// </snippet:history-cleanup>
