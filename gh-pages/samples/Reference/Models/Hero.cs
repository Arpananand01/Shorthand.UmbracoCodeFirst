using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:element-type>
[UCFElementType("Hero", Icon = UmbracoIcons.Picture, AllowInLibrary = true)]
[UCFDescription("A large heading with an optional call to action.")]
public partial class Hero {
    [UCFProperty("Heading", TextDataType.Alias, Mandatory = true)]
    public partial string? Heading { get; }

    [UCFProperty("Show Call To Action", ToggleDataType.Alias)]
    public partial bool ShowCallToAction { get; }
}
// </snippet:element-type>
