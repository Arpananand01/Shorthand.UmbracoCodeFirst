using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Umbraco.Models.DataTypes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.Models.MemberTypes;

[UCFMember("Member Profile", Icon = UmbracoIcons.User)]
[UCFFolderPath("Profiles")]
[UCFDescription("Profile fields managed by the code-first Member Type.")]
public partial class MemberProfile {
    [UCFMemberProperty("Display Name", CodeFirstTextDataType.Alias, Mandatory = true, MandatoryMessage = "Please enter a display name.", MemberCanEdit = true, MemberCanView = true)]
    [MemberProfileGroup]
    public string? DisplayName { get; set; }

    [UCFProperty("Biography", CodeFirstLongTextDataType.Alias)]
    [MemberProfileGroup]
    public string? Biography { get; set; }

    [UCFMemberProperty("Date of Birth", CodeFirstDateDataType.Alias, IsSensitive = true)]
    [MemberProfileGroup]
    public DateTime? DateOfBirth { get; set; }
}

internal sealed class MemberProfileGroupAttribute : UCFGroupAttribute {
    public MemberProfileGroupAttribute()
        : base("Profile") { }
}
