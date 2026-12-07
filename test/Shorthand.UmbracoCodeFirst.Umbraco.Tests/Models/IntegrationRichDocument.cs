using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Tests.Models;

[UCFDocument("Integration Rich Document", Alias = "integrationRichDocument", Icon = UmbracoIcons.Document)]
[UCFDescription("Initial rich document description")]
[UCFFolderPath("Integration/Rich")]
public partial class IntegrationRichDocument {
    [UCFProperty("Headline", IntegrationTextDataType.Alias, Alias = "headline", SortOrder = 0, Mandatory = true)]
    [UCFDescription("Initial headline description")]
    [UCFGroup("Content", 0, Alias = "content")]
    [UCFTab("Details", 0, Alias = "details")]
    [UCFValidation(@"^.{3,}$", "Headline must contain at least three characters.")]
    public string Headline { get; } = string.Empty;

    [UCFProperty("Count", IntegrationIntegerDataType.Alias, Alias = "count", SortOrder = 1, LabelOnTop = true)]
    [UCFGroup("Content", 0, Alias = "content")]
    public int Count { get; }
}
