// <snippet:recipe>
using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.HowItWorks;

[UCFDocument("Recipe", Icon = UmbracoIcons.Coffee, Variations = "Culture")]
[UCFComposite(typeof(RecipeMetadata))]
[UCFDescription("A recipe with a title and a cooking time.")]
public partial class Recipe {
    [UCFProperty("Recipe title", RecipeTextDataType.Alias, Mandatory = true, Variations = "Culture")]
    [UCFTab("Content")]
    public partial string RecipeTitle { get; }

    [UCFProperty("Cooking time (minutes)", CookingTimeDataType.Alias)]
    [UCFTab("Content")]
    public partial int CookingTimeMinutes { get; }
}
// </snippet:recipe>

// <snippet:recipe-metadata>
[UCFDocument("Recipe Metadata", Icon = UmbracoIcons.Tag)]
public partial class RecipeMetadata {
    [UCFProperty("Serves", CookingTimeDataType.Alias, Alias = "servings")]
    [UCFGroup("Metadata")]
    public partial int Serves { get; }
}
// </snippet:recipe-metadata>

// <snippet:recipe-category>
[UCFDocument("Recipe Category", Icon = UmbracoIcons.Folder, AllowAsRoot = true, AllowedChildAliases = ["recipe"])]
public partial class RecipeCategory;
// </snippet:recipe-category>

// <snippet:ingredient>
[UCFElementType("Ingredient", Icon = UmbracoIcons.Book)]
public partial class Ingredient {
    [UCFProperty("Ingredient name", RecipeTextDataType.Alias)]
    public partial string IngredientName { get; }
}
// </snippet:ingredient>
