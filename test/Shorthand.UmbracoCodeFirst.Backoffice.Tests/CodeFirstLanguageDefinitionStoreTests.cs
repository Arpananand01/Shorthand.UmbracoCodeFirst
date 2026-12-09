using Shorthand.UmbracoCodeFirst.Backoffice.Synchronization;
using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.Synchronization;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Services.OperationStatus;

namespace Shorthand.UmbracoCodeFirst.Backoffice.Tests;

public class CodeFirstLanguageDefinitionStoreTests {
    private readonly ILanguageService _languageService = A.Fake<ILanguageService>();
    private readonly Dictionary<string, string> _values = [];
    private readonly IKeyValueService _keyValueService = A.Fake<IKeyValueService>();

    public CodeFirstLanguageDefinitionStoreTests() {
        A.CallTo(() => _languageService.GetAsync(A<string>._)).Returns((ILanguage?)null);
        A.CallTo(() => _keyValueService.GetValue(A<string>._))
            .ReturnsLazily((string key) => _values.GetValueOrDefault(key));
        A.CallTo(() => _keyValueService.SetValue(A<string>._, A<string>._))
            .Invokes((string key, string value) => _values[key] = value);
        A.CallTo(() => _languageService.UpdateAsync(A<ILanguage>._, A<Guid>._))
            .ReturnsLazily((ILanguage language, Guid _) =>
                Attempt.SucceedWithStatus(LanguageOperationStatus.Success, language));
    }

    [Fact]
    public async Task ApplyAsync_MissingLanguage_CreatesItWithCultureNameAndRecordsOwnership_Async() {
        // Arrange
        ILanguage? created = null;
        A.CallTo(() => _languageService.CreateAsync(A<ILanguage>._, A<Guid>._))
            .ReturnsLazily((ILanguage language, Guid _) => {
                created = language;
                language.Id = 7;
                return Attempt.SucceedWithStatus(LanguageOperationStatus.Success, language);
            });

        // Act
        var status = await CreateStore().ApplyAsync(Language("sv-SE"), TestContext.Current.CancellationToken);

        // Assert
        status.ShouldBe(SynchronizationStatus.Created);
        created.ShouldNotBeNull().CultureName.ShouldBe(new System.Globalization.CultureInfo("sv-SE").EnglishName);
        _values[CodeFirstLanguageDefinitionStore.OwnershipKey("sv-SE")].ShouldBe("7");
    }

    [Fact]
    public async Task ApplyAsync_UnownedCustomizedLanguage_AdoptsItAndAppliesDeclaredSettings_Async() {
        // Arrange
        var existing = Existing("da-DK", "Dansk", isMandatory: true, fallbackIsoCode: "sv-SE", isDefault: true);

        // Act
        var status = await CreateStore().ApplyAsync(Language("da-DK"), TestContext.Current.CancellationToken);

        // Assert
        status.ShouldBe(SynchronizationStatus.Updated);
        existing.CultureName.ShouldBe("Dansk");
        existing.IsMandatory.ShouldBeFalse();
        existing.FallbackIsoCode.ShouldBeNull();
        existing.IsDefault.ShouldBeTrue();
        A.CallTo(() => _languageService.UpdateAsync(existing, A<Guid>._)).MustHaveHappenedOnceExactly();
        _values[CodeFirstLanguageDefinitionStore.OwnershipKey("da-DK")]
            .ShouldBe(existing.Id.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    [Fact]
    public async Task ApplyAsync_UnownedMatchingLanguage_AdoptsItAndMovesDefault_Async() {
        // Arrange
        var existing = Existing("en-US", "English (United States)");

        // Act
        var status = await CreateStore().ApplyAsync(
            Language("en-US", settings: new CodeFirstLanguageSettings(IsDefault: true)),
            TestContext.Current.CancellationToken);

        // Assert
        status.ShouldBe(SynchronizationStatus.Updated);
        existing.IsDefault.ShouldBeTrue();
        _values[CodeFirstLanguageDefinitionStore.OwnershipKey("en-US")].ShouldBe(existing.Id.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    [Fact]
    public async Task ApplyAsync_OwnedLanguage_UpdatesSettingsAndExplicitName_Async() {
        // Arrange
        var existing = Existing("nb-NO", "Norwegian", isMandatory: true);
        _values[CodeFirstLanguageDefinitionStore.OwnershipKey("nb-NO")] = existing.Id.ToString(System.Globalization.CultureInfo.InvariantCulture);

        // Act
        var status = await CreateStore().ApplyAsync(
            Language("nb-NO", "Norsk", new CodeFirstLanguageSettings(FallbackIsoCode: "en-US")),
            TestContext.Current.CancellationToken);

        // Assert
        status.ShouldBe(SynchronizationStatus.Updated);
        existing.CultureName.ShouldBe("Norsk");
        existing.IsMandatory.ShouldBeFalse();
        existing.FallbackIsoCode.ShouldBe("en-US");
    }

    [Fact]
    public async Task ApplyAsync_OwnedLanguageWithoutExplicitName_KeepsExistingName_Async() {
        // Arrange
        var existing = Existing("fi-FI", "Finnish from another host");
        _values[CodeFirstLanguageDefinitionStore.OwnershipKey("fi-FI")] = existing.Id.ToString(System.Globalization.CultureInfo.InvariantCulture);

        // Act
        var status = await CreateStore().ApplyAsync(Language("fi-FI"), TestContext.Current.CancellationToken);

        // Assert
        status.ShouldBe(SynchronizationStatus.Unchanged);
        existing.CultureName.ShouldBe("Finnish from another host");
    }

    private CodeFirstLanguageDefinitionStore CreateStore() => new(_languageService, _keyValueService);

    private ILanguage Existing(
            string isoCode,
            string name,
            bool isMandatory = false,
            string? fallbackIsoCode = null,
            bool isDefault = false) {
        var language = new Language(isoCode, name) {
            Id = 40 + _values.Count,
            IsMandatory = isMandatory,
            FallbackIsoCode = fallbackIsoCode,
            IsDefault = isDefault,
        };
        A.CallTo(() => _languageService.GetAsync(isoCode)).Returns(language);
        return language;
    }

    private static CodeFirstDefinition Language(
            string isoCode,
            string? name = null,
            CodeFirstLanguageSettings? settings = null) =>
        new(CodeFirstDefinitionKind.Language, isoCode, name ?? isoCode, null, [],
            Language: settings ?? new CodeFirstLanguageSettings());
}
