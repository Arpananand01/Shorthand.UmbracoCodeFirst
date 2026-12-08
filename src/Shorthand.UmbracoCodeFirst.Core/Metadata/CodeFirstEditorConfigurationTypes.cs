using System.Text.Json.Serialization;

namespace Shorthand.UmbracoCodeFirst.Metadata;

/// <summary>A color offered by the color picker (<c>Umbraco.ColorPicker</c>).</summary>
/// <param name="Value">
/// The color as a 3, 6 or 8 digit hex value, such as <c>ff0000</c>; a leading <c>#</c> is removed
/// because Umbraco stores the value without it.
/// </param>
/// <param name="Label">The label shown when the Data Type uses labels.</param>
public sealed record CodeFirstColorPickerItem(string Value, string? Label = null) {
    private readonly string _value = NormalizeValue(Value);
    private readonly string _label = Label ?? string.Empty;

    /// <summary>The color as a hex value without a leading <c>#</c>.</summary>
    /// <remarks>Also normalized when set through <c>with</c> or an object initializer.</remarks>
    public string Value {
        get => _value;
        init => _value = NormalizeValue(value);
    }

    /// <summary>The label shown when the Data Type uses labels; empty when unset.</summary>
    /// <remarks>Never null, because Umbraco rejects a color without a <c>label</c> value.</remarks>
    [AllowNull]
    public string Label {
        get => _label;
        init => _label = value ?? string.Empty;
    }

    private static string NormalizeValue(string value) => value.TrimStart('#');
}

/// <summary>
/// A dynamic root, which picks the start node of a document picker relative to the content being edited.
/// </summary>
/// <param name="OriginAlias">Where the query starts.</param>
/// <param name="OriginKey">The key of the start document when <paramref name="OriginAlias"/> is <see cref="CodeFirstDynamicRootOrigin.ByKey"/>.</param>
/// <param name="QuerySteps">Steps applied in order from the origin; see <see cref="CodeFirstDynamicRootQuerySteps"/>.</param>
public sealed record CodeFirstDynamicRoot(
    CodeFirstDynamicRootOrigin OriginAlias,
    Guid? OriginKey = null,
    IReadOnlyList<CodeFirstDynamicRootQueryStep>? QuerySteps = null);

/// <summary>A step of a <see cref="CodeFirstDynamicRoot"/> query.</summary>
/// <param name="Alias">The query step alias; see <see cref="CodeFirstDynamicRootQuerySteps"/> for the built-in steps.</param>
/// <param name="AnyOfDocTypeKeys">Keys of the Document Types the step looks for; null or empty matches any type.</param>
public sealed record CodeFirstDynamicRootQueryStep(
    string Alias,
    IReadOnlyList<Guid>? AnyOfDocTypeKeys = null);

/// <summary>The origin of a <see cref="CodeFirstDynamicRoot"/>.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CodeFirstDynamicRootOrigin>))]
public enum CodeFirstDynamicRootOrigin {
    /// <summary>The root of the content being edited.</summary>
    Root,

    /// <summary>The parent of the content being edited.</summary>
    Parent,

    /// <summary>The content being edited.</summary>
    Current,

    /// <summary>The nearest ancestor or self with a domain.</summary>
    Site,

    /// <summary>A specific document, set with <see cref="CodeFirstDynamicRoot.OriginKey"/>.</summary>
    ByKey,

    /// <summary>The content root, above all root documents.</summary>
    ContentRoot,
}

/// <summary>Aliases of Umbraco's built-in dynamic root query steps.</summary>
public static class CodeFirstDynamicRootQuerySteps {
    /// <summary>The nearest ancestor, or the origin itself, of one of the given types.</summary>
    public const string NearestAncestorOrSelf = "NearestAncestorOrSelf";

    /// <summary>The furthest ancestor, or the origin itself, of one of the given types.</summary>
    public const string FurthestAncestorOrSelf = "FurthestAncestorOrSelf";

    /// <summary>The nearest descendant, or the origin itself, of one of the given types.</summary>
    public const string NearestDescendantOrSelf = "NearestDescendantOrSelf";

    /// <summary>The furthest descendant, or the origin itself, of one of the given types.</summary>
    public const string FurthestDescendantOrSelf = "FurthestDescendantOrSelf";
}

/// <summary>The tree source of the Multi Node Tree Picker (<c>Umbraco.MultiNodeTreePicker</c>).</summary>
/// <param name="Type">The kind of node that can be picked.</param>
/// <param name="Id">The key of the start node.</param>
/// <param name="DynamicRoot">A dynamic root, used for content when no start node is set.</param>
public sealed record CodeFirstTreePickerStartNode(
    CodeFirstTreePickerSource Type,
    Guid? Id = null,
    CodeFirstDynamicRoot? DynamicRoot = null);

/// <summary>The kind of node the Multi Node Tree Picker picks.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CodeFirstTreePickerSource>))]
public enum CodeFirstTreePickerSource {
    /// <summary>Documents.</summary>
    [JsonStringEnumMemberName("content")]
    Content,

    /// <summary>Media items.</summary>
    [JsonStringEnumMemberName("media")]
    Media,

    /// <summary>Members.</summary>
    [JsonStringEnumMemberName("member")]
    Member,
}
