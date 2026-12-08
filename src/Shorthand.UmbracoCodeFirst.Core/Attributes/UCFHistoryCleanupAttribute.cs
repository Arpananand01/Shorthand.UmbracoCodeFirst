namespace Shorthand.UmbracoCodeFirst.Attributes;

/// <summary>
/// Configures how Umbraco cleans up old content versions of a code-first document type, overriding the global
/// content version cleanup settings.
/// </summary>
/// <remarks>
/// Without this attribute the document type's history cleanup setting is left as it is in Umbraco, so it can be
/// managed in the backoffice. With it, code first owns all three values: an unset day value means "use the global
/// setting", so an attribute without arguments resets the document type to the global settings.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class UCFHistoryCleanupAttribute : Attribute {
    /// <summary>Gets or sets whether old versions of this document type are never cleaned up.</summary>
    /// <remarks>When <see langword="true"/>, the day values are ignored.</remarks>
    public bool PreventCleanup { get; set; }

    /// <summary>
    /// Gets or sets for how many days all versions are kept. Leave it unset to use the global setting.
    /// </summary>
    public int KeepAllVersionsNewerThanDays { get; set; }

    /// <summary>
    /// Gets or sets for how many days the latest version of each day is kept. Leave it unset to use the global
    /// setting.
    /// </summary>
    public int KeepLatestVersionPerDayForDays { get; set; }
}
