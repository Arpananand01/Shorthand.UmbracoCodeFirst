using Shorthand.UmbracoCodeFirst.Attributes;

namespace MyProject.Models;

// <snippet:tab>
[UCFDocument("Event Page")]
public partial class EventPage {
    [UCFProperty("Event Name", TextDataType.Alias)]
    [UCFTab("Details", 1)]
    [UCFGroup("Basics")]
    public partial string? EventName { get; }

    [UCFProperty("Starts On", DateDataType.Alias)]
    [ScheduleTab]
    public partial DateTime? StartsOn { get; }

    [UCFProperty("Ends On", DateDataType.Alias)]
    [ScheduleTab]
    public partial DateTime? EndsOn { get; }
}

// One shared definition instead of repeating [UCFTab("Schedule", 2, Alias = "when")] on every property.
public sealed class ScheduleTabAttribute : UCFTabAttribute {
    public ScheduleTabAttribute()
        : base("Schedule", 2) {
        Alias = "when";
    }
}
// </snippet:tab>
