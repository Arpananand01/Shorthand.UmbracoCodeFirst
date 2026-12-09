using Shorthand.UmbracoCodeFirst.Backoffice.Cleanup;

namespace Shorthand.UmbracoCodeFirst.Backoffice.Contracts;

public interface ICodeFirstCleanupService {
    Task<CodeFirstCleanupResponse> PreviewAsync();

    /// <summary>
    /// Removes every item in a fresh cleanup preview.
    /// </summary>
    Task<CodeFirstCleanupResult> ApplyAsync();

    /// <summary>
    /// Removes the selected items that are still obsolete in a fresh cleanup preview. A key that no longer
    /// matches an obsolete item is reported as skipped instead of removed.
    /// </summary>
    /// <param name="selectedKeys">The <see cref="CodeFirstCleanupItem.Key"/> values of the items to remove.</param>
    Task<CodeFirstCleanupResult> ApplyAsync(IEnumerable<string> selectedKeys);
}
