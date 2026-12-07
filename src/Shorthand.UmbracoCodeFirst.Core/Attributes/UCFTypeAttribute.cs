namespace Shorthand.UmbracoCodeFirst.Attributes;

/// <summary>Provides common settings for code-first document, element, media, and member types.</summary>
public abstract class UCFTypeAttribute : Attribute {
    /// <summary>Initializes a type; its alias is derived from the name unless <see cref="Alias"/> is set.</summary>
    /// <param name="name">The display name of the type.</param>
    protected UCFTypeAttribute(string name) {
        Name = name;
    }

    /// <summary>Gets or sets the explicit Umbraco alias; when unset, it is derived from <see cref="Name"/>.</summary>
    public string? Alias { get; set; }

    /// <summary>Gets the display name of the type.</summary>
    public string Name { get; }

    /// <summary>Gets or sets the Umbraco icon alias for the type.</summary>
    public string? Icon { get; set; }

    /// <summary>Gets or sets the content variation flags as a string, such as <c>Culture</c> or <c>Invariant</c>.</summary>
    /// <remarks>When unset, the existing variation settings are left unchanged.</remarks>
    public string? Variations { get; set; }
}
