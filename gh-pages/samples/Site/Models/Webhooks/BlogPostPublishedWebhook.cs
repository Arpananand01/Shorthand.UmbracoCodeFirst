// <snippet:blog-post-published-webhook>
using MySite.Models.Documents;
using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;

namespace MySite.Models.Webhooks;

// The URL and headers differ per environment and come from configuration:
// Shorthand:UmbracoCodeFirst:Webhooks:blogPostPublished
[UCFWebhook(
    "Blog post published",
    Description = "Tells the search service to reindex a blog post.",
    Events = [UmbracoWebhookEvents.ContentPublish, UmbracoWebhookEvents.ContentUnpublish],
    ContentTypes = [typeof(BlogPost)])]
public partial class BlogPostPublishedWebhook;
// </snippet:blog-post-published-webhook>
