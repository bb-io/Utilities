using Apps.Utilities.Models.Arrays.Request;
using Apps.Utilities.Models.Arrays.Response;
using Apps.Utilities.Models.Texts;
using Apps.Utilities.Utils;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using System.Text.RegularExpressions;

namespace Apps.Utilities.Actions;

[ActionList("Arrays")]
public class Arrays(InvocationContext invocationContext) : BaseInvocable(invocationContext)
{
    [Action("Array contains", Description = "Check if array contains a certain entry")]
    public ArrayContainsResponse ArrayContains(
    [ActionParameter] ArrayContainsRequest input,
    [ActionParameter] [Display("Case sensitive", Description = "By default, this action is case sensitive.")] bool? CaseSensitive
)
    {
        if (input is null)
            throw new PluginMisconfigurationException("Input is required.");

        if (input.Array is null)
            throw new PluginMisconfigurationException("Array is required and cannot be null.");

        if (input.Entry is null)
            throw new PluginMisconfigurationException("Entry is required and cannot be null.");

        bool caseSensitive = CaseSensitive ?? true; 

        bool contains = caseSensitive
            ? input.Array.Contains(input.Entry)
            : input.Array.Any(x => string.Equals(x, input.Entry, StringComparison.OrdinalIgnoreCase));

        return new()
        {
            Contains = contains
        };
    }

    [Action("Array count", Description = "Counts the number of elements in an array")]
    public double ArrayCount([ActionParameter] ArrayCountRequest input)
    {
        return input.Array.Count();
    }

    [Action("Extract matches from array using Regex", Description = "From an array of strings, return extracted matches for elements that satisfy the regex. If 'Group' is set, returns that group's value; otherwise full match.")]
    public ExtractArrayResponse ExtractArrayUsingRegex([ActionParameter] TextsDto input, [ActionParameter] RegexInput regex)
    {
        regex.Validate();

        if (input == null || input.Texts == null)
            throw new PluginMisconfigurationException("Input array cannot be null.");        

        var options = RegexOptionsUtillity.GetRegexOptions(regex.Flags);
        var r = new Regex(regex.Regex, options);

        var results = new List<string>();

        foreach (var s in input.Texts)
        {
            if (string.IsNullOrWhiteSpace(s))
                continue;

            var m = r.Match(s);
            if (!m.Success)
                continue;

            if (string.IsNullOrWhiteSpace(regex.Group))
            {
                results.Add(m.Value);
            }
            else
            {
                if (!m.Groups.ContainsKey(regex.Group))
                    throw new PluginMisconfigurationException($"Group '{regex.Group}' not found in the regex pattern");

                results.Add(m.Groups[regex.Group].Value);
            }
        }

        return new(results);
    }

    [Action("Find matching text value in array", Description = "Returns the entire first array element containing a regex match. Partial matches are accepted. Returns empty text if no element matches.")]
    public ArrayFindMatchingTextValueResponse FindMatchingTextValueInArray(
        [ActionParameter] ArrayFindMatchingTextValueRequest input)
    {
        if (input?.Array == null)
            throw new PluginMisconfigurationException("Input array cannot be null.");

        if (string.IsNullOrWhiteSpace(input.Regex))
            throw new PluginMisconfigurationException("Regular expression cannot be null or empty.");

        Regex regex;
        try
        {
            var options = RegexOptionsUtillity.GetRegexOptions(input.Flags);
            regex = new Regex(input.Regex, options);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException)
        {
            throw new PluginMisconfigurationException("The provided regular expression or regex flags are invalid.");
        }

        return new ArrayFindMatchingTextValueResponse
        {
            MatchingText = input.Array.FirstOrDefault(value => value != null && regex.IsMatch(value)) ?? string.Empty
        };
    }

    [Action("Deduplicate array", Description = "Returns only unique elements")]
    public ArrayResponse DeduplicateArray([ActionParameter] ArrayCountRequest input,
    [ActionParameter][Display("Remove empty/null values")] bool? removeEmpty = false)
    {
        var result = input.Array
            .Where(x => !removeEmpty.GetValueOrDefault() || !string.IsNullOrWhiteSpace(x))
            .Distinct();

        return new ArrayResponse
        {
            Array = result
        };
    }

    [Action("Remove entries from array", Description = "Returns the array without the specified entries")]
    public ArrayResponse ArrayRemove([ActionParameter] ArrayRemoveRequest input)
    {
        return new()
        {
            Array = input.Array.Except(input.removeEntries).ToArray()
        };
    }

    [Action("Get first entry from array", Description = "Returns the first element in the array")]
    public string FirstArray([ActionParameter] ArrayCountRequest input)
    {
        return input.Array.FirstOrDefault();
    }

