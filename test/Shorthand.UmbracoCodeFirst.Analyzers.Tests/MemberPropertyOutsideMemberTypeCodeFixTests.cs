using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.MemberPropertyOutsideMemberTypeAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.MemberPropertyOutsideMemberTypeCodeFixProvider>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class MemberPropertyOutsideMemberTypeCodeFixTests : AnalyzerTestBase {
    [Fact]
    public async Task UseProperty_MemberPropertyOnDocument_RenamesAndDropsMemberSettingsAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [[|UCFMemberProperty("Notes", "text", Mandatory = true, IsSensitive = true, MemberCanView = true)|]]
                public string? Notes { get; }
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Article")]
            public partial class Article {
                [UCFProperty("Notes", "text", Mandatory = true)]
                public string? Notes { get; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source, fixedSource, MemberPropertyOutsideMemberTypeCodeFixProvider.UsePropertyKey);
    }

    [Fact]
    public async Task UseProperty_AttributeSuffixAndQualifiedName_KeepsNameFormAsync() {
        // Arrange
        var source = Source("""
            [Shorthand.UmbracoCodeFirst.Attributes.UCFDocument("Article")]
            public partial class Article {
                [[|Shorthand.UmbracoCodeFirst.Attributes.UCFMemberPropertyAttribute("Notes", "text", MemberCanEdit = true)|]]
                public string? Notes { get; }
            }
            """);
        var fixedSource = Source("""
            [Shorthand.UmbracoCodeFirst.Attributes.UCFDocument("Article")]
            public partial class Article {
                [Shorthand.UmbracoCodeFirst.Attributes.UCFPropertyAttribute("Notes", "text")]
                public string? Notes { get; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source, fixedSource, MemberPropertyOutsideMemberTypeCodeFixProvider.UsePropertyKey);
    }

    [Fact]
    public async Task RemoveOther_MemberPropertyWithProperty_RemovesPropertyAttributeAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFMember("Member Profile")]
            public partial class MemberProfile {
                [UCFProperty("Notes", "text")]
                [[|UCFMemberProperty("Notes", "text", IsSensitive = true)|]]
                public string? Notes { get; set; }
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFMember("Member Profile")]
            public partial class MemberProfile {
                [UCFMemberProperty("Notes", "text", IsSensitive = true)]
                public string? Notes { get; set; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source, fixedSource, MemberPropertyOutsideMemberTypeCodeFixProvider.RemoveOtherKey);
    }

    [Fact]
    public async Task RemoveOther_SharedAttributeList_RemovesOnlyPropertyAttributeAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFMember("Member Profile")]
            public partial class MemberProfile {
                [UCFProperty("Notes", "text"), [|UCFMemberProperty("Notes", "text", IsSensitive = true)|]]
                public string? Notes { get; set; }
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFMember("Member Profile")]
            public partial class MemberProfile {
                [UCFMemberProperty("Notes", "text", IsSensitive = true)]
                public string? Notes { get; set; }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(
            source, fixedSource, MemberPropertyOutsideMemberTypeCodeFixProvider.RemoveOtherKey);
    }
}
