namespace Shorthand.UmbracoCodeFirst.Attributes;

/// <summary>Declares a code-first Umbraco language on a partial class.</summary>
/// <remarks>
/// The generator adds a <c>public const string IsoCode</c> to the class. A language that already exists with
/// the same ISO code, such as the installer's <c>en-US</c> or one added in the backoffice, is adopted: the
/// declared settings are applied to it, and its name only changes when <see cref="Name"/> is set. Languages
/// are never deleted.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class UCFLanguageAttribute : Attribute {
    /// <summary>Initializes a language.</summary>
    /// <param name="isoCode">The ISO culture code of the language, such as <c>sv-SE</c>.</param>
    public UCFLanguageAttribute(string isoCode) {
        IsoCode = isoCode;
    }

    /// <summary>Gets the ISO culture code of the language.</summary>
    public string IsoCode { get; }

    /// <summary>Gets or sets the display name; when unset, the culture's English name is used.</summary>
    public string? Name { get; set; }

    /// <summary>Gets or sets whether this is the default language. At most one language may be the default.</summary>
    /// <remarks>Synchronization makes this language the default; it never unsets an existing default.</remarks>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets whether content must be filled in for this language before it can be published.</summary>
    public bool IsMandatory { get; set; }

    /// <summary>Gets or sets another <see cref="UCFLanguageAttribute"/> class whose values are used when a value is missing.</summary>
    public Type? FallbackLanguage { get; set; }
}
