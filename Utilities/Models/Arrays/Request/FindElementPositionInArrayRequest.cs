using Blackbird.Applications.Sdk.Common;

namespace Apps.Utilities.Models.Arrays.Request;

public class FindElementPositionInArrayRequest
{
    [Display("Array")]
    public IEnumerable<string> Array { get; set; } = [];

    [Display("Element")]
    public string Element { get; set; } = string.Empty;

    [Display("Case sensitive", Description = "By default, this action is case sensitive.")]
    public bool? CaseSensitive { get; set; }
}
