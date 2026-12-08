using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.PropertyEditors;

namespace Shorthand.UmbracoCodeFirst.Tests;

public class TypedEditorConfigurationTests {
    private const string _originKey = "11111111-2222-3333-4444-555555555555";
    private const string _docTypeKey = "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee";
    private const string _startNodeKey = "99999999-8888-7777-6666-555555555555";

    private const string _expectedDynamicRoot =
        $$"""{"originAlias":"ByKey","originKey":"{{_originKey}}","querySteps":[{"alias":"NearestDescendantOrSelf","anyOfDocTypeKeys":["{{_docTypeKey}}"]}]}""";

    [Theory]
    [InlineData(typeof(CheckBoxListConfiguration), "Umbraco.CheckBoxList")]
    [InlineData(typeof(DropdownConfiguration), "Umbraco.DropDown.Flexible")]
    [InlineData(typeof(DropdownSingleConfiguration), "Umbraco.DropDown.Single")]
    [InlineData(typeof(RadioButtonListConfiguration), "Umbraco.RadioButtonList")]
    public void FromType_ItemListEditor_SerializesItemsAsStringArray(Type configurationType, string editorId) {
        // Arrange
        var expected = editorId == "Umbraco.DropDown.Flexible"
            ? """{"multiple":true,"items":["a","b"]}"""
            : """{"items":["a","b"]}""";

        // Act
        var configuration = CodeFirstEditorConfiguration.FromType(configurationType, editorId);

        // Assert
        configuration.Json.ShouldBe(Canonical(editorId, expected));
    }

    [Fact]
    public void FromType_ColorPicker_SerializesItemsAndUseLabel() {
        // Arrange
        const string expected = """{"items":[{"value":"ff0000","label":"Red"},{"value":"00ff00","label":""}],"useLabel":true}""";

        // Act
        var configuration = CodeFirstEditorConfiguration.FromType(typeof(ColorPickerConfiguration), UmbracoEditors.ColorPicker.Alias);

        // Assert
        configuration.Json.ShouldBe(Canonical(UmbracoEditors.ColorPicker.Alias, expected));
    }

    [Fact]
    public void FromType_ContentPicker_SerializesStartNodeWithDynamicRoot() {
        // Arrange
#pragma warning disable CS0618 // The Multi Node Tree Picker is obsolete in Umbraco 19 but still supported.
        var editorId = UmbracoEditors.ContentPicker.Alias;
#pragma warning restore CS0618
        var expected = $$$"""{"startNode":{"type":"content","id":"{{{_startNodeKey}}}","dynamicRoot":{{{_expectedDynamicRoot}}}}}""";

        // Act
        var configuration = CodeFirstEditorConfiguration.FromType(typeof(ContentPickerConfiguration), editorId);

        // Assert
        configuration.Json.ShouldBe(Canonical(editorId, expected));
    }

    [Fact]
    public void FromType_ContentPickerMediaSource_SerializesLowercaseType() {
        // Arrange
#pragma warning disable CS0618 // The Multi Node Tree Picker is obsolete in Umbraco 19 but still supported.
        var editorId = UmbracoEditors.ContentPicker.Alias;
#pragma warning restore CS0618

        // Act
        var configuration = CodeFirstEditorConfiguration.FromType(typeof(MediaContentPickerConfiguration), editorId);

        // Assert
        configuration.Json.ShouldBe(Canonical(editorId, """{"startNode":{"type":"media"}}"""));
    }

    [Theory]
    [InlineData(typeof(DocumentPickerConfiguration), "Umbraco.ContentPicker")]
    [InlineData(typeof(DocumentPickerMultipleConfiguration), "Umbraco.DocumentPicker.Multiple")]
    public void FromType_DocumentPicker_SerializesDynamicRoot(Type configurationType, string editorId) {
        // Arrange
        var expected = $$"""{"dynamicRoot":{{_expectedDynamicRoot}}}""";

        // Act
        var configuration = CodeFirstEditorConfiguration.FromType(configurationType, editorId);

        // Assert
        configuration.Json.ShouldBe(Canonical(editorId, expected));
    }

    [Fact]
    public void FromType_DocumentPickerWithOriginOnly_OmitsUnsetDynamicRootFields() {
        // Arrange
        const string expected = """{"dynamicRoot":{"originAlias":"Site"}}""";

        // Act
        var configuration = CodeFirstEditorConfiguration.FromType(typeof(SiteDocumentPickerConfiguration), UmbracoEditors.DocumentPicker.Alias);

        // Assert
        configuration.Json.ShouldBe(Canonical(UmbracoEditors.DocumentPicker.Alias, expected));
    }

    [Fact]
    public void CodeFirstColorPickerItem_With_NormalizesValueAndLabel() {
        // Arrange
        var item = new CodeFirstColorPickerItem("ff0000", "Red");

        // Act
        var changed = item with { Value = "#00ff00", Label = null };

        // Assert
        changed.Value.ShouldBe("00ff00");
        changed.Label.ShouldBe(string.Empty);
    }

