using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MandatoryMessageWithoutMandatoryCodeFixProvider)), Shared]
public sealed class MandatoryMessageWithoutMandatoryCodeFixProvider : CodeFixProvider {
    internal const string SetMandatoryKey = nameof(MandatoryMessageWithoutMandatoryCodeFixProvider) + ".SetMandatory";
    internal const string RemoveMessageKey = nameof(MandatoryMessageWithoutMandatoryCodeFixProvider) + ".RemoveMessage";

    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.MandatoryMessageWithoutMandatory];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if(root is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            var argument = root.FindNode(diagnostic.Location.SourceSpan)
                .FirstAncestorOrSelf<AttributeArgumentSyntax>();
            if(argument?.NameEquals?.Name.Identifier.ValueText != "MandatoryMessage"
                || argument.Parent is not AttributeArgumentListSyntax argumentList) {
                continue;
            }

            context.RegisterCodeFix(
                CodeAction.Create(
                    "Set Mandatory = true",
                    _ => Task.FromResult(context.Document.WithSyntaxRoot(
                        root.ReplaceNode(argumentList, SetMandatory(argumentList, argument)))),
                    SetMandatoryKey),
                diagnostic);
            context.RegisterCodeFix(
                CodeAction.Create(
                    "Remove MandatoryMessage",
                    _ => Task.FromResult(context.Document.WithSyntaxRoot(
                        root.ReplaceNode(argumentList, argumentList.WithArguments(argumentList.Arguments.Remove(argument))))),
                    RemoveMessageKey),
                diagnostic);
        }
    }

    private static AttributeArgumentListSyntax SetMandatory(
            AttributeArgumentListSyntax argumentList,
            AttributeArgumentSyntax messageArgument) {
        var trueLiteral = SyntaxFactory.LiteralExpression(SyntaxKind.TrueLiteralExpression);
        var existing = argumentList.Arguments
            .FirstOrDefault(static argument => argument.NameEquals?.Name.Identifier.ValueText == "Mandatory");
        if(existing is not null) {
            return argumentList.ReplaceNode(existing.Expression, trueLiteral.WithTriviaFrom(existing.Expression));
        }

        var mandatory = SyntaxFactory.AttributeArgument(
            SyntaxFactory.NameEquals(SyntaxFactory.IdentifierName("Mandatory")),
            null,
            trueLiteral);
        var index = argumentList.Arguments.IndexOf(messageArgument);
        return argumentList.WithArguments(argumentList.Arguments.Insert(index, mandatory));
    }
}
