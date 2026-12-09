namespace Shorthand.UmbracoCodeFirst.Backoffice.Cleanup;

public sealed record CodeFirstCleanupItem(
    string Kind,
    string Alias,
    string Name,
    string? ParentAlias = null,
    string? ParentKind = null) {
    /// <summary>
    /// Identifies the item in a cleanup selection. It is built from the kind, the parent kind, the parent alias
    /// and the alias, so it stays the same between a preview and the cleanup that follows it.
    /// </summary>
    public string Key => $"{Kind}:{ParentKind}:{ParentAlias}:{Alias}";
}
