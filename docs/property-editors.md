# Property editor metadata

The built-in Umbraco property-editor catalog is maintained in
[`umbraco-property-editors.json`](../src/Shorthand.UmbracoCodeFirst.Core/PropertyEditors/umbraco-property-editors.json).
It is the single metadata source for:

- generated `UmbracoEditors` aliases, UI aliases, descriptions, return types, and documentation links;
- generated typed `UmbracoEditors.<Editor>.Configuration` base classes for editors whose settings
  are described in the catalog;
- analyzer validation of Data Type editor aliases;
- analyzer checks that a code-first property's CLR type is compatible with the editor's documented
  return type.

The source generator consumes the file as an `AdditionalFiles` input and emits
`UmbracoEditors.g.cs`. Do not edit the generated file. Add or update an entry in the JSON catalog,
then rebuild.

Each entry has a stable `id`, display `name`, `description`, schema `alias`, `uiAlias`,
documented `returnType`, `documentationUrl`, and a `configuration.properties` array. The array is
empty for editors with no documented Data Type options. Supported configuration property types are
`string`, `bool`, `int`, `decimal`, `string[]`, `stringCollection`, `int[]`, `decimal[]`, `json`,
and the record-backed `colorPickerItems`, `imageCrops`, `dynamicRoot` and `treePickerStartNode`
(see [Lists, colors, crops and dynamic roots](#lists-colors-crops-and-dynamic-roots)). The `json`
type remains for editor-owned objects without a typed shape, such as raw block definitions; it
preserves the editor's native shape while keeping the generated configuration API discoverable. Return types are descriptors rather than
assembly-qualified CLR names so the netstandard source generator and analyzer can consume them
without referencing Umbraco runtime assemblies.

Each configuration property also requires a non-empty `comment`, emitted as the generated
property's XML documentation summary. Comments are plain text; XML-sensitive characters are escaped.

A property is written to the Data Type configuration under its camelCase name unless it declares a
`key`: a dot-separated JSON path such as `validationLimit.min`. The generator emits
`[CodeFirstConfigurationKey("validationLimit.min")]` on the property, and
`CodeFirstEditorConfiguration.FromType` writes the value at that path. Umbraco 19 stores item and
value limits in range objects, so the catalog uses keys for them:

| Editors | Properties | Stored as |
| ------- | ---------- | --------- |
| Integer, Decimal | `Min`, `Max` | `validationRange.min`, `validationRange.max` |
| Slider, Range Slider | `Minimum`, `Maximum` | `validationRange.min`, `validationRange.max` |
| Repeatable textstrings, Block List, Block Grid | `MinItems`, `MaxItems` | `validationLimit.min`, `validationLimit.max` |
| Multi URL Picker, multiple document/member pickers, Multi Node Tree Picker | `MinNumber`, `MaxNumber` | `validationLimit.min`, `validationLimit.max` |

Earlier versions wrote these as top-level keys (`min`, `minNumber`, `minItems`, ...), which
Umbraco 19 ignores. The next synchronization adds the range keys to existing Data Types; the old
keys stay in the stored configuration but have no effect.

An entry may also set `obsoleteMessage`; the generated `UmbracoEditors.<Editor>` class is then
marked `[Obsolete]` with that message, so consuming code gets a compiler warning.

Umbraco 19 also added two editors that are separate schemas rather than UI variants: `DropdownSingle`
(`Umbraco.DropDown.Single`, publishes a `string`) and `SliderRange` (`Umbraco.Slider.Range`, publishes
`Range<decimal>`, with `MinimumRange` for the smallest allowed span).

Every catalog entry generates a `Configuration` base class with nullable setters, including entries
whose configuration array is empty. A consuming project derives from that class, sets the desired
values in a constructor, and passes the derived type through `UCFDataType.ConfigurationType`. This
keeps editor options discoverable while allowing the catalog to remain the single source of truth.

Compatibility diagnostics are conservative. Scalar and string collection editors are checked
directly; nullable values are accepted. Media Picker always requires an enumerable, because Umbraco 19
returns a list whatever its configuration. Multi Node Tree Picker requires `IPublishedContent` when its
`MaxNumber` is statically known to be 1, an enumerable when it is known to be anything else, and accepts
either when it cannot be read. Editors returning a collection of Umbraco types (such as
the multiple document and member pickers) require an enumerable property, without checking the
element type. Other Umbraco return types are treated as compatible when the catalog cannot safely
resolve the consuming type.

The catalog currently follows the [Umbraco built-in property editor
documentation](https://docs.umbraco.com/umbraco-cms/model-your-content/property-editors/built-in-umbraco-property-editors).
When an editor has confusing historical aliases, its stable catalog ID and display name preserve
the documented distinction.

Since Umbraco 18.3.1 (including Umbraco 19), Code Editor uses the `Umbraco.Plain.String` schema with the
`Umb.PropertyEditorUi.CodeEditor` UI. `CodeEditor.Configuration.Height` is an integer number of
pixels; configurations using the previous string property must change, for example, `"600"` to
`600`. References to the previous `Umbraco.CodeEditor` schema alias should use
`Umbraco.Plain.String` instead.

Umbraco 18.3.1 and 19 offer these Code Editor languages: `csharp`, `css`, `html`, `javascript`,
`json`, `markdown`, `razor`, and `typescript`. Use the constants in
`Shorthand.UmbracoCodeFirst.PropertyEditors.UmbracoCodeEditorLanguages`:

```csharp
public sealed class CSharpEditorConfiguration : UmbracoEditors.CodeEditor.Configuration {
    public CSharpEditorConfiguration() {
        Language = UmbracoCodeEditorLanguages.CSharp;
    }
}
```

`Language` remains a string so custom values can still be supplied. When it is unspecified,
Umbraco's editor defaults to JavaScript. Other Monaco language IDs are not necessarily exposed
or supported by Umbraco's Code Editor configuration.

## Media Picker

Media Picker supports typed configuration without referencing Umbraco configuration classes:

```csharp
using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.PropertyEditors;

public sealed class ImagePickerConfiguration : UmbracoEditors.MediaPicker.Configuration {
    public ImagePickerConfiguration() {
        AcceptedMediaTypeKeys = [global::Umbraco.Cms.Core.Constants.MediaTypes.Guids.ImageGuid];
        Multiple = true;
        ValidationLimit = new(Min: 0, Max: 3);
        StartNodeId = Guid.Parse("11111111-2222-3333-4444-555555555555");
        EnableLocalFocalPoint = true;
        Crops = [new("thumbnail", 400, 300)];
        IgnoreUserStartNodes = false;
    }
}
```

Use the configuration type in `UCFDataType`, or reference an existing picker by `DataTypeKey` as
shown in [attributes](attributes.md#ucfproperty--property). `AcceptedMediaTypeKeys` contains media
type keys; it serializes to Umbraco's comma-separated `filter` value. `StartNodeId` is the media node
key. Enabling `IgnoreUserStartNodes` overrides
the user's normal media start-node restrictions for this picker; use it deliberately.

The Media Picker always returns `IEnumerable<MediaWithCrops>` in Umbraco 19, whatever `Multiple` or the
maximum is set to; use `MediaPickerSingle` for a single `MediaWithCrops`. UCF109 requires an enumerable,
including for externally managed built-in pickers referenced by `DataTypeKey`.

This replaces the former Media Picker `MinNumber`, `MaxNumber`, raw JSON `Crops` and `StartNode`
members. Use `ValidationLimit`, typed `Crops` and `StartNodeId` instead. Raw
`UCFDataType.ConfigurationJson` remains available.

## Lists, colors, crops and dynamic roots

Value lists, colors, crops and picker roots are typed settings; the records live in
`Shorthand.UmbracoCodeFirst.Metadata`. Each example below is the body of a configuration class
deriving from the editor's `Configuration`.

Checkbox List, Dropdown, Single Dropdown and Radio Button List take the available values as
`string[] Items`, stored as `"items":["csharp","javascript"]`. The stored value of a property is
the selected item text, so renaming an item does not update existing content:

```csharp
public sealed class TopicsConfiguration : UmbracoEditors.CheckBoxList.Configuration {
    public TopicsConfiguration() {
        Items = ["Umbraco", ".NET", "Frontend"];
    }
}
```

File Upload takes `string[] FileExtensions` without the leading dot; Umbraco stores them as a plain
string array and rejects other extensions on upload:

```csharp
FileExtensions = ["pdf", "docx"];
```

Color Picker takes `List<CodeFirstColorPickerItem> Items`, each a 3, 6 or 8 digit hex `Value` with
an optional `Label`, stored as `"items":[{"value":"ff0000","label":"Red"}]`. Umbraco stores the
value without `#`, so a leading `#` is removed, and every item is written with a `label` (empty
when unset) because Umbraco rejects items without one. Umbraco also rejects duplicate colors;
[UCF132](https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers/ucf132) warns about invalid and duplicate constant values. Set `UseLabel` to
show the labels in the picker. The published value is a `ColorPickerValueConverter.PickedColor` with the
selected `Color` and its `Label`:

```csharp
UseLabel = true;
Items = [new("#d62828", "Red"), new("#1d3557", "Navy")];
```

Eye Dropper Color Picker has no item list; it takes `ShowAlpha` (whether opacity can be set) and
`ShowPalette` (whether preset colors are shown):

```csharp
ShowAlpha = true;
ShowPalette = false;
```

Image Cropper takes `List<CodeFirstMediaPickerCrop> Crops`, the same record the Media Picker uses,
stored as `"crops":[{"alias":"wide","width":1600,"height":900}]`. Templates request a crop by its
alias, so keep aliases stable:

```csharp
Crops = [new("wide", 1600, 900), new("square", 800, 800)];
```

Document Picker and Multiple Document Picker take `CodeFirstDynamicRoot DynamicRoot`, which picks
the start node relative to the content being edited when `StartNodeId` is not set. The origin is a
`CodeFirstDynamicRootOrigin` (`Root`, `Parent`, `Current`, `Site`, `ByKey` with `OriginKey`, or
`ContentRoot`), followed by optional query steps. `CodeFirstDynamicRootQuerySteps` holds the
built-in step aliases; an empty `AnyOfDocTypeKeys` matches any Document Type:

```csharp
DynamicRoot = new(
    CodeFirstDynamicRootOrigin.Site,
    QuerySteps: [
        new(CodeFirstDynamicRootQuerySteps.NearestDescendantOrSelf,
            [Guid.Parse("11111111-2222-3333-4444-555555555555")]),
    ]);
```

The obsolete Multi Node Tree Picker (`UmbracoEditors.ContentPicker`) takes
`CodeFirstTreePickerStartNode StartNode`: the node kind (`Content`, `Media` or `Member`, stored as
`content`, `media` and `member`), an optional start node key and, for content, an optional dynamic
root:

```csharp
StartNode = new(
    CodeFirstTreePickerSource.Content,
    Id: Guid.Parse("11111111-2222-3333-4444-555555555555"));
```

These settings replace the former raw `JsonElement` members `Items` (Checkbox List, Dropdown,
Single Dropdown, Radio Button List, Color Picker), `FileExtensions`, `Crops` (Image Cropper),
`DynamicRoot` and `StartNode`. The Eye Dropper `Items` member is removed because Umbraco never read
it; use `ShowAlpha` and `ShowPalette` instead. Raw `UCFDataType.ConfigurationJson` remains
available for settings that have no typed member.

## Document, member, media and URL pickers (Umbraco 19)

Umbraco 19 deprecates the Multi Node Tree Picker (`Umbraco.MultiNodeTreePicker`, catalog
`UmbracoEditors.ContentPicker`) and replaces it with dedicated pickers. The Umbraco types behind it
are scheduled for removal in Umbraco 22. Existing Multi Node Tree Picker Data Types keep working,
but the editor is hidden from the backoffice editor picker, and `UmbracoEditors.ContentPicker` is
marked `[Obsolete]`.

| Need | Catalog class | Editor alias | Published value |
| ---- | ------------- | ------------ | --------------- |
| One document | `DocumentPicker` | `Umbraco.ContentPicker` | `IPublishedContent` |
| Several documents | `DocumentPickerMultiple` | `Umbraco.DocumentPicker.Multiple` | `IEnumerable<IPublishedContent>` |
| One member | `MemberPicker` | `Umbraco.MemberPicker` | `IPublishedContent` |
| Several members | `MemberPickerMultiple` | `Umbraco.MemberPicker.Multiple` | `IEnumerable<IPublishedContent>` |
| One media item | `MediaPickerSingle` | `Umbraco.MediaPicker.Single` | `MediaWithCrops` |
| Several media items | `MediaPicker` | `Umbraco.MediaPicker3` | `IEnumerable<MediaWithCrops>` |
| Elements | `ElementPicker` | `Umbraco.ElementPicker` | elements collection |
| One URL | `UrlPickerSingle` | `Umbraco.UrlPicker.Single` | `Link` |

Document pickers accept `AllowedContentTypes` (comma-separated Document Type keys), `StartNodeId`,
`DynamicRoot` and `IgnoreUserStartNodes`; the multiple picker adds `MinNumber`/`MaxNumber`. Member
pickers accept `Filter` (comma-separated Member Type keys); the multiple picker adds
`MinNumber`/`MaxNumber`. `MediaPickerSingle.Configuration` has the Media Picker settings below
except `Multiple` and `ValidationLimit`.

The catalog changed with these editors: `DocumentPicker.Configuration` no longer has `MinNumber`,
`MaxNumber` or `Filter` (use `AllowedContentTypes`, or `DocumentPickerMultiple` for limits), and
`MemberPicker.Configuration` no longer has `MinNumber`, `MaxNumber` or `Multiple` (use
`MemberPickerMultiple`). The Multi Node Tree Picker entry now uses its own
`Umb.PropertyEditorUi.ContentPicker` UI, and `StartNode` (a typed tree source, see
[Lists, colors, crops and dynamic roots](#lists-colors-crops-and-dynamic-roots)) replaces its
`DynamicRoot` property.

Settings that Umbraco 19 does not have were removed instead of being silently ignored:
`UserPicker.Configuration` has no settings (`MinNumber`, `MaxNumber` and `Multiple` are gone),
`Tags.Configuration` keeps only `Group` and `StorageType`, and `MultiUrlPicker.Configuration`
replaces `AllowSameWindow` with `AllowCultureSpecificDocumentLinks`.

## Element Picker

`UmbracoEditors.ElementPicker.Configuration` accepts `MinNumber`, `MaxNumber`, and `Filter`.
Set `Filter` to a collection of code-first element aliases or Umbraco element type keys.
Aliases are resolved to synchronized, code-first-owned element type keys. For example:

```csharp
public sealed class SiteSettingsPickerConfiguration : UmbracoEditors.ElementPicker.Configuration {
    public SiteSettingsPickerConfiguration() {
        MaxNumber = 1;
        Filter = [SiteSettings.ModelTypeAlias];
    }
}
```

The picker selects existing elements from Umbraco's element library; the element type must allow
library use, and an element must exist there before it can be selected. The property value is a
collection even when the maximum is one.
Existing `Filter` assignments using a comma-separated string must be changed to a collection;
legacy string values in `CodeFirstEditorConfiguration` remain supported.

## Block editors

The Block List, Block Grid, Single Block and Rich Text/Tiptap configuration classes support typed
block definitions for Umbraco 18.3.1 and later. Reference a code-first element by its CLR model type or its
generated alias. Content and settings references must resolve to owned code-first element types.

```csharp
using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.PropertyEditors;

[UCFElementType("Text block")]
public partial class TextBlock;

[UCFElementType("Block settings")]
public partial class BlockSettings;

[UCFDataType("Article blocks", typeof(UmbracoEditors.BlockList), typeof(ArticleBlocksConfiguration))]
public partial class ArticleBlocks;

public sealed class ArticleBlocksConfiguration : UmbracoEditors.BlockList.Configuration {
    public ArticleBlocksConfiguration() {
        BlockTypes = [
            new(typeof(TextBlock)) {
                Settings = new("blockSettings"),
                Label = "Text",
                IconColor = "#123456",
                BackgroundColor = "#eeeeee",
                EditorSize = "medium",
            },
        ];
        ValidationRange = new() { Min = 0, Max = 10 };
        UseLiveEditing = true;
        CreateModalSize = "medium";
    }
}
```

Block Grid additionally supports groups, placement, column spans, and named areas with element/group
allowances:

```csharp
public sealed class ArticleGridConfiguration : UmbracoEditors.BlockGrid.Configuration {
    public ArticleGridConfiguration() {
        GridColumns = 12;
        Groups = [new("content", "Content")];
        BlockTypes = [
            new(typeof(TextBlock)) {
                GroupAlias = "content",
                AllowAtRoot = true,
                AllowInAreas = true,
                ColumnSpans = [6, 12],
                Areas = [
                    new("main") {
                        ColumnSpan = 6,
                        SpecifiedAllowance = [
                            new() { Element = new(typeof(TextBlock)), MaxAllowed = 3 },
                            new() { GroupAlias = "content" },
                        ],
                    },
                ],
            },
        ];
    }
}
```

The separate Single Block editor and Tiptap use the same `BlockTypes` model:

```csharp
public sealed class ArticleSingleBlockConfiguration : UmbracoEditors.SingleBlock.Configuration {
    public ArticleSingleBlockConfiguration() {
        BlockTypes = [new(typeof(TextBlock))];
        UseInlineEditingAsDefault = true;
    }
}

public sealed class ArticleRichTextConfiguration : UmbracoEditors.RichTextEditor.Configuration {
    public ArticleRichTextConfiguration() {
        BlockTypes = [new(typeof(TextBlock)) { DisplayInline = true }];
        Extensions?.Add(TiptapExtension.WordCount);
        Extensions?.Add("My.Tiptap.Extension");
        ToolbarRows?[0][1].Remove(TiptapToolbar.Underline);
        ToolbarRows?[0][1].Add("My.Tiptap.Toolbar.Button");
        StatusbarGroups = [[TiptapStatusbar.WordCount, "My.Tiptap.Statusbar.Item"]];
        EditorDimensions = new() { Height = 400 };
        StylesheetPaths = ["/editor.css"];
        MaxImageSize = 1000;
        OverlaySize = "medium";
    }
}
```

Tiptap's configuration class starts with Umbraco's default toolbar, extensions, image size, and
overlay size. `TiptapToolbar`, `TiptapExtension`, and `TiptapStatusbar` in
`Shorthand.UmbracoCodeFirst.PropertyEditors` provide the built-in aliases from Umbraco 19;
custom or version-specific aliases remain ordinary strings. Some toolbar and statusbar items
require specific extensions: for example, `TiptapStatusbar.WordCount` requires
`TiptapExtension.WordCount`, which is not enabled by default.

The built-in helpers are generated from `PropertyEditors/umbraco-tiptap-aliases.json`; each
alias can include a `description` that appears in its XML documentation.

Each instance has its own mutable `Extensions` and nested `ToolbarRows` lists. Both the outer
`StatusbarGroups` list and its groups are mutable. Existing assignments of read-only statusbar
collections must be converted to `List<List<string>>`. Add or remove both the toolbar action and
its required extensions as needed. Set a collection to `null` to leave it
unspecified, or clear it to explicitly use an empty list. When using raw `Toolbar` JSON, set
`ToolbarRows = null` to avoid specifying the toolbar twice.

Other supported options are exposed by the generated configuration classes and
`CodeFirstBlockType`, `CodeFirstBlockArea`, and `CodeFirstBlockAreaPermission`. The deprecated
Block List single-block mode is not included; use Single Block instead.

Existing `Blocks`, `BlockGroups`, `ValidationLimit`, `Toolbar`, `Statusbar`, `Dimensions`,
`Stylesheets` and `ConfigurationJson` raw JSON remain supported. Do not set both a raw setting
and its typed counterpart: synchronization reports a failure. `null` leaves a typed collection
unspecified; an empty `BlockTypes` or `Groups` collection explicitly clears it. Unspecified and
unknown settings are preserved.

Grid group keys are derived from the Data Type and group aliases; area keys additionally use the
content element and area aliases. Reordering does not change them, but renaming an alias does.
Set the area's or group's `Key` explicitly to preserve its identity across a rename or to match an
existing manually configured key.

## Catalog diagnostics

The internal catalog generators (`Shorthand.UmbracoCodeFirst.InternalSourceGenerators`) report UCF200, UCF201
and UCF202 while Core is built. They are for maintainers editing the catalogs and never reach users of
the package, so they are documented here instead of on the documentation site.

### UCF200

Editor metadata needs an `editors` array with complete entries and `configuration.properties`.
For example, `{"editors":[{"id":"textBox"}]}` is invalid. A minimal corrected entry is:

```json
{"editors":[{"id":"textBox","name":"Textbox","description":"Text","alias":"Umbraco.TextBox","uiAlias":"Umb.PropertyEditorUi.TextBox","returnType":"string","documentationUrl":"https://docs.umbraco.com/","configuration":{"properties":[]}}]}
```

### UCF201

Icon catalog entries must be non-empty, unique and produce distinct C# identifiers.
`{"icons":["icon-home","icon-home"]}` is invalid; use:

```json
{"icons":["icon-home","icon-user"]}
```

### UCF202

The Tiptap alias catalog (`umbraco-tiptap-aliases.json`) is invalid. The message describes the problem.
