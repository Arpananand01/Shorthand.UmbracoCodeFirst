using VerifyFixCS = Shorthand.UmbracoCodeFirst.Analyzers.Tests.RoslynUtils.CSharpCodeFixVerifier<Shorthand.UmbracoCodeFirst.Analyzers.InvalidCollectionConfigurationTypeAnalyzer, Shorthand.UmbracoCodeFirst.Analyzers.InvalidCollectionConfigurationTypeCodeFixProvider>;

namespace Shorthand.UmbracoCodeFirst.Analyzers.Tests;

public class InvalidCollectionConfigurationTypeCodeFixTests : AnalyzerTestBase {
    [Fact]
    public async Task Inherit_ClassWithoutBase_AddsConfigurationBaseAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Shorthand.UmbracoCodeFirst.Metadata;
            public sealed class BlogCollection;
            [UCFDocument("Blog")]
            [UCFCollection([|typeof(BlogCollection)|])]
            public partial class Blog;
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Shorthand.UmbracoCodeFirst.Metadata;
            public sealed class BlogCollection : CodeFirstCollectionConfiguration;
            [UCFDocument("Blog")]
            [UCFCollection(typeof(BlogCollection))]
            public partial class Blog;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Inherit_ClassWithInterfaceAndBody_InsertsBaseFirstAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Shorthand.UmbracoCodeFirst.Metadata;
            [UCFDocument("Blog")]
            [UCFCollection([|typeof(BlogCollection)|])]
            public partial class Blog;
            public sealed class BlogCollection : System.IDisposable {
                public void Dispose() { }
            }
            """);
        var fixedSource = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            using Shorthand.UmbracoCodeFirst.Metadata;
            [UCFDocument("Blog")]
            [UCFCollection(typeof(BlogCollection))]
            public partial class Blog;
            public sealed class BlogCollection : CodeFirstCollectionConfiguration, System.IDisposable {
                public void Dispose() { }
            }
            """);

        // Act & Assert
        await VerifyFixCS.VerifyCodeFixAsync(source, fixedSource);
    }

    [Fact]
    public async Task Inherit_ClassWithOtherBase_OffersNoFixAsync() {
        // Arrange
        var source = Source("""
            using Shorthand.UmbracoCodeFirst.Attributes;
            [UCFDocument("Blog")]
            [UCFCollection([|typeof(BlogCollection)|])]
            public partial class Blog;
            public class SomeBase;
            public sealed class BlogCollection : SomeBase;
            """);

        // Act & Assert
        await VerifyFixCS.VerifyNoCodeFixAsync(source);
    }
}
