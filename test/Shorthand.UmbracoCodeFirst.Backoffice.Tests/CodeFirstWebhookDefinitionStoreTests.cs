using System.Reflection;
using Microsoft.Extensions.Configuration;
using Shorthand.UmbracoCodeFirst.Backoffice.Synchronization;
using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.Synchronization;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Services.OperationStatus;

namespace Shorthand.UmbracoCodeFirst.Backoffice.Tests;

public class CodeFirstWebhookDefinitionStoreTests {
    private static readonly Guid _blogPostKey = Guid.Parse("8f2c1d64-56a9-4d5b-9a63-1f7b2c3d4e5f");
    private static readonly Guid _photoKey = Guid.Parse("1a2b3c4d-5e6f-4a1b-8c2d-3e4f5a6b7c8d");

    private readonly IWebhookService _webhookService = A.Fake<IWebhookService>();
    private readonly IKeyValueService _keyValueService = A.Fake<IKeyValueService>();
    private readonly IContentTypeService _contentTypeService = A.Fake<IContentTypeService>();
    private readonly IMediaTypeService _mediaTypeService = A.Fake<IMediaTypeService>();
    private readonly Dictionary<string, string> _values = [];
    private readonly Dictionary<Guid, IWebhook> _webhooks = [];

    public CodeFirstWebhookDefinitionStoreTests() {
        A.CallTo(() => _keyValueService.GetValue(A<string>._))
            .ReturnsLazily((string key) => _values.GetValueOrDefault(key));
        A.CallTo(() => _keyValueService.SetValue(A<string>._, A<string>._))
            .Invokes((string key, string value) => _values[key] = value);
        A.CallTo(() => _webhookService.GetAsync(A<Guid>._))
            .ReturnsLazily((Guid key) => _webhooks.GetValueOrDefault(key));
        A.CallTo(() => _webhookService.CreateAsync(A<IWebhook>._))
            .ReturnsLazily((IWebhook webhook) => {
                webhook.Key = Guid.NewGuid();
                _webhooks[webhook.Key] = webhook;
                return Attempt.SucceedWithStatus(WebhookOperationStatus.Success, webhook);
            });
        A.CallTo(() => _webhookService.UpdateAsync(A<IWebhook>._))
            .ReturnsLazily((IWebhook webhook) => Attempt.SucceedWithStatus(WebhookOperationStatus.Success, webhook));

        A.CallTo(() => _contentTypeService.Get(A<string>._)).Returns(null);
        A.CallTo(() => _mediaTypeService.Get(A<string>._)).Returns(null);
        var blogPost = A.Fake<IContentType>();
        A.CallTo(() => blogPost.Key).Returns(_blogPostKey);
        A.CallTo(() => _contentTypeService.Get("blogPost")).Returns(blogPost);
        var photo = A.Fake<IMediaType>();
        A.CallTo(() => photo.Key).Returns(_photoKey);
        A.CallTo(() => _mediaTypeService.Get("photo")).Returns(photo);
    }

    [Fact]
    public async Task ApplyAsync_ConfiguredUrlAndHeaders_CreatesEnabledWebhookAndRecordsOwnership_Async() {
        // Arrange
        var store = CreateStore(new() {
            ["Shorthand:UmbracoCodeFirst:Webhooks:search:Url"] = "https://search.example.com/hook",
            ["Shorthand:UmbracoCodeFirst:Webhooks:search:Headers:X-Api-Key"] = "secret",
        });

        // Act
        var result = await store.ApplyAsync(Webhook("search", contentTypes: ["blogPost", "photo"]), TestContext.Current.CancellationToken);

        // Assert
        result.Status.ShouldBe(SynchronizationStatus.Created);
        result.Message.ShouldBeNull();
        var webhook = _webhooks.Values.ShouldHaveSingleItem();
        webhook.Name.ShouldBe("Search");
        webhook.Description.ShouldBe("Reindexes posts");
        webhook.Url.ShouldBe("https://search.example.com/hook");
        webhook.Enabled.ShouldBeTrue();
        webhook.Events.ShouldBe(["Umbraco.ContentPublish"]);
        webhook.ContentTypeKeys.ShouldBe([_blogPostKey, _photoKey]);
        webhook.Headers.ShouldBe(new Dictionary<string, string> { ["X-Api-Key"] = "secret" });
        _values[CodeFirstWebhookDefinitionStore.OwnershipKey("search")].ShouldBe(webhook.Key.ToString());
    }

