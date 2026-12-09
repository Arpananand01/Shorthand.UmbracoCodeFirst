namespace Shorthand.UmbracoCodeFirst.Analyzers;

// Built-in Umbraco Data Types a property can reference by key, mapped to their editor so UCF109 can check them.
internal static class BuiltInDataTypeEditors {
    private static readonly Dictionary<Guid, string> _editors = new() {
        [new Guid("4309A3EA-0D78-4329-A06C-C80B036AF19A")] = "Umbraco.MediaPicker3",
        [new Guid("1B661F40-2242-4B44-B9CB-3990EE2B13C0")] = "Umbraco.MediaPicker3",
        [new Guid("AD9F0CF2-BDA2-45D5-9EA1-A63CFC873FD3")] = "Umbraco.MediaPicker3",
        [new Guid("0E63D883-B62B-4799-88C3-157F82E83ECC")] = "Umbraco.MediaPicker3",
    };

    public static string? GetEditorAlias(string? dataTypeKey) =>
        Guid.TryParse(dataTypeKey, out var key) && _editors.TryGetValue(key, out var editorAlias) ? editorAlias : null;
}
