using Shorthand.UmbracoCodeFirst.Attributes;

namespace Shorthand.UmbracoCodeFirst.Umbraco.BlogEntities.DataTypes;

[UCFDataType(
    "Blog topics",
    typeof(UmbracoEditors.CheckBoxList),
    typeof(UmbracoBlogTopicsDataType))]
[UCFFolderPath("CodeFirst")]
public partial class UmbracoBlogTopicsDataType;

public sealed partial class UmbracoBlogTopicsDataType : UmbracoEditors.CheckBoxList.Configuration {
    public UmbracoBlogTopicsDataType() {
        Items = ["Umbraco", ".NET", "Frontend", "DevOps"];
    }
}
