namespace Shorthand.UmbracoCodeFirst.Metadata;

/// <summary>
/// Places an editor configuration property at a specific path in the data type configuration JSON instead of
/// its camelCase property name, e.g. <c>validationLimit.min</c> for a minimum that Umbraco stores in a range object.
/// </summary>
/// <param name="path">A dot-separated path of JSON property names.</param>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class CodeFirstConfigurationKeyAttribute(string path) : Attribute {
    public string Path { get; } = path;
}
