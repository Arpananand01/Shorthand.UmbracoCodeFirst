using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.DataTypes;
using Umbraco.Cms.Core.Strings;

namespace Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.Elements;

[UCFElementType("Content block", AllowInLibrary = true, Icon = UmbracoIcons.Document)]
public partial class ContentBlock {
    [UCFProperty("Content",
        UmbracoBlogRichTextDataType.Alias,
        LabelOnTop = true)]
    public partial IHtmlEncodedString? Content { get; }
}
