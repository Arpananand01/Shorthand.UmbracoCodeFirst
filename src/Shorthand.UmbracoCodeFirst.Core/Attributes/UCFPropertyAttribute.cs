namespace Shorthand.UmbracoCodeFirst.Attributes;

/// <summary>Declares a property on a code-first document, element, media, or member type.</summary>
/// <remarks>
/// Specify exactly one code-first data type alias or existing data type key. Settings that only apply to one
/// kind of type live on derived attributes such as <see cref="UCFMemberPropertyAttribute"/>.
/// </remarks>
[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public class UCFPropertyAttribute : Attribute {
    /// <summary>Initializes a property whose data type will be specified by <see cref="DataTypeKey"/>.</summary>
    /// <param name="name">The display name of the property.</param>
    public UCFPropertyAttribute(string name) {
        Name = name;
        DataTypeAlias = string.Empty;
    }

    /// <summary>Initializes a property with a code-first data type alias; its alias is derived from the name unless <see cref="Alias"/> is set.</summary>
    /// <param name="name">The display name of the property.</param>
    /// <param name="dataTypeAlias">The code-first alias of the property's data type.</param>
    public UCFPropertyAttribute(string name, string dataTypeAlias) {
        Name = name;
        DataTypeAlias = dataTypeAlias;
    }

    /// <summary>Gets or sets the explicit property alias; when unset, it is derived from <see cref="Name"/>.</summary>
    public string? Alias { get; set; }

    /// <summary>Gets the display name of the property.</summary>
    public string Name { get; }

    /// <summary>Gets the code-first data type alias, or an empty string when a data type key is used.</summary>
    public string DataTypeAlias { get; }

    /// <summary>Gets or sets the GUID string of an existing Umbraco data type instead of a code-first alias.</summary>
    public string? DataTypeKey { get; set; }

    /// <summary>Gets or sets the property's sort order within its group or tab.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets whether the property requires a value.</summary>
    public bool Mandatory { get; set; }

    /// <summary>Gets or sets the message shown when a mandatory property has no value; only used when <see cref="Mandatory"/> is <see langword="true"/>.</summary>
    public string? MandatoryMessage { get; set; }

    /// <summary>Gets or sets whether the property label is displayed above the editor.</summary>
    public bool LabelOnTop { get; set; }

    /// <summary>Gets or sets the property variation as a string: <c>Invariant</c>, <c>Culture</c>, <c>Segment</c> or <c>CultureAndSegment</c>.</summary>
    /// <remarks>
    /// When unset, the existing variation setting is left unchanged. A property can only vary in ways its
    /// type also varies, so set <see cref="UCFTypeAttribute.Variations"/> on the type as well.
    /// </remarks>
    public string? Variations { get; set; }
}
