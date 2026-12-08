using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

/// <summary>
/// Fixes UCF131: removes a <c>UCFHistoryCleanup</c> from a type it does not apply to, and removes an ignored or
/// negative day value (or <c>PreventCleanup</c>, to keep the days instead).
/// </summary>
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(InvalidHistoryCleanupCodeFixProvider)), Shared]
public sealed class InvalidHistoryCleanupCodeFixProvider : CodeFixProvider {
    internal const string RemoveAttributeKey = nameof(InvalidHistoryCleanupCodeFixProvider) + ".RemoveAttribute";
    internal const string RemoveIgnoredDaysKey = nameof(InvalidHistoryCleanupCodeFixProvider) + ".RemoveIgnoredDays";
    internal const string RemoveNegativeDaysKey = nameof(InvalidHistoryCleanupCodeFixProvider) + ".RemoveNegativeDays";
    internal const string RemovePreventCleanupKey = nameof(InvalidHistoryCleanupCodeFixProvider) + ".RemovePreventCleanup";

    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.InvalidHistoryCleanup];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if(root is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            var node = root.FindNode(diagnostic.Location.SourceSpan);
            var attribute = node.FirstAncestorOrSelf<AttributeSyntax>();
            if(attribute is null) {
                continue;
            }

            diagnostic.Properties.TryGetValue(InvalidHistoryCleanupAnalyzer.ReasonProperty, out var reason);
            if(reason == InvalidHistoryCleanupAnalyzer.WrongKindReason) {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        "Remove UCFHistoryCleanup",
                        _ => Task.FromResult(context.Document.WithSyntaxRoot(CodeFixHelpers.RemoveAttribute(root, attribute))),
                        RemoveAttributeKey),
                    diagnostic);
                continue;
            }

            if(node.FirstAncestorOrSelf<AttributeArgumentSyntax>()?.NameEquals?.Name.Identifier.ValueText is not { } dayArgument) {
                continue;
            }

            if(reason == InvalidHistoryCleanupAnalyzer.NegativeDaysReason) {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        $"Remove {dayArgument} to use the global setting",
                        _ => Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(
                            attribute, CodeFixHelpers.RemoveNamedArgument(attribute, dayArgument)))),
                        RemoveNegativeDaysKey),
                    diagnostic);
            } else if(reason == InvalidHistoryCleanupAnalyzer.IgnoredDaysReason) {
                // Both day values are ignored, so one action removes them all; Fix All then needs a single pass.
                var withoutDays = InvalidHistoryCleanupAnalyzer.DayArguments.Aggregate(attribute, CodeFixHelpers.RemoveNamedArgument);
                context.RegisterCodeFix(
                    CodeAction.Create(
                        "Remove the ignored day values",
                        _ => Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(attribute, withoutDays))),
                        RemoveIgnoredDaysKey),
                    diagnostic);
                context.RegisterCodeFix(
                    CodeAction.Create(
                        "Remove PreventCleanup to keep the day values",
                        _ => Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(
                            attribute,
                            CodeFixHelpers.RemoveNamedArgument(attribute, InvalidHistoryCleanupAnalyzer.PreventCleanup)))),
                        RemovePreventCleanupKey),
                    diagnostic);
            }
        }
    }
}
