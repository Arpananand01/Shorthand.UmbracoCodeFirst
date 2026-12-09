using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.PropertyEditors;
using Umbraco.Cms.Core.Models.Blocks;

namespace MyProject.Models;

// <snippet:block-elements>
[UCFElementType("Text Block")]
[UCFFolderPath("Blocks")]
public partial class TextBlock {
    [UCFProperty("Text", LongTextDataType.Alias)]
    public partial string? Text { get; }
}

[UCFElementType("Block Appearance")]
[UCFFolderPath("Blocks")]
public partial class BlockAppearance {
    [UCFProperty("Hide On Mobile", ToggleDataType.Alias)]
    public partial bool HideOnMobile { get; }
}
// </snippet:block-elements>

// <snippet:block-list>
[UCFDataType("Page Blocks", typeof(UmbracoEditors.BlockList), typeof(PageBlocksConfiguration))]
public partial class PageBlocksDataType;

public sealed class PageBlocksConfiguration : UmbracoEditors.BlockList.Configuration {
    public PageBlocksConfiguration() {
        BlockTypes = [
            new(typeof(TextBlock)) {
                Settings = new(typeof(BlockAppearance)),
                Label = "Text",
                IconColor = "#1b264f",
                EditorSize = "medium",
            },
            new(typeof(Hero)) {
                Label = "Hero",
            },
        ];
        ValidationRange = new() { Min = 1, Max = 20 };
        UseLiveEditing = true;
    }
}
// </snippet:block-list>

// <snippet:block-grid>
[UCFDataType("Page Grid", typeof(UmbracoEditors.BlockGrid), typeof(PageGridConfiguration))]
public partial class PageGridDataType;

public sealed class PageGridConfiguration : UmbracoEditors.BlockGrid.Configuration {
    public PageGridConfiguration() {
        GridColumns = 12;
        Groups = [new("text", "Text"), new("layout", "Layout")];
        BlockTypes = [
            new(typeof(TextBlock)) {
                GroupAlias = "text",
                AllowAtRoot = true,
                AllowInAreas = true,
                ColumnSpans = [6, 12],
            },
            new(typeof(Hero)) {
                GroupAlias = "layout",
                AllowAtRoot = true,
                AreaGridColumns = 12,
                Areas = [
                    new("main") {
                        ColumnSpan = 8,
                        RowSpan = 1,
                        CreateLabel = "Add content",
                        SpecifiedAllowance = [
                            new() { GroupAlias = "text" },
                            new() { Element = new(typeof(Quote)), MaxAllowed = 2 },
                        ],
                    },
                    new("aside") { ColumnSpan = 4, MaxAllowed = 3 },
                ],
            },
            new(typeof(Quote)) { GroupAlias = "text", AllowInAreas = true },
        ];
    }
}
// </snippet:block-grid>

// <snippet:single-block>
[UCFDataType("Page Banner", typeof(UmbracoEditors.SingleBlock), typeof(PageBannerConfiguration))]
public partial class PageBannerDataType;

public sealed class PageBannerConfiguration : UmbracoEditors.SingleBlock.Configuration {
    public PageBannerConfiguration() {
        BlockTypes = [new(typeof(Hero))];
        UseInlineEditingAsDefault = true;
    }
}
// </snippet:single-block>

// <snippet:rich-text>
[UCFDataType("Body Text", typeof(UmbracoEditors.RichTextEditor), typeof(BodyTextConfiguration))]
public partial class BodyTextDataType;

public sealed class BodyTextConfiguration : UmbracoEditors.RichTextEditor.Configuration {
    public BodyTextConfiguration() {
        // The base class starts from Umbraco's default toolbar and extensions; adjust them here.
        BlockTypes = [new(typeof(Quote)) { DisplayInline = true }];
        Extensions?.Add(TiptapExtension.WordCount);
        ToolbarRows?[0][1].Remove(TiptapToolbar.Underline);
        StatusbarGroups = [[TiptapStatusbar.WordCount]];
        EditorDimensions = new() { Height = 400 };
        StylesheetPaths = ["/css/editor.css"];
        MaxImageSize = 1200;
    }
}
// </snippet:rich-text>

// <snippet:element-picker>
[UCFDataType("Site Settings Picker", typeof(UmbracoEditors.ElementPicker), typeof(SiteSettingsPickerConfiguration))]
public partial class SiteSettingsPickerDataType;

public sealed class SiteSettingsPickerConfiguration : UmbracoEditors.ElementPicker.Configuration {
    public SiteSettingsPickerConfiguration() {
        MaxNumber = 1;
        Filter = [Hero.ModelTypeAlias];
    }
}
// </snippet:element-picker>

// <snippet:block-usage>
[UCFDocument("Content Page")]
public partial class ContentPage {
    [UCFProperty("Blocks", PageBlocksDataType.Alias)]
    public partial BlockListModel? Blocks { get; }

    [UCFProperty("Grid", PageGridDataType.Alias)]
    public partial BlockGridModel? Grid { get; }

    [UCFProperty("Banner", PageBannerDataType.Alias)]
    public partial BlockListItem? Banner { get; }
}
// </snippet:block-usage>
