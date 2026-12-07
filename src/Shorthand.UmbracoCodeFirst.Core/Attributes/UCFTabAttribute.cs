namespace Shorthand.UmbracoCodeFirst.Attributes;

/// <summary>Places a code-first property on an Umbraco property tab.</summary>
[AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
public class UCFTabAttribute : Attribute {
    /// <summary>Initializes a tab; its alias is derived from the name unless <see cref="Alias"/> is set.</summary>
    /// <param name="name">The display name of the tab.</param>
    public UCFTabAttribute(string name) {
        Name = name;
    }

    /// <summary>Initializes a tab with a sort order; its alias is derived from the name unless <see cref="Alias"/> is set.</summary>
    /// <param name="name">The display name of the tab.</param>
    /// <param name="sortOrder">The sort order of the tab.</param>
    public UCFTabAttribute(string name, int sortOrder) {
        Name = name;
        SortOrder = sortOrder;
    }

    /// <summary>Gets or sets the explicit tab alias; when unset, it is derived from <see cref="Name"/>.</summary>
    public string? Alias { get; set; }

    /// <summary>Gets the display name of the tab.</summary>
    public string Name { get; }

    /// <summary>Gets or sets the sort order of the tab.</summary>
    public int SortOrder { get; set; }
}
