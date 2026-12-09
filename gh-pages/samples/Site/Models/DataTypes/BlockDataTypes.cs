using MySite.Models.Elements;
using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.PropertyEditors;

namespace MySite.Models.DataTypes;

// <snippet:content-blocks-data-type>
[UCFDataType("Content blocks", typeof(UmbracoEditors.BlockList), typeof(ContentBlocksConfiguration))]
[UCFFolderPath("My Site/Blocks")]
public partial class ContentBlocksDataType;

public sealed class ContentBlocksConfiguration : UmbracoEditors.BlockList.Configuration {
    public ContentBlocksConfiguration() {
        BlockTypes = [
            // Reference an element by its class...
            new CodeFirstBlockType(typeof(ContentBlock)) {
                Settings = new CodeFirstElementReference(typeof(BlockSettings)),
                Label = "Text",
                EditorSize = "medium",
            },
            new CodeFirstBlockType(typeof(ImageBlock)) { Label = "Image", IconColor = "#1b264f" },
            // ...or by its generated alias constant.
            new CodeFirstBlockType(QuoteBlock.ModelTypeAlias) { Label = "Quote", BackgroundColor = "#f4f1ea" },
        ];
        MaxItems = 30;
        UseLiveEditing = true;
        CreateModalSize = "medium";
    }
}
// </snippet:content-blocks-data-type>

// <snippet:page-grid-data-type>
[UCFDataType("Page grid", typeof(UmbracoEditors.BlockGrid), typeof(PageGridConfiguration))]
[UCFFolderPath("My Site/Blocks")]
public partial class PageGridDataType;

public sealed class PageGridConfiguration : UmbracoEditors.BlockGrid.Configuration {
    public PageGridConfiguration() {
        GridColumns = 12;
        Groups = [
            new CodeFirstBlockGroup("content", "Content"),
            new CodeFirstBlockGroup("layout", "Layout"),
        ];
        BlockTypes = [
            new CodeFirstBlockType(typeof(TwoColumns)) {
                GroupAlias = "layout",
                AllowAtRoot = true,
                ColumnSpans = [12],
                AreaGridColumns = 12,
                Areas = [
                    new CodeFirstBlockArea("left") { ColumnSpan = 6, RowSpan = 1 },
                    new CodeFirstBlockArea("right") {
                        ColumnSpan = 6,
                        RowSpan = 1,
                        SpecifiedAllowance = [
                            new CodeFirstBlockAreaPermission { Element = new(typeof(ImageBlock)), MaxAllowed = 1 },
                        ],
                    },
                ],
            },
            new CodeFirstBlockType(typeof(ContentBlock)) {
                GroupAlias = "content",
                AllowAtRoot = true,
                AllowInAreas = true,
                ColumnSpans = [6, 12],
            },
            new CodeFirstBlockType(typeof(ImageBlock)) {
                GroupAlias = "content",
                AllowAtRoot = true,
                AllowInAreas = true,
                ColumnSpans = [6, 12],
            },
        ];
    }
}
// </snippet:page-grid-data-type>

// <snippet:hero-data-type>
[UCFDataType("Hero block", typeof(UmbracoEditors.SingleBlock), typeof(HeroConfiguration))]
[UCFFolderPath("My Site/Blocks")]
public partial class HeroDataType;

public sealed class HeroConfiguration : UmbracoEditors.SingleBlock.Configuration {
    public HeroConfiguration() {
        BlockTypes = [new CodeFirstBlockType(typeof(Hero))];
        UseInlineEditingAsDefault = true;
    }
}
// </snippet:hero-data-type>

// <snippet:site-settings-picker-data-type>
[UCFDataType("Site settings picker", typeof(UmbracoEditors.ElementPicker), typeof(SiteSettingsPickerConfiguration))]
[UCFFolderPath("My Site")]
public partial class SiteSettingsPickerDataType;

public sealed class SiteSettingsPickerConfiguration : UmbracoEditors.ElementPicker.Configuration {
    public SiteSettingsPickerConfiguration() {
        MaxNumber = 1;
        Filter = [SiteSettings.ModelTypeAlias];
    }
}
// </snippet:site-settings-picker-data-type>
