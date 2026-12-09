// <snippet:recipe-data-types>
using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.PropertyEditors;

namespace MyProject.HowItWorks;

[UCFDataType("Cooking Time", typeof(UmbracoEditors.Integer), typeof(CookingTimeConfiguration))]
public partial class CookingTimeDataType;

public sealed class CookingTimeConfiguration : UmbracoEditors.Integer.Configuration {
    public CookingTimeConfiguration() {
        Min = 0;
        Max = 600;
    }
}

[UCFDataType("Recipe Text", typeof(UmbracoEditors.TextBox), Alias = "recipeShortText")]
public partial class RecipeTextDataType;
// </snippet:recipe-data-types>
