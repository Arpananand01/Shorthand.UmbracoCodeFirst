# Webhooks

Umbraco webhooks post a JSON payload to a URL when something happens, such as a page being
published. Code First declares the part of a webhook that is the same in every environment and
reads the rest from configuration.

## Declaring a webhook

Declare one partial class per webhook with `UCFWebhook`:

```csharp
using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;

[UCFWebhook(
    "Search index",
    Description = "Reindexes blog posts",
    Events = [UmbracoWebhookEvents.ContentPublish, UmbracoWebhookEvents.ContentUnpublish],
    ContentTypes = [typeof(BlogPost)])]
public partial class SearchIndexWebhook;
```

| Argument | Kind | Description |
| -------- | ---- | ----------- |
| `name` | ctor | Display name. |
| `Alias` | named (optional) | Identifies the webhook and names its configuration section; derived from `name` when omitted (`searchIndex` above). Letters, digits, `_` and `-` only. |
| `Description` | named (optional) | Description shown in the backoffice. |
| `Events` | named | The events that trigger the webhook. Use the constants in `UmbracoWebhookEvents`; any other string is passed on as a custom event alias. |
| `ContentTypes` | named (optional) | `UCFDocument`, `UCFElementType` or `UCFMedia` classes; only their items trigger the webhook. When omitted, every item does. |
| `Enabled` | named (optional) | Whether the webhook is enabled once a URL is configured. Defaults to `true`. |

The URL and headers are deliberately not part of the attribute: they usually differ per environment
and headers often carry secrets such as API keys.

### Events

`UmbracoWebhookEvents` mirrors Umbraco's own event aliases. Keep in mind:

- **One event type per webhook.** Every event has a type: content, element, media or other. The
  backoffice can only show a webhook whose events share one type, so declare one webhook per type.
- **Content type filters.** Only some content, element and media events can be limited to content
  types; the XML documentation of each constant says so. Content and element events take Document or
  Element Types, media events take Media Types.
- **Registered events.** Umbraco only registers content publish, unpublish and delete, media save and
  delete, and element publish, unpublish and delete by default. Any other event, including the ones
  in `UmbracoWebhookEvents`, only fires once the site registers it in a composer with
  `builder.WebhookEvents()`.

The generator reports [UCF133](https://karl-sjogren.github.io/Shorthand.UmbracoCodeFirst/docs/analyzers/ucf133) for these and other
mistakes.

## Configuring the URL and headers

Each environment provides the URL and headers under `Shorthand:UmbracoCodeFirst:Webhooks:<alias>`,
for example in `appsettings.json`:

```json
{
  "Shorthand": {
    "UmbracoCodeFirst": {
      "Webhooks": {
        "searchIndex": {
          "Url": "https://search.example.com/hooks/umbraco",
          "Headers": {
            "X-Api-Key": "..."
          }
        }
      }
    }
  }
}
```

| Key | Description |
| --- | ----------- |
| `Url` | The URL the webhook posts to. |
| `Headers` | The HTTP headers sent with each request. |
| `Enabled` | Optional. Overrides the declared `Enabled` in this environment, for example to switch a webhook off in staging. |

Any configuration source works, so secrets can come from environment variables, user secrets or a
key vault. As environment variables the keys use `__`:

```text
Shorthand__UmbracoCodeFirst__Webhooks__searchIndex__Url=https://search.example.com/hooks/umbraco
Shorthand__UmbracoCodeFirst__Webhooks__searchIndex__Headers__X-Api-Key=...
```

The values are read every time synchronization runs, normally at startup.

### Without a URL

When an environment has no URL configured, the webhook is still created so it exists everywhere,
but it is **disabled** and its URL is the placeholder `https://webhook-url-not-configured.invalid/`
(the `.invalid` domain never resolves). The synchronization result and the Code First page say that
the URL is missing. Once a URL is configured, the next synchronization sets it and applies the
declared or configured `Enabled` value.

## How webhooks are synchronized

- Webhooks are applied last, after the Document and Media Types they filter on. A webhook whose
  content type failed or was skipped fails too.
- Umbraco webhooks have no alias, so ownership is recorded in Umbraco's key/value store. A webhook
  created in the backoffice is never adopted or changed.
- An owned webhook is kept in step with code and configuration: name, description, events, content
  types, URL, enabled state and headers. **Configuration owns the headers**: headers added or changed
  in the backoffice are replaced on the next synchronization.
- An owned webhook that was deleted in the backoffice is created again.
- Webhooks are never deleted by synchronization. The [explicit cleanup](cleanup.md) lists owned
  webhooks that are no longer declared and deletes them when you proceed.

Header values end up in Umbraco's database, exactly like headers entered in the backoffice. The Code
First page and its API never show the URL or header values.
