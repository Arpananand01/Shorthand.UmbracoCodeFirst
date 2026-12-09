// <snippet:customer>
using MySite.Models.DataTypes;
using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using UmbracoConstants = Umbraco.Cms.Core.Constants;

namespace MySite.Models.Members;

[UCFMember("Customer", Icon = UmbracoIcons.User)]
[UCFDescription("A customer who can sign in to the site.")]
public partial class Customer {
    // A plain UCFProperty works on member types too; the member-only settings are then all off.
    [UCFProperty("Company", TextDataType.Alias)]
    [CustomerGroup]
    public string? Company { get; set; }

    [UCFMemberProperty("Phone", TextDataType.Alias, SortOrder = 1, MemberCanEdit = true, MemberCanView = true)]
    [UCFValidation(@"^\+?[0-9 ()-]{6,20}$", "Enter a phone number, for example +46 8 123 456.")]
    [CustomerGroup]
    public string? Phone { get; set; }

    [UCFMemberProperty("Date of birth", DateDataType.Alias, SortOrder = 2, IsSensitive = true)]
    [CustomerGroup]
    public DateTime? DateOfBirth { get; set; }

    [UCFMemberProperty(
        "Newsletter",
        DataTypeKey = UmbracoConstants.DataTypes.Guids.Checkbox,
        SortOrder = 3,
        MemberCanEdit = true,
        MemberCanView = true)]
    [CustomerGroup]
    public bool Newsletter { get; set; }
}

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class CustomerGroupAttribute() : UCFGroupAttribute("Customer", 0);
// </snippet:customer>
