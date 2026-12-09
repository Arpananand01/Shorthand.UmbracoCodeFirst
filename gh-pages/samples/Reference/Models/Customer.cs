using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:member>
[UCFMember("Customer", Icon = UmbracoIcons.User)]
[UCFDescription("Members who can sign in to the shop.")]
public partial class Customer {
    [UCFMemberProperty("Display Name", TextDataType.Alias, Mandatory = true, MemberCanEdit = true, MemberCanView = true)]
    public string? DisplayName { get; set; }

    [UCFMemberProperty("Date of Birth", DateDataType.Alias, IsSensitive = true)]
    public DateTime? DateOfBirth { get; set; }

    // A plain UCFProperty on a Member Type keeps all three member settings switched off.
    [UCFProperty("Internal Notes", LongTextDataType.Alias)]
    public string? InternalNotes { get; set; }
}
// </snippet:member>
