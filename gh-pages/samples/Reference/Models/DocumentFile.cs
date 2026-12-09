using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:media>
[UCFMedia("Document Archive", Icon = UmbracoIcons.Folder, AllowAsRoot = true, AllowedChildAliases = ["documentFile"])]
public partial class DocumentArchive;

[UCFMedia("Document File", Icon = UmbracoIcons.Document)]
[UCFFolderPath("Files")]
public partial class DocumentFile {
    // Media Types get no published model, so their properties are ordinary (non-partial) properties.
    [UCFProperty("Summary", LongTextDataType.Alias)]
    public string? Summary { get; set; }
}
// </snippet:media>
