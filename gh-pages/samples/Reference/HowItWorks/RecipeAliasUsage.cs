using Shorthand.UmbracoCodeFirst.Metadata;

namespace MyProject.HowItWorks;

public static class RecipeAliasUsage {
    // <snippet:generated-aliases>
    public static IReadOnlyList<string> Aliases() => [
        Recipe.ModelTypeAlias,                                     // "recipe"
        Recipe.PropertyAliases.RecipeTitle,                        // "recipeTitle"
        Recipe.PropertyAliases.CookingTimeMinutes,                 // "cookingTimeMinutes"
        Recipe.PropertyAliases.Serves,                             // "servings", from the composition
        CodeFirstHelper<Recipe>.Alias(recipe => recipe.RecipeTitle), // "recipeTitle"
        CookingTimeDataType.Alias,                                 // "cookingTime"
        RecipeTextDataType.Alias,                                  // "recipeShortText"
    ];
    // </snippet:generated-aliases>

    // <snippet:culture-accessor>
    public static string? SwedishTitle(Recipe recipe) =>
        recipe.GetRecipeTitle(culture: "sv-SE");
    // </snippet:culture-accessor>
}
