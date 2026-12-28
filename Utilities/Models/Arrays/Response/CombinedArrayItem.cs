using Blackbird.Applications.Sdk.Common;

namespace Apps.Utilities.Models.Arrays.Response;

public class CombinedArrayItem
{
    [Display("First value")]
    public string FirstValue { get; set; } = string.Empty;

    [Display("Second value")]
    public string SecondValue { get; set; } = string.Empty;
}
