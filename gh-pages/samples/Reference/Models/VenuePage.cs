using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:group>
[UCFDocument("Venue Page")]
public partial class VenuePage {
    [UCFProperty("Venue Name", TextDataType.Alias, SortOrder = 1)]
    [UCFGroup("Location", 1, Alias = "where")]
    public partial string? VenueName { get; }

    [UCFProperty("Street Address", TextDataType.Alias, SortOrder = 1)]
    [ContactGroup]
    public partial string? StreetAddress { get; }

    [UCFProperty("Phone Number", TextDataType.Alias, SortOrder = 2)]
    [ContactGroup]
    public partial string? PhoneNumber { get; }
}

public sealed class ContactGroupAttribute() : UCFGroupAttribute("Contact", 2);
// </snippet:group>
