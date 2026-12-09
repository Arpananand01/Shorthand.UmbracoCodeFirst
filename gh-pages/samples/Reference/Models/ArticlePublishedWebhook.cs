using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;

namespace MyProject.Models;

// <snippet:webhook>
// URL and headers come from Shorthand:UmbracoCodeFirst:Webhooks:articlePublished in configuration.
[UCFWebhook(
    "Article Published",
    Description = "Tells the search indexer that an article changed.",
    Events = [UmbracoWebhookEvents.ContentPublish, UmbracoWebhookEvents.ContentUnpublish],
    ContentTypes = [typeof(ArticlePage)])]
public partial class ArticlePublishedWebhook;

// Declared disabled; an environment enables it with ...:Webhooks:mediaAudit:Enabled = true.
[UCFWebhook("Media Audit", Alias = "mediaAudit", Events = [UmbracoWebhookEvents.MediaSave], Enabled = false)]
public partial class MediaAuditWebhook;
// </snippet:webhook>
