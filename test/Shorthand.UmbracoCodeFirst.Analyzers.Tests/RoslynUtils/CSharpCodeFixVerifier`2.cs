// Code from the Visual Studio analyzer project

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils;

public static partial class CSharpCodeFixVerifier<TAnalyzer, TCodeFix>
    where TAnalyzer : DiagnosticAnalyzer, new()
    where TCodeFix : CodeFixProvider, new() {
    /// <inheritdoc cref="CodeFixVerifier{TAnalyzer, TCodeFix, TTest, TVerifier}.Diagnostic()"/>
    public static DiagnosticResult Diagnostic()
        => CSharpCodeFixVerifier<TAnalyzer, TCodeFix, DefaultVerifier>.Diagnostic();

    /// <inheritdoc cref="CodeFixVerifier{TAnalyzer, TCodeFix, TTest, TVerifier}.Diagnostic(string)"/>
    public static DiagnosticResult Diagnostic(string diagnosticId)
        => CSharpCodeFixVerifier<TAnalyzer, TCodeFix, DefaultVerifier>.Diagnostic(diagnosticId);

    /// <inheritdoc cref="CodeFixVerifier{TAnalyzer, TCodeFix, TTest, TVerifier}.Diagnostic(DiagnosticDescriptor)"/>
    public static DiagnosticResult Diagnostic(DiagnosticDescriptor descriptor)
        => CSharpCodeFixVerifier<TAnalyzer, TCodeFix, DefaultVerifier>.Diagnostic(descriptor);

    /// <inheritdoc cref="CodeFixVerifier{TAnalyzer, TCodeFix, TTest, TVerifier}.VerifyAnalyzerAsync(string, DiagnosticResult[])"/>
    public static async Task VerifyAnalyzerAsync(string source, params DiagnosticResult[] expected) {
        var test = new Test {
            TestCode = source
        };

        test.ExpectedDiagnostics.AddRange(expected);
        await test.RunAsync(CancellationToken.None);
    }

    public static async Task VerifyAnalyzerAsync(
        string source,
        IEnumerable<(string path, string content)> additionalFiles,
        params DiagnosticResult[] expected) {
        var test = new Test {
            TestCode = source
        };

        foreach(var additionalFile in additionalFiles) {
            test.TestState.AdditionalFiles.Add(additionalFile);
        }

        test.ExpectedDiagnostics.AddRange(expected);
        await test.RunAsync(CancellationToken.None);
    }

    /// <inheritdoc cref="CodeFixVerifier{TAnalyzer, TCodeFix, TTest, TVerifier}.VerifyCodeFixAsync(string, string)"/>
    public static async Task VerifyCodeFixAsync(string source, string fixedSource)
        => await VerifyCodeFixAsync(source, DiagnosticResult.EmptyDiagnosticResults, fixedSource);

    /// <inheritdoc cref="CodeFixVerifier{TAnalyzer, TCodeFix, TTest, TVerifier}.VerifyCodeFixAsync(string, DiagnosticResult, string)"/>
    public static async Task VerifyCodeFixAsync(string source, DiagnosticResult expected, string fixedSource)
        => await VerifyCodeFixAsync(source, new[] { expected }, fixedSource);

    /// <inheritdoc cref="CodeFixVerifier{TAnalyzer, TCodeFix, TTest, TVerifier}.VerifyCodeFixAsync(string, DiagnosticResult[], string)"/>
    public static async Task VerifyCodeFixAsync(string source, DiagnosticResult[] expected, string fixedSource) {
        var test = new Test {
            TestCode = source,
            FixedCode = fixedSource
        };

        test.ExpectedDiagnostics.AddRange(expected);
        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies a code fix, choosing the code action by its equivalence key and adding additional files.</summary>
    public static async Task VerifyCodeFixAsync(
        string source,
        string fixedSource,
        string? equivalenceKey,
        IEnumerable<(string path, string content)>? additionalFiles = null,
        int numberOfIterations = 1) {
        var test = new Test {
            TestCode = source,
            FixedCode = fixedSource,
            CodeActionEquivalenceKey = equivalenceKey,
            NumberOfFixAllIterations = numberOfIterations,
        };

        foreach(var additionalFile in additionalFiles ?? []) {
            test.TestState.AdditionalFiles.Add(additionalFile);
            test.FixedState.AdditionalFiles.Add(additionalFile);
        }

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>Verifies that no code action with the given equivalence key is offered.</summary>
    public static async Task VerifyNoCodeFixAsync(
        string source,
        string? equivalenceKey = null,
        IEnumerable<(string path, string content)>? additionalFiles = null) {
        var test = new Test {
            TestCode = source,
            FixedCode = source,
            CodeActionEquivalenceKey = equivalenceKey,
        };

        foreach(var additionalFile in additionalFiles ?? []) {
            test.TestState.AdditionalFiles.Add(additionalFile);
            test.FixedState.AdditionalFiles.Add(additionalFile);
        }

        await test.RunAsync(CancellationToken.None);
    }
}
