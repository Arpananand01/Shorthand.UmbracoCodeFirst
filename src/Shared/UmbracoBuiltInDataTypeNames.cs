namespace Shorthand.UmbracoCodeFirst;

/// <summary>
/// The names of the Data Types the Umbraco installer creates, as they appear in a fresh install.
/// </summary>
/// <remarks>
/// This file is linked into the Analyzers project, which cannot reference Umbraco, and into the Umbraco integration
/// tests, which check it against the Data Types listed by <c>UmbracoBuiltInDataTypes</c> in the Backoffice project.
/// </remarks>
internal static class UmbracoBuiltInDataTypeNames {
    internal static readonly string[] Names = [
        "Approved Color",
        "Checkbox list",
        "Date Picker",
        "Date Picker with time",
        "Date Time Picker (with time zone)",
        "Image Cropper",
        "Image Media Picker",
        "Label (bigint)",
        "Label (bytes)",
        "Label (datetime)",
        "Label (decimal)",
        "Label (integer)",
        "Label (pixels)",
        "Label (string)",
        "Label (time)",
        "List View - Content",
        "List View - Media",
        "Media Picker",
        "Numeric",
        "Radiobox",
        "Richtext editor",
        "Select List",
        "Single Document Picker",
        "Single Image Media Picker",
        "Single Media Picker",
        "Single Member Picker",
        "Single Select Dropdown",
        "Tags",
        "Textarea",
        "Textstring",
        "True/false",
        "Upload Article",
        "Upload Audio",
        "Upload File",
        "Upload Vector Graphics",
        "Upload Video",
        "URL Picker",
    ];
}
