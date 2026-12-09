// <snippet:layout-attributes>
using Shorthand.UmbracoCodeFirst.Attributes;

namespace MySite.Models.Documents;

// <snippet:content-tab>
[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class ContentTabAttribute() : UCFTabAttribute("Content", 0);
// </snippet:content-tab>

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class SettingsTabAttribute() : UCFTabAttribute("Settings", 50);

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class SeoTabAttribute() : UCFTabAttribute("SEO", 100);

// <snippet:publishing-group>
// An explicit alias is set in the constructor body, never as a constructor argument.
[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class PublishingGroupAttribute : UCFGroupAttribute {
    public PublishingGroupAttribute()
        : base("Publishing", 10) => Alias = "publishing";
}
// </snippet:publishing-group>

// <snippet:absolute-url-validation>
[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class AbsoluteUrlValidationAttribute()
    : UCFValidationAttribute(@"^https?://\S+$", "Enter an absolute URL that starts with http:// or https://.");
// </snippet:absolute-url-validation>
// </snippet:layout-attributes>