    [Action("Get last entry from array", Description = "Returns the last element in the array")]
    public string LastArray([ActionParameter] ArrayCountRequest input)
    {
        return input.Array.LastOrDefault();
    }

    [Action("Get entry by position", Description = "Returns the element in the specified position within the array")]
    public string GetEntryInPosition([ActionParameter] ArrayCountRequest input,
        [ActionParameter] int Position)
    {
        if (input.Array == null || !input.Array.Any() || Position <= 0)
        {
            throw new PluginMisconfigurationException("Position is out of bounds or invalid");
        }
		
        if (input.Array.Count() < Position)
        {
            return string.Empty;
        }

        return input.Array.ToList()[Position - 1];
    }

    [Action("Get entry by position (non composable)", Description = "Returns the element in the specified position within a non-composable array")]
    public string GetEntryInPositionNonComposable([ActionParameter] GetEntryByPositionNonComposableRequest input,
        [ActionParameter] int Position)
    {
        if (input.Array == null || !input.Array.Any() || Position <= 0 || input.Array.Count() < Position)
        {
            throw new PluginMisconfigurationException("Position is out of bounds or invalid");
        }

        return input.Array.ToList()[Position - 1];
    }

    [Action("Find element position in array", Description = "Returns the 1-based position of the first matching element in the array, or empty if not found.")]
    public FindElementPositionInArrayResponse FindElementPositionInArray([ActionParameter] FindElementPositionInArrayRequest input)
    {
        if (input is null)
            throw new PluginMisconfigurationException("Input is required.");

        if (input.Array is null)
            throw new PluginMisconfigurationException("Array is required and cannot be null.");

        if (input.Element is null)
            throw new PluginMisconfigurationException("Element is required and cannot be null.");

        var comparison = (input.CaseSensitive ?? true) ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        var position = 1;

        foreach (var item in input.Array)
        {
            if (string.Equals(item, input.Element, comparison))
                return new FindElementPositionInArrayResponse { FirstPosition = position };

            position++;
        }

        return new FindElementPositionInArrayResponse { FirstPosition = null };
    }

    [Action("Retain specified entries in array", Description = "Returns the array without the entries that were not present in the provided control array")]
    public ArrayResponse ArrayFilter([ActionParameter] ArrayFilterRequest input)
    {
        return new()
        {
            Array = input.Array.Where(x => input.Control.Contains(x))
        };
    }

    [Action("Array intersection", Description = "Returns the intersection of two input arrays (returns the elements contained in both arrays)")]
    public ArrayResponse ArrayIntersect([ActionParameter] ArrayIntersectionRequest input)
    {
        return new()
        {
            Array = input.FirstArray.Intersect(input.SecondArray)
        };
    }

    [Action("Combine two arrays", Description = "Combines two arrays of the same length into an array of paired values by position.")]
    public CombineTwoArraysResponse CombineTwoArrays([ActionParameter] CombineTwoArraysRequest input)
    {
        if (input is null)
            throw new PluginMisconfigurationException("Input is required.");

        if (input.FirstArray is null)
            throw new PluginMisconfigurationException("First array is required and cannot be null.");

        if (input.SecondArray is null)
            throw new PluginMisconfigurationException("Second array is required and cannot be null.");

        var firstArray = input.FirstArray.ToList();
        var secondArray = input.SecondArray.ToList();

        if (firstArray.Count != secondArray.Count)
            throw new PluginMisconfigurationException($"First array ({firstArray.Count} items) and second array ({secondArray.Count} items) must have the same length.");

        var combined = new List<CombinedArrayItem>(firstArray.Count);
        for (var i = 0; i < firstArray.Count; i++)
        {
            combined.Add(new CombinedArrayItem
            {
                FirstValue = firstArray[i],
                SecondValue = secondArray[i]
            });
        }

        return new CombineTwoArraysResponse
        {
            CombinedArray = combined
        };
    }

    [Action("Remove empty entries", Description = "Returns the array without empty entries (removes null, empty, or whitespace only string entries)")]
    public ArrayResponse ArrayRemoveEmpty([ActionParameter] ArrayRemoveEmptyRequest input)
    {
        return new()
        {
            Array = input.Array.Where(x => !string.IsNullOrWhiteSpace(x))
        };
    }

    [Action("Find maximum value", Description = "Returns the maximum value in the array")]
    public double ArrayFindMaximumValue([ActionParameter] ArrayFindMaximumValueRequest input)
    {
        if (input.Array?.Any() != true)
            throw new PluginMisconfigurationException("Array cannot be empty");

        return input.Array.Max();
    }
}
