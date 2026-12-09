using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.PropertyEditors;

namespace MyProject.Models;

// <snippet:range-keys>
[UCFDataType("Rating", typeof(UmbracoEditors.Integer), typeof(RatingConfiguration))]
public partial class RatingDataType;

public sealed class RatingConfiguration : UmbracoEditors.Integer.Configuration {
    public RatingConfiguration() {
        // Written to validationRange.min and validationRange.max, where Umbraco reads them.
        Min = 1;
        Max = 5;
        Step = 1;
    }
}
// </snippet:range-keys>

[UCFDataType("Date", typeof(UmbracoEditors.DateTime))]
public partial class DateDataType;

[UCFDataType("Toggle", typeof(UmbracoEditors.Boolean))]
public partial class ToggleDataType;

// <snippet:code-editor>
[UCFDataType("C# Snippet", typeof(UmbracoEditors.CodeEditor), typeof(CSharpSnippetConfiguration))]
public partial class CSharpSnippetDataType;

public sealed class CSharpSnippetConfiguration : UmbracoEditors.CodeEditor.Configuration {
    public CSharpSnippetConfiguration() {
        Language = UmbracoCodeEditorLanguages.CSharp;
        Height = 400;
        LineNumbers = true;
    }
}
// </snippet:code-editor>
