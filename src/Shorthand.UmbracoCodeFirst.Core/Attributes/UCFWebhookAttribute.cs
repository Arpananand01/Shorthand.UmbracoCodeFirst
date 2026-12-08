namespace Shorthand.UmbracoCodeFirst.Attributes;

/// <summary>Declares a code-first Umbraco webhook on a partial class.</summary>
/// <remarks>
/// <para>
/// Code declares what is the same in every environment: the name, events and content types. The URL and any
/// headers usually differ per environment and often contain secrets, so they are read from configuration when
/// synchronization runs: <c>Shorthand:UmbracoCodeFirst:Webhooks:&lt;alias&gt;:Url</c>,
/// <c>...:Headers</c> and the optional <c>...:Enabled</c> override.
/// </para>
/// <para>
/// When no URL is configured the webhook is still created, disabled, with a placeholder URL. Webhooks are
/// never deleted by synchronization; remove undeclared ones with the backoffice cleanup action.
/// </para>
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class UCFWebhookAttribute : Attribute {
    /// <summary>Initializes a webhook.</summary>
    /// <param name="name">The display name of the webhook.</param>
    public UCFWebhookAttribute(string name) {
        Name = name;
    }

    /// <summary>Gets the display name of the webhook.</summary>
    public string Name { get; }

    /// <summary>
    /// Gets or sets the alias that identifies the webhook, both for ownership and in configuration keys;
    /// when unset it is derived from the name.
    /// </summary>
    public string? Alias { get; set; }

    /// <summary>Gets or sets the description shown in the backoffice.</summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the aliases of the events that trigger the webhook, such as
    /// <see cref="Metadata.UmbracoWebhookEvents.ContentPublish"/>. All events must be of the same type
    /// (content, media, member and so on).
    /// </summary>
    public string[]? Events { get; set; }

    /// <summary>
    /// Gets or sets the <c>UCFDocument</c>, <c>UCFElementType</c> or <c>UCFMedia</c> classes whose items
    /// trigger the webhook; when unset, every item does. Only some content and media events support this filter.
    /// </summary>
    public Type[]? ContentTypes { get; set; }

    /// <summary>
    /// Gets or sets whether the webhook is enabled once a URL is configured. Defaults to <see langword="true"/>;
    /// configuration can override it per environment.
    /// </summary>
    public bool Enabled { get; set; } = true;
}
