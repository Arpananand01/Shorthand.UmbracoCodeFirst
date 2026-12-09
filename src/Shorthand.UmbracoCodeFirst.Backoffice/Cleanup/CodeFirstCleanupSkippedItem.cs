namespace Shorthand.UmbracoCodeFirst.Backoffice.Cleanup;

/// <summary>
/// A selected item that the cleanup left in place. <see cref="Item"/> is <see langword="null"/> when the key no
/// longer matches an obsolete item.
/// </summary>
public sealed record CodeFirstCleanupSkippedItem(
    string Key,
    CodeFirstCleanupItem? Item,
    string Reason);
