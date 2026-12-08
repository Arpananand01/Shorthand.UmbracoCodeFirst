using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils;

/// <summary>
/// Verifies code fixes for diagnostics the source generator reports. The test compilation references the real
/// Core assembly (and the running runtime) instead of attribute stubs, because the generator reads the attributes
/// in detail.
/// </summary>
public static class GeneratorCodeFixVerifier<TCodeFix>
    where TCodeFix : CodeFixProvider, new() {
    public static DiagnosticResult Diagnostic(string diagnosticId)
        => CSharpCodeFixVerifier<GeneratorDiagnosticsAnalyzer, TCodeFix, DefaultVerifier>.Diagnostic(diagnosticId);

    public static async Task VerifyCodeFixAsync(
        string source,
        string fixedSource,
        string? equivalenceKey = null,
        params DiagnosticResult[] expected) {
        var test = new Test {
            TestCode = source,
            FixedCode = fixedSource,
            CodeActionEquivalenceKey = equivalenceKey,
        };

        test.ExpectedDiagnostics.AddRange(expected);
        await test.RunAsync(CancellationToken.None);
    }

    public sealed class Test : CSharpCodeFixTest<GeneratorDiagnosticsAnalyzer, TCodeFix, DefaultVerifier> {
        private static readonly MetadataReference[] _references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Append(typeof(UCFDataTypeAttribute).Assembly.Location)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(static path => (MetadataReference)MetadataReference.CreateFromFile(path))
            .ToArray();

        public Test() {
            // The runtime's own assemblies are the references, matching the Core assembly's target framework.
            ReferenceAssemblies = new ReferenceAssemblies("net");
            TestState.AdditionalReferences.AddRange(_references);
            CodeFixTestBehaviors = CodeFixTestBehaviors.SkipLocalDiagnosticCheck;
            CompilerDiagnostics = CompilerDiagnostics.None;
        }
    }
}
