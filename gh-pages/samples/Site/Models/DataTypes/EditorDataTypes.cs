using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.PropertyEditors;

namespace MySite.Models.DataTypes;

// <snippet:date-data-type>
[UCFDataType("Date", typeof(UmbracoEditors.DateTime), typeof(DateConfiguration))]
[UCFFolderPath("My Site")]
public partial class DateDataType;

public sealed class DateConfiguration : UmbracoEditors.DateTime.Configuration {
    public DateConfiguration() {
        Format = "yyyy-MM-dd";
    }
}
// </snippet:date-data-type>

// <snippet:tags-data-type>
[UCFDataType("Blog tags", typeof(UmbracoEditors.Tags), typeof(BlogTagsConfiguration))]
[UCFFolderPath("My Site")]
public partial class BlogTagsDataType;

public sealed class BlogTagsConfiguration : UmbracoEditors.Tags.Configuration {
    public BlogTagsConfiguration() {
        Group = "blog";
    }
}
// </snippet:tags-data-type>

// <snippet:rich-text-data-type>
[UCFDataType("Rich text", typeof(UmbracoEditors.RichTextEditor), typeof(RichTextConfiguration))]
[UCFFolderPath("My Site")]
public partial class RichTextDataType;

public sealed class RichTextConfiguration : UmbracoEditors.RichTextEditor.Configuration {
    public RichTextConfiguration() {
        // The configuration starts with Umbraco's default toolbar and extensions; change what you need.
        Extensions?.Add(TiptapExtension.WordCount);
        StatusbarGroups = [[TiptapStatusbar.WordCount]];
        MaxImageSize = 1200;
    }
}
// </snippet:rich-text-data-type>

// <snippet:image-picker-data-type>
[UCFDataType("Image picker", typeof(UmbracoEditors.MediaPickerSingle), typeof(ImagePickerConfiguration))]
[UCFFolderPath("My Site")]
public partial class ImagePickerDataType;

public sealed class ImagePickerConfiguration : UmbracoEditors.MediaPickerSingle.Configuration {
    public ImagePickerConfiguration() {
        EnableLocalFocalPoint = true;
        Crops = [new CodeFirstMediaPickerCrop("card", 600, 400)];
    }
}
// </snippet:image-picker-data-type>

// <snippet:accent-color-data-type>
[UCFDataType("Accent color", typeof(UmbracoEditors.ColorPicker), typeof(AccentColorConfiguration))]
[UCFFolderPath("My Site")]
public partial class AccentColorDataType;

public sealed class AccentColorConfiguration : UmbracoEditors.ColorPicker.Configuration {
    public AccentColorConfiguration() {
        Items = [
            new CodeFirstColorPickerItem("#ffffff", "White"),
            new CodeFirstColorPickerItem("#f4f1ea", "Sand"),
            new CodeFirstColorPickerItem("#1b264f", "Midnight"),
        ];
    }
}
// </snippet:accent-color-data-type>

// <snippet:photo-file-data-type>
[UCFDataType("Photo file", typeof(UmbracoEditors.ImageCropper), typeof(PhotoFileConfiguration))]
[UCFFolderPath("My Site")]
public partial class PhotoFileDataType;

public sealed class PhotoFileConfiguration : UmbracoEditors.ImageCropper.Configuration {
    public PhotoFileConfiguration() {
        Crops = [
            new CodeFirstMediaPickerCrop("wide", 1600, 900),
            new CodeFirstMediaPickerCrop("square", 800, 800),
        ];
    }
}
// </snippet:photo-file-data-type>
