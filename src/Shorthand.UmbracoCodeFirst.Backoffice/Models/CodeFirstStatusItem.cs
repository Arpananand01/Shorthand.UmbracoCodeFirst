namespace Shorthand.UmbracoCodeFirst.Backoffice.Models;

public sealed record CodeFirstStatusItem(
    string Kind,
    string Alias,
    string Name,
    string Folder,
    string? Description,
    string? Icon,
    bool AllowAsRoot,
    bool AllowInLibrary,
    string? DefaultTemplateAlias,
    IReadOnlyList<string> AllowedTemplateAliases,
    IReadOnlyList<string> AllowedChildAliases,
    string? Variations,
    CodeFirstCollectionStatus? Collection,
    IReadOnlyList<string> CompositionAliases,
    IReadOnlyList<CodeFirstStatusLayoutItem> Groups,
    IReadOnlyList<CodeFirstStatusLayoutItem> Tabs,
    string? EditorAlias,
    string? EditorUiAlias,
    bool IsElement,
    int PropertyCount,
    string Status,
    string? Message,
    string? BackofficeUrl,
    IReadOnlyList<CodeFirstStatusProperty> Properties) {
    public string? GeneratedSourceId { get; init; }

    public CodeFirstLanguageStatus? Language { get; init; }

    /// <summary>The declared settings of a webhook. Its URL and headers come from configuration and are never exposed.</summary>
    public CodeFirstWebhookStatus? Webhook { get; init; }

    /// <summary>The declared history cleanup settings of a document type, or null when Umbraco's value is left alone.</summary>
    public CodeFirstHistoryCleanupStatus? HistoryCleanup { get; init; }
}

public sealed record CodeFirstCollectionStatus(bool List, bool Grid, int PageSize);

public sealed record CodeFirstLanguageStatus(bool IsDefault, bool IsMandatory, string? FallbackIsoCode);

public sealed record CodeFirstWebhookStatus(
    IReadOnlyList<string> Events,
    IReadOnlyList<string> ContentTypeAliases,
    bool Enabled);

public sealed record CodeFirstHistoryCleanupStatus(
    bool PreventCleanup,
    int? KeepAllVersionsNewerThanDays,
    int? KeepLatestVersionPerDayForDays);
