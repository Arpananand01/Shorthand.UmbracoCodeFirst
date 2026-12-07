using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Umbraco.Models.DataTypes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Models.DocumentTypes;

[UCFDocument(
    "SEO Composite",
    Icon = UmbracoIcons.Document)]
[UCFFolderPath("Compositions")]
public partial class SeoComposite {
    [UCFProperty(
        "SEO Title",
        CodeFirstTextDataType.Alias,
        Alias = "seoCompositeTitle",
        SortOrder = 0,
        Mandatory = true,
        LabelOnTop = true)]
    [UCFGroup("SEO", Alias = "seoCompositeGroup")]
    public partial string SeoCompositeTitle { get; }
}
