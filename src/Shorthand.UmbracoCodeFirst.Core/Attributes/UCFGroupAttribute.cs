namespace Shorthand.UmbracoCodeFirst.Attributes;

/// <summary>Places a code-first property in an Umbraco property group.</summary>
/// <remarks>When a tab is also specified, the group is placed inside that tab.</remarks>
[AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
public class UCFGroupAttribute : Attribute {
    /// <summary>Initializes a group; its alias is derived from the name unless <see cref="Alias"/> is set.</summary>
    /// <param name="name">The display name of the group.</param>
    public UCFGroupAttribute(string name) {
        Name = name;
    }

    /// <summary>Initializes a group with a sort order; its alias is derived from the name unless <see cref="Alias"/> is set.</summary>
    /// <param name="name">The display name of the group.</param>
    /// <param name="sortOrder">The sort order of the group within its parent.</param>
    public UCFGroupAttribute(string name, int sortOrder) {
        Name = name;
        SortOrder = sortOrder;
    }

    /// <summary>Gets or sets the explicit group alias; when unset, it is derived from <see cref="Name"/>.</summary>
    public string? Alias { get; set; }

    /// <summary>Gets the display name of the group.</summary>
    public string Name { get; }

    /// <summary>Gets or sets the sort order of the group within its parent.</summary>
    public int SortOrder { get; set; }
}
