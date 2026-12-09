// <snippet:blog-index-controller>
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using MySite.Models.Documents;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;

namespace MySite.Controllers;

// Umbraco routes requests for "blogIndex" pages here because the controller is named after the
// Document Type alias. BlogIndex.ModelTypeAlias holds that alias.
public sealed class BlogIndexController(
    ILogger<BlogIndexController> logger,
    ICompositeViewEngine compositeViewEngine,
    IUmbracoContextAccessor umbracoContextAccessor,
    INavigationQueryService navigationQueryService,
    IPublishedStatusFilteringService publishedStatusFilteringService)
    : RenderController(logger, compositeViewEngine, umbracoContextAccessor) {
    public override IActionResult Index() {
        // CurrentPage is an instance of the generated model for the requested page.
        if(CurrentPage is not BlogIndex blogIndex) {
            return NotFound();
        }

        var posts = blogIndex
            .Children<BlogPost>(navigationQueryService, publishedStatusFilteringService)
            .Where(post => !post.HideFromListing)
            .OrderByDescending(post => post.PublishDate)
            .ToList();

        return CurrentTemplate(new BlogIndexViewModel(blogIndex, posts));
    }
}

public sealed class BlogIndexViewModel(BlogIndex page, IReadOnlyList<BlogPost> posts) : ContentModel((Umbraco.Cms.Core.Models.PublishedContent.IPublishedContent?)page) {
    public BlogIndex Page { get; } = page;

    public IReadOnlyList<BlogPost> Posts { get; } = posts;
}
// </snippet:blog-index-controller>
