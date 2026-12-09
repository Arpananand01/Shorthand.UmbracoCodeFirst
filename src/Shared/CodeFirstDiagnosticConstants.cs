namespace Shorthand.UmbracoCodeFirst;

/// <summary>
/// Shared constants for code-first diagnostic infrastructure.
/// </summary>
/// <remarks>
/// This file is shared between the Analyzers and SourceGenerators projects via linked compilation.
/// </remarks>
internal static class CodeFirstDiagnosticConstants {
    /// <summary>
    /// Base URL for diagnostic documentation on the documentation site (gh-pages/docs/analyzers).
    /// </summary>
    internal const string DocumentationBaseUrl =
        "https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers";

    /// <summary>
    /// Returns the documentation page for a diagnostic, e.g. <c>.../docs/analyzers/ucf100</c> for UCF100.
    /// </summary>
    internal static string HelpLinkUri(string diagnosticId) =>
        DocumentationBaseUrl + "/" + diagnosticId.ToLowerInvariant();
}
