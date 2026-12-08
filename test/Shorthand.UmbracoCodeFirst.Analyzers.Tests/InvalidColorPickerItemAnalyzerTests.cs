using VerifyCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpAnalyzerVerifier<Shorthand.UmbracoCodeFirst.Analyzers.InvalidColorPickerItemAnalyzer>;
using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.InvalidColorPickerItemAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.InvalidColorPickerItemCodeFixProvider>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class InvalidColorPickerItemAnalyzerTests : AnalyzerTestBase {
    private const string _invalidHexMessage = "is not a 3, 6 or 8 digit hex color, and Umbraco rejects the Data Type";

    [Fact]
    public async Task Analyze_ValidColors_ReportsNothingAsync() {
        // Arrange
        var source = Source("""
            using System.Collections.Generic;
            using Shorthand.UmbracoCodeFirst.Metadata;
            public class Colors {
                public List<CodeFirstColorPickerItem> Items { get; } = [
                    new("#ff0000", "Red"),
                    new("0F0"),
                    new CodeFirstColorPickerItem("0000ff80", "Translucent blue"),
                ];
            }
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }

    [Theory]
    [InlineData("red")]
    [InlineData("#ff00")]
    [InlineData("#gg0000")]
    [InlineData(" ff0000")]
    [InlineData("")]
    public async Task Analyze_InvalidHexInConstructor_ReportsValueAsync(string value) {
        // Arrange
        var source = Source($$"""
            using Shorthand.UmbracoCodeFirst.Metadata;
            public class Colors {
                public CodeFirstColorPickerItem Item { get; } = new({|#0:"{{value}}"|}, "Label");
            }
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.InvalidColorPickerItem)
                .WithLocation(0)
                .WithArguments(value, _invalidHexMessage));
    }

    [Fact]
    public async Task Analyze_InvalidHexInWithAndInitializer_ReportsValuesAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Metadata;
            public class Colors {
                private const string _blue = "blue";
                public CodeFirstColorPickerItem Changed { get; } = new CodeFirstColorPickerItem("ff0000") with { Value = {|#0:"#12"|} };
                public CodeFirstColorPickerItem Initialized { get; } = new("00ff00") { Value = {|#1:_blue|} };
            }
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.InvalidColorPickerItem).WithLocation(0).WithArguments("#12", _invalidHexMessage),
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.InvalidColorPickerItem).WithLocation(1).WithArguments("blue", _invalidHexMessage));
    }

    [Fact]
    public async Task Analyze_NonConstantValue_ReportsNothingAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Metadata;
            public class Colors {
                public static CodeFirstColorPickerItem Create(string value) => new(value);
            }
            """);

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(source);
    }

    [Theory]
    [InlineData("List<CodeFirstColorPickerItem> Items { get; } = [new(\"#FF0000\", \"Red\"), new(\"00ff00\"), {|#0:new(\"ff0000\", \"Also red\")|}];")]
    [InlineData("CodeFirstColorPickerItem[] Items { get; } = new[] { new CodeFirstColorPickerItem(\"fff\"), {|#0:new CodeFirstColorPickerItem(\"#ffffff\")|} };")]
    [InlineData("List<CodeFirstColorPickerItem> Items { get; } = new() { new(\"ff0000\"), {|#0:new(\"FF0000\")|} };")]
    public async Task Analyze_DuplicateColorInList_ReportsRepeatedItemAsync(string member) {
        // Arrange
        var source = Source($$"""
            using System.Collections.Generic;
            using Shorthand.UmbracoCodeFirst.Metadata;
            public class Colors {
                public {{member}}
            }
            """);
        var (value, first) = member.Contains("fff\"", StringComparison.Ordinal)
            ? ("#ffffff", "fff")
            : member.Contains("Also red", StringComparison.Ordinal) ? ("ff0000", "#FF0000") : ("FF0000", "ff0000");

        // Act & Assert
        await VerifyCS.VerifyAnalyzerAsync(
            source,
            VerifyCS.Diagnostic(CodeFirstDiagnosticIds.InvalidColorPickerItem)
                .WithLocation(0)
                .WithArguments(value, $"repeats '{first}' in the same list, and Umbraco rejects duplicate colors"));
    }

    [Fact]
    public async Task CodeFix_DuplicateInCollectionExpression_RemovesItemAsync() {
        // Arrange
        var source = Source("""
            using System.Collections.Generic;
            using Shorthand.UmbracoCodeFirst.Metadata;
            public class Colors {
                public List<CodeFirstColorPickerItem> Items { get; } = [
                    new("ff0000", "Red"),
                    [|new("#FF0000", "Also red")|],
                    new("00ff00", "Green"),
                ];
            }
            """);
        var fixedSource = Source("""
            using System.Collections.Generic;
            using Shorthand.UmbracoCodeFirst.Metadata;
            public class Colors {
                public List<CodeFirstColorPickerItem> Items { get; } = [
                    new("ff0000", "Red"),
                    new("00ff00", "Green"),
                ];
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource, InvalidColorPickerItemCodeFixProvider.RemoveDuplicateKey);
    }

    [Fact]
    public async Task CodeFix_DuplicateInArrayInitializer_RemovesItemAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Metadata;
            public class Colors {
                public CodeFirstColorPickerItem[] Items { get; } = new[] { new CodeFirstColorPickerItem("fff"), [|new CodeFirstColorPickerItem("ffffff")|] };
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Metadata;
            public class Colors {
                public CodeFirstColorPickerItem[] Items { get; } = new[] { new CodeFirstColorPickerItem("fff") };
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource, InvalidColorPickerItemCodeFixProvider.RemoveDuplicateKey);
    }
}
