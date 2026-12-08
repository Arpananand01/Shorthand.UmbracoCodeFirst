namespace Shorthand.UmbracoCodeFirst.Attributes;

/// <summary>
/// Declares a property on a code-first member type, with the member-only settings that <see cref="UCFPropertyAttribute"/> does not have.
/// </summary>
/// <remarks>Only valid on a class marked with <see cref="UCFMemberAttribute"/>.</remarks>
[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class UCFMemberPropertyAttribute : UCFPropertyAttribute {
    /// <summary>Initializes a member property whose data type will be specified by <see cref="UCFPropertyAttribute.DataTypeKey"/>.</summary>
    /// <param name="name">The display name of the property.</param>
    public UCFMemberPropertyAttribute(string name)
        : base(name) { }

    /// <summary>Initializes a member property with a code-first data type alias; its alias is derived from the name unless <see cref="UCFPropertyAttribute.Alias"/> is set.</summary>
    /// <param name="name">The display name of the property.</param>
    /// <param name="dataTypeAlias">The code-first alias of the property's data type.</param>
    public UCFMemberPropertyAttribute(string name, string dataTypeAlias)
        : base(name, dataTypeAlias) { }

    /// <summary>
    /// Gets or sets whether the property holds sensitive data. Its value is then hidden from backoffice users
    /// who are not in the Sensitive data user group.
    /// </summary>
    public bool IsSensitive { get; set; }

    /// <summary>Gets or sets whether members can edit the property value on their own profile.</summary>
    public bool MemberCanEdit { get; set; }

    /// <summary>Gets or sets whether the property value is shown on the member's profile.</summary>
    public bool MemberCanView { get; set; }
}