    [Fact]
    public void FromType_EyeDropperColorPicker_SerializesShowAlphaAndShowPalette() {
        // Arrange
        const string expected = """{"showAlpha":true,"showPalette":false}""";

        // Act
        var configuration = CodeFirstEditorConfiguration.FromType(
            typeof(EyeDropperColorPickerConfiguration), UmbracoEditors.EyeDropperColorPicker.Alias);

        // Assert
        configuration.Json.ShouldBe(Canonical(UmbracoEditors.EyeDropperColorPicker.Alias, expected));
    }

    [Fact]
    public void FromType_FileUpload_SerializesFileExtensionsAsStringArray() {
        // Arrange
        const string expected = """{"fileExtensions":["pdf","docx"]}""";

        // Act
        var configuration = CodeFirstEditorConfiguration.FromType(typeof(FileUploadConfiguration), UmbracoEditors.FileUpload.Alias);

        // Assert
        configuration.Json.ShouldBe(Canonical(UmbracoEditors.FileUpload.Alias, expected));
    }

    [Fact]
    public void FromType_ImageCropper_SerializesCrops() {
        // Arrange
        const string expected = """{"crops":[{"alias":"thumb","width":400,"height":300}]}""";

        // Act
        var configuration = CodeFirstEditorConfiguration.FromType(typeof(ImageCropperConfiguration), UmbracoEditors.ImageCropper.Alias);

        // Assert
        configuration.Json.ShouldBe(Canonical(UmbracoEditors.ImageCropper.Alias, expected));
    }

    private static string Canonical(string editorId, string json) =>
        CodeFirstEditorConfiguration.FromJson(editorId, json).Json;

    private static CodeFirstDynamicRoot CreateDynamicRoot() =>
        new(
            CodeFirstDynamicRootOrigin.ByKey,
            Guid.Parse(_originKey),
            [new CodeFirstDynamicRootQueryStep(CodeFirstDynamicRootQuerySteps.NearestDescendantOrSelf, [Guid.Parse(_docTypeKey)])]);

    private sealed class CheckBoxListConfiguration : UmbracoEditors.CheckBoxList.Configuration {
        public CheckBoxListConfiguration() {
            Items = ["a", "b"];
        }
    }

    private sealed class DropdownConfiguration : UmbracoEditors.Dropdown.Configuration {
        public DropdownConfiguration() {
            Multiple = true;
            Items = ["a", "b"];
        }
    }

    private sealed class DropdownSingleConfiguration : UmbracoEditors.DropdownSingle.Configuration {
        public DropdownSingleConfiguration() {
            Items = ["a", "b"];
        }
    }

    private sealed class RadioButtonListConfiguration : UmbracoEditors.RadioButtonList.Configuration {
        public RadioButtonListConfiguration() {
            Items = ["a", "b"];
        }
    }

    private sealed class ColorPickerConfiguration : UmbracoEditors.ColorPicker.Configuration {
        public ColorPickerConfiguration() {
            Items = [new CodeFirstColorPickerItem("#ff0000", "Red"), new CodeFirstColorPickerItem("#00ff00")];
            UseLabel = true;
        }
    }

#pragma warning disable CS0618 // The Multi Node Tree Picker is obsolete in Umbraco 19 but still supported.
    private sealed class ContentPickerConfiguration : UmbracoEditors.ContentPicker.Configuration {
        public ContentPickerConfiguration() {
            StartNode = new CodeFirstTreePickerStartNode(
                CodeFirstTreePickerSource.Content,
                Guid.Parse(_startNodeKey),
                CreateDynamicRoot());
        }
    }

    private sealed class MediaContentPickerConfiguration : UmbracoEditors.ContentPicker.Configuration {
        public MediaContentPickerConfiguration() {
            StartNode = new CodeFirstTreePickerStartNode(CodeFirstTreePickerSource.Media);
        }
    }
#pragma warning restore CS0618

    private sealed class DocumentPickerConfiguration : UmbracoEditors.DocumentPicker.Configuration {
        public DocumentPickerConfiguration() {
            DynamicRoot = CreateDynamicRoot();
        }
    }

    private sealed class SiteDocumentPickerConfiguration : UmbracoEditors.DocumentPicker.Configuration {
        public SiteDocumentPickerConfiguration() {
            DynamicRoot = new CodeFirstDynamicRoot(CodeFirstDynamicRootOrigin.Site);
        }
    }

    private sealed class DocumentPickerMultipleConfiguration : UmbracoEditors.DocumentPickerMultiple.Configuration {
        public DocumentPickerMultipleConfiguration() {
            DynamicRoot = CreateDynamicRoot();
        }
    }

    private sealed class EyeDropperColorPickerConfiguration : UmbracoEditors.EyeDropperColorPicker.Configuration {
        public EyeDropperColorPickerConfiguration() {
            ShowAlpha = true;
            ShowPalette = false;
        }
    }

    private sealed class FileUploadConfiguration : UmbracoEditors.FileUpload.Configuration {
        public FileUploadConfiguration() {
            FileExtensions = ["pdf", "docx"];
        }
    }

    private sealed class ImageCropperConfiguration : UmbracoEditors.ImageCropper.Configuration {
        public ImageCropperConfiguration() {
            Crops = [new CodeFirstMediaPickerCrop("thumb", 400, 300)];
        }
    }
}
