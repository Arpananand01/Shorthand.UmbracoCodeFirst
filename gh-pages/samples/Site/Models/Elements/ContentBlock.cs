// <snippet:content-block>
using MySite.Models.DataTypes;
using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Strings;

namespace MySite.Models.Elements;

[UCFElementType("Content block", Icon = UmbracoIcons.Document)]
[UCFFolderPath("Elements")]
[UCFDescription("A block of formatted text.")]
public partial class ContentBlock {
    [UCFProperty("Text", RichTextDataType.Alias, Mandatory = true, LabelOnTop = true)]
    public partial IHtmlEncodedString? Text { get; }
}
// </snippet:content-block>
