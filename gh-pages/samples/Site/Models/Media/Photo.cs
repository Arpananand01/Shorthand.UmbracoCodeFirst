// <snippet:photo>
using MySite.Models.DataTypes;
using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;

namespace MySite.Models.Media;

// <snippet:media-credit>
[UCFMedia("Media credit", Icon = UmbracoIcons.Info)]
[UCFFolderPath("Compositions")]
[UCFDescription("Credit and copyright fields shared by media types.")]
public partial class MediaCredit {
    [UCFProperty("Credit", TextDataType.Alias)]
    [CreditGroup]
    public string? Credit { get; set; }

    [UCFProperty("Copyright", TextDataType.Alias, SortOrder = 1)]
    [CreditGroup]
    public string? Copyright { get; set; }
}

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class CreditGroupAttribute() : UCFGroupAttribute("Credit", 10);
// </snippet:media-credit>

[UCFMedia("Photo", Icon = UmbracoIcons.Picture, AllowAsRoot = true)]
[UCFComposite(typeof(MediaCredit))]
[UCFDescription("A photo with crops, alternative text and a credit.")]
public partial class Photo {
    // Umbraco stores uploaded media files in the property with the alias "umbracoFile".
    [UCFProperty("File", PhotoFileDataType.Alias, Alias = "umbracoFile", Mandatory = true)]
    [PhotoGroup]
    public ImageCropperValue? File { get; set; }

    [UCFProperty("Alternative text", TextDataType.Alias, SortOrder = 1, Mandatory = true)]
    [UCFDescription("Describe the photo for people who cannot see it.")]
    [PhotoGroup]
    public string? AltText { get; set; }
}

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class PhotoGroupAttribute() : UCFGroupAttribute("Photo", 0);
// </snippet:photo>
