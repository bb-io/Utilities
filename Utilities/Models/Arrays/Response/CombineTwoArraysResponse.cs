using Blackbird.Applications.Sdk.Common;

namespace Apps.Utilities.Models.Arrays.Response;

public class CombineTwoArraysResponse
{
    [Display("Combined array")]
    public IEnumerable<CombinedArrayItem> CombinedArray { get; set; } = [];
}
