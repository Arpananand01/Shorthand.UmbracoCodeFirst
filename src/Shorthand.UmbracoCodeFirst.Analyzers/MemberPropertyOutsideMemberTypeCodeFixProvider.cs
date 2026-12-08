using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Shorthand.UmbracoCodeFirst.Analyzers;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(MemberPropertyOutsideMemberTypeCodeFixProvider)), Shared]
public sealed class MemberPropertyOutsideMemberTypeCodeFixProvider : CodeFixProvider {
    internal const string UsePropertyKey = nameof(MemberPropertyOutsideMemberTypeCodeFixProvider) + ".UseProperty";
    internal const string RemoveOtherKey = nameof(MemberPropertyOutsideMemberTypeCodeFixProvider) + ".RemoveOther";

    private static readonly string[] _memberOnlyArguments = ["IsSensitive", "MemberCanEdit", "MemberCanView"];

    public override ImmutableArray<string> FixableDiagnosticIds =>
        [CodeFirstDiagnosticIds.MemberPropertyOutsideMemberType];

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context) {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if(root is null) {
            return;
        }

        foreach(var diagnostic in context.Diagnostics) {
            var attribute = root.FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<AttributeSyntax>();
            if(attribute is null) {
                continue;
            }

            diagnostic.Properties.TryGetValue(MemberPropertyOutsideMemberTypeAnalyzer.ReasonProperty, out var reason);
            if(reason == MemberPropertyOutsideMemberTypeAnalyzer.NotMemberTypeReason) {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        "Use UCFProperty",
                        _ => Task.FromResult(context.Document.WithSyntaxRoot(
                            root.ReplaceNode(attribute, ToPropertyAttribute(attribute)))),
                        UsePropertyKey),
                    diagnostic);
            } else if(reason == MemberPropertyOutsideMemberTypeAnalyzer.CombinedAttributeReason) {
                context.RegisterCodeFix(
                    CodeAction.Create(
                        "Remove the other property attribute",
                        cancellationToken => RemoveOtherPropertyAttributesAsync(
                            context.Document, attribute, cancellationToken),
                        RemoveOtherKey),
                    diagnostic);
            }
        }
    }

    private static AttributeSyntax ToPropertyAttribute(AttributeSyntax attribute) {
        var renamed = attribute.WithName(RenameAttribute(attribute.Name));
        if(renamed.ArgumentList is null) {
            return renamed;
        }

        var arguments = renamed.ArgumentList.Arguments;
        while(arguments.FirstOrDefault(static argument =>
                  _memberOnlyArguments.Contains(argument.NameEquals?.Name.Identifier.ValueText)) is { } memberOnly) {
            arguments = arguments.Remove(memberOnly);
        }

        return renamed.WithArgumentList(renamed.ArgumentList.WithArguments(arguments));
    }

    private static NameSyntax RenameAttribute(NameSyntax name) {
        return name switch {
            QualifiedNameSyntax qualified => qualified.WithRight((SimpleNameSyntax)RenameAttribute(qualified.Right)),
            AliasQualifiedNameSyntax aliased => aliased.WithName((SimpleNameSyntax)RenameAttribute(aliased.Name)),
            IdentifierNameSyntax identifier => identifier.WithIdentifier(SyntaxFactory.Identifier(
                identifier.Identifier.LeadingTrivia,
                identifier.Identifier.ValueText.Replace("UCFMemberProperty", "UCFProperty"),
                identifier.Identifier.TrailingTrivia)),
            _ => name,
        };
    }

    private static async Task<Document> RemoveOtherPropertyAttributesAsync(
            Document document,
            AttributeSyntax memberAttribute,
            CancellationToken cancellationToken) {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var property = memberAttribute.FirstAncestorOrSelf<PropertyDeclarationSyntax>();
        if(root is null || semanticModel is null || property is null) {
            return document;
        }

        var others = property.AttributeLists
            .SelectMany(static list => list.Attributes)
            .Where(attribute => {
                var attributeClass = (semanticModel.GetSymbolInfo(attribute, cancellationToken).Symbol as IMethodSymbol)
                    ?.ContainingType;
                return CodeFirstAnalyzerHelpers.IsPropertyAttribute(attributeClass)
                    && attributeClass!.Name != "UCFMemberPropertyAttribute";
            })
            .ToArray();
        if(others.Length == 0) {
            return document;
        }

        // Track the attributes so they can be removed one by one from the changing tree.
        var tracked = root.TrackNodes(others);
        foreach(var other in others) {
            var current = tracked.GetCurrentNode(other);
            if(current is not null) {
                tracked = CodeFixHelpers.RemoveAttribute(tracked, current);
            }
        }

        return document.WithSyntaxRoot(tracked);
    }
}
