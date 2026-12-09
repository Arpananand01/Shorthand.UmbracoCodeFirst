using MySite.Models.DataTypes;
using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;

namespace MySite.Models.Elements;

// <snippet:image-block>
[UCFElementType("Image block", Icon = UmbracoIcons.Picture)]
[UCFFolderPath("Elements")]
public partial class ImageBlock {
    [UCFProperty("Image", ImagePickerDataType.Alias, Mandatory = true)]
    public partial MediaWithCrops? Image { get; }

    [UCFProperty("Caption", TextDataType.Alias, SortOrder = 1)]
    public partial string? Caption { get; }
}
// </snippet:image-block>

// <snippet:quote-block>
[UCFElementType("Quote block", Icon = UmbracoIcons.Quote)]
[UCFFolderPath("Elements")]
public partial class QuoteBlock {
    [UCFProperty("Quote", SummaryDataType.Alias, Mandatory = true)]
    public partial string? Quote { get; }

    [UCFProperty("Author", TextDataType.Alias, SortOrder = 1)]
    public partial string? Author { get; }
}
// </snippet:quote-block>

// <snippet:block-settings>
// Used as the settings model of content blocks: editors pick an accent color per block.
[UCFElementType("Block settings", Icon = UmbracoIcons.Settings)]
[UCFFolderPath("Elements")]
public partial class BlockSettings {
    [UCFProperty("Background", AccentColorDataType.Alias)]
    public partial ColorPickerValueConverter.PickedColor? Background { get; }
}
// </snippet:block-settings>

// <snippet:two-columns>
// A layout block for the Block Grid. It has no properties; its areas hold other blocks.
[UCFElementType("Two columns", Icon = UmbracoIcons.Layout)]
[UCFFolderPath("Elements")]
public partial class TwoColumns;
// </snippet:two-columns>

// <snippet:hero>
[UCFElementType("Hero", Icon = UmbracoIcons.Mountain)]
[UCFFolderPath("Elements")]
public partial class Hero {
    [UCFProperty("Heading", HeadingDataType.Alias, Mandatory = true)]
    public partial string? Heading { get; }

    [UCFProperty("Introduction", SummaryDataType.Alias, SortOrder = 1)]
    public partial string? Introduction { get; }

    [UCFProperty("Image", ImagePickerDataType.Alias, SortOrder = 2)]
    public partial MediaWithCrops? Image { get; }
}
// </snippet:hero>

// <snippet:site-settings>
// AllowInLibrary lets editors create Site settings elements in the element library and pick one.
[UCFElementType("Site settings", Icon = UmbracoIcons.Settings, AllowInLibrary = true)]
[UCFFolderPath("Elements")]
public partial class SiteSettings {
    [UCFProperty("Site name", TextDataType.Alias, Mandatory = true)]
    public partial string? SiteName { get; }

    [UCFProperty("Contact email", EmailDataType.Alias, SortOrder = 1)]
    public partial string? ContactEmail { get; }
}
// </snippet:site-settings>