    [Fact]
    public async Task ApplyAsync_MissingUrl_CreatesDisabledWebhookWithPlaceholderAndExplains_Async() {
        // Arrange
        var store = CreateStore([]);

        // Act
        var result = await store.ApplyAsync(Webhook("search"), TestContext.Current.CancellationToken);

        // Assert
        result.Status.ShouldBe(SynchronizationStatus.Created);
        result.Message.ShouldBe("No URL is configured (Shorthand:UmbracoCodeFirst:Webhooks:search:Url), so the webhook is disabled.");
        var webhook = _webhooks.Values.ShouldHaveSingleItem();
        webhook.Url.ShouldBe(CodeFirstWebhookDefinitionStore.PlaceholderUrl);
        webhook.Enabled.ShouldBeFalse();
    }

    [Fact]
    public async Task ApplyAsync_UrlConfiguredLater_UpdatesUrlAndEnablesWebhook_Async() {
        // Arrange
        await CreateStore([]).ApplyAsync(Webhook("search"), TestContext.Current.CancellationToken);
        var store = CreateStore(new() { ["Shorthand:UmbracoCodeFirst:Webhooks:search:Url"] = "https://search.example.com/hook" });

        // Act
        var result = await store.ApplyAsync(Webhook("search"), TestContext.Current.CancellationToken);

        // Assert
        result.Status.ShouldBe(SynchronizationStatus.Updated);
        result.Message.ShouldBeNull();
        var webhook = _webhooks.Values.ShouldHaveSingleItem();
        webhook.Url.ShouldBe("https://search.example.com/hook");
        webhook.Enabled.ShouldBeTrue();
        A.CallTo(() => _webhookService.UpdateAsync(A<IWebhook>._)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task ApplyAsync_NothingChanged_ReturnsUnchangedWithoutUpdating_Async() {
        // Arrange
        var store = CreateStore(new() {
            ["Shorthand:UmbracoCodeFirst:Webhooks:search:Url"] = "https://search.example.com/hook",
            ["Shorthand:UmbracoCodeFirst:Webhooks:search:Headers:X-Api-Key"] = "secret",
        });
        await store.ApplyAsync(Webhook("search", contentTypes: ["blogPost"]), TestContext.Current.CancellationToken);

        // Act
        var result = await store.ApplyAsync(Webhook("search", contentTypes: ["blogPost"]), TestContext.Current.CancellationToken);

        // Assert
        result.Status.ShouldBe(SynchronizationStatus.Unchanged);
        A.CallTo(() => _webhookService.UpdateAsync(A<IWebhook>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task ApplyAsync_ConfiguredEnabledFalse_OverridesDeclaredEnabled_Async() {
        // Arrange
        var store = CreateStore(new() {
            ["Shorthand:UmbracoCodeFirst:Webhooks:search:Url"] = "https://search.example.com/hook",
            ["Shorthand:UmbracoCodeFirst:Webhooks:search:Enabled"] = "false",
        });

        // Act
        await store.ApplyAsync(Webhook("search"), TestContext.Current.CancellationToken);

        // Assert
        _webhooks.Values.ShouldHaveSingleItem().Enabled.ShouldBeFalse();
    }

    [Fact]
    public async Task ApplyAsync_HeadersEditedInBackoffice_ReplacesThemWithConfiguredHeaders_Async() {
        // Arrange
        var store = CreateStore(new() {
            ["Shorthand:UmbracoCodeFirst:Webhooks:search:Url"] = "https://search.example.com/hook",
            ["Shorthand:UmbracoCodeFirst:Webhooks:search:Headers:X-Api-Key"] = "secret",
        });
        await store.ApplyAsync(Webhook("search"), TestContext.Current.CancellationToken);
        var webhook = _webhooks.Values.Single();
        webhook.Headers = new Dictionary<string, string> { ["X-Api-Key"] = "changed", ["X-Extra"] = "manual" };

        // Act
        var result = await store.ApplyAsync(Webhook("search"), TestContext.Current.CancellationToken);

        // Assert
        result.Status.ShouldBe(SynchronizationStatus.Updated);
        webhook.Headers.ShouldBe(new Dictionary<string, string> { ["X-Api-Key"] = "secret" });
    }

    [Fact]
    public async Task ApplyAsync_OwnedWebhookDeletedInBackoffice_CreatesItAgain_Async() {
        // Arrange
        var store = CreateStore([]);
        await store.ApplyAsync(Webhook("search"), TestContext.Current.CancellationToken);
        var firstKey = _webhooks.Keys.Single();
        _webhooks.Clear();

        // Act
        var result = await store.ApplyAsync(Webhook("search"), TestContext.Current.CancellationToken);

        // Assert
        result.Status.ShouldBe(SynchronizationStatus.Created);
        var recreated = _webhooks.Values.ShouldHaveSingleItem();
        recreated.Key.ShouldNotBe(firstKey);
        _values[CodeFirstWebhookDefinitionStore.OwnershipKey("search")].ShouldBe(recreated.Key.ToString());
    }

    [Fact]
    public async Task ApplyAsync_UnknownContentType_Throws_Async() {
        // Arrange
        var store = CreateStore([]);

        // Act
        var exception = await Should.ThrowAsync<InvalidOperationException>(
            () => store.ApplyAsync(Webhook("search", contentTypes: ["missing"]), TestContext.Current.CancellationToken));

        // Assert
        exception.Message.ShouldBe("Content type 'missing' does not exist.");
        _webhooks.ShouldBeEmpty();
    }

    [Fact]
    public async Task ApplyAsync_CreateRejected_ThrowsWithOperationStatus_Async() {
        // Arrange
        A.CallTo(() => _webhookService.CreateAsync(A<IWebhook>._))
            .ReturnsLazily((IWebhook webhook) => Attempt.FailWithStatus(WebhookOperationStatus.NoEvents, webhook));
        var store = CreateStore([]);

        // Act
        var exception = await Should.ThrowAsync<InvalidOperationException>(
            () => store.ApplyAsync(Webhook("search"), TestContext.Current.CancellationToken));

        // Assert
        exception.Message.ShouldBe("Could not create webhook 'search': NoEvents.");
        _values.ShouldBeEmpty();
    }

    [Fact]
    public void UmbracoWebhookEvents_Constants_MatchUmbracoEventAliases() {
        // Arrange
        static Dictionary<string, string?> Constants(Type type) => type
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral)
            .ToDictionary(field => field.Name, field => (string?)field.GetRawConstantValue());

        // Act
        var codeFirst = Constants(typeof(UmbracoWebhookEvents));
        var umbraco = Constants(typeof(Umbraco.Cms.Core.Constants.WebhookEvents.Aliases));

        // Assert
        codeFirst.ShouldBe(umbraco, ignoreOrder: true);
    }

    private CodeFirstWebhookDefinitionStore CreateStore(Dictionary<string, string?> settings) =>
        new(_webhookService, _keyValueService, _contentTypeService, _mediaTypeService,
            new ConfigurationBuilder().AddInMemoryCollection(settings).Build());

    private static CodeFirstDefinition Webhook(string alias, IReadOnlyList<string>? contentTypes = null) =>
        new(CodeFirstDefinitionKind.Webhook, alias, "Search", null, [],
            Webhook: new CodeFirstWebhookSettings("Reindexes posts", ["Umbraco.ContentPublish"], contentTypes ?? []));
}
