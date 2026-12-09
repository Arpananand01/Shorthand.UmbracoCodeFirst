namespace Shorthand.UmbracoCodeFirst.Backoffice.Cleanup;

/// <summary>
/// The items to remove, as the <see cref="CodeFirstCleanupItem.Key"/> values from a cleanup preview.
/// </summary>
public sealed record CodeFirstCleanupRequest(
    IReadOnlyList<string> Keys);
