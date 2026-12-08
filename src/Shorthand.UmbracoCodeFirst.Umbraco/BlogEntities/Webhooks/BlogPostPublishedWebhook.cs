using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;
using Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.Documents;

namespace Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.Webhooks;

// The URL and headers differ per environment, so they come from configuration:
// Shorthand:UmbracoCodeFirst:Webhooks:blogPostPublished:Url (and :Headers, :Enabled).
// The sample site configures no URL, so the webhook is created disabled.
[UCFWebhook(
    "Blog post published",
    Description = "Notifies an external service when a blog post is published or unpublished.",
    Events = [UmbracoWebhookEvents.ContentPublish, UmbracoWebhookEvents.ContentUnpublish],
    ContentTypes = [typeof(BlogPost)])]
public partial class BlogPostPublishedWebhook;
