using Blackbird.Applications.Sdk.Common;

namespace Apps.Utilities.Models.Arrays.Request;

public class CombineTwoArraysRequest
{
    [Display("First array")]
    public IEnumerable<string> FirstArray { get; set; } = [];

    [Display("Second array")]
    public IEnumerable<string> SecondArray { get; set; } = [];
}
