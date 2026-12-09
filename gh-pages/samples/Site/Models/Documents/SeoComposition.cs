// <snippet:seo-composition>
using MySite.Models.DataTypes;
using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace MySite.Models.Documents;

[UCFDocument("SEO", Icon = UmbracoIcons.Search, Variations = "Culture")]
[UCFFolderPath("Compositions")]
[UCFDescription("Search engine fields shared by every page type.")]
public partial class SeoComposition {
    [UCFProperty("SEO title", TextDataType.Alias, Variations = "Culture")]
    [UCFDescription("Shown in the browser tab and in search results. Defaults to the page title.")]
    [SeoTab]
    public partial string? SeoTitle { get; }

    [UCFProperty("SEO description", SummaryDataType.Alias, SortOrder = 1, Variations = "Culture")]
    [SeoTab]
    public partial string? SeoDescription { get; }

    // <snippet:canonical-url>
    [UCFProperty("Canonical URL", TextDataType.Alias, SortOrder = 2)]
    [UCFDescription("Only set this when the page is a copy of a page somewhere else.")]
    [AbsoluteUrlValidation]
    [SeoTab]
    public partial string? CanonicalUrl { get; }
    // </snippet:canonical-url>
}
// </snippet:seo-composition>
