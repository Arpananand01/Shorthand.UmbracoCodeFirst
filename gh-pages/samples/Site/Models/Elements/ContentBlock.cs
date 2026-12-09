// <snippet:content-block>
using MySite.Models.DataTypes;
using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace MySite.Models.Elements;

[UCFElementType("Content block", Icon = UmbracoIcons.Document)]
[UCFFolderPath("Elements")]
[UCFDescription("A block of formatted text.")]
public partial class ContentBlock {
    [UCFProperty("Text", RichTextDataType.Alias, Mandatory = true, LabelOnTop = true)]
    public partial string? Text { get; }
}
// </snippet:content-block>
