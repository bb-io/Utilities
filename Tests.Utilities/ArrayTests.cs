using Apps.Utilities.Actions;
using Apps.Utilities.Models.Arrays;
using Apps.Utilities.Models.Arrays.Request;
using Apps.Utilities.Models.Texts;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Tests.Utilities.Base;

namespace Tests.Utilities;

[TestClass]
public class ArrayTests : TestBase
{
    [TestMethod]
    public void Array_intersect_works()
    {
        var array1 = new List<string> { "one", "two", "three" };
        var array2 = new List<string> { "two", "three", "four" };

        var actions = new Arrays(InvocationContext);
        var result = actions.ArrayIntersect(new ArrayIntersectionRequest { FirstArray = array1, SecondArray = array2 });

        Assert.IsTrue(result.Array.Contains("two") && result.Array.Contains("three") && result.Array.Count() == 2);
    }

    [TestMethod]
    public void ArrayContains_ThrowsMisconfiguration_WhenArrayIsNull()
    {
        var actions = new Arrays(InvocationContext);
        var request = new ArrayContainsRequest
        {
            Array = null!,
            Entry = "value"
        };

        var exception = Assert.ThrowsException<Blackbird.Applications.Sdk.Common.Exceptions.PluginMisconfigurationException>(
            () => actions.ArrayContains(request, null));

        Assert.AreEqual("Array is required and cannot be null.", exception.Message);
    }

    [TestMethod]
    public void ExtractArrayUsingRegex_ReturnsCountWords()
    {
        var input = new TextsDto { Texts = ["en", "DE", "fr-CH", "ES_mx", "en-US", "EN_gb", "eng", "eng-US"] };

        var regex = new RegexInput
        {
            Regex = @"^(?:en|eng)(?:[-_][A-Za-z0-9]{2,8})*$",
            Flags = ["insensitive"]
        };
        var actions = new Arrays(InvocationContext);
        var result = actions.ExtractArrayUsingRegex(input, regex);

        var json = Newtonsoft.Json.JsonConvert.SerializeObject(result);
        Console.WriteLine(json);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void ArrayFilter_works()
    {
        var array1 = new List<string> { "one", "two", "three" };
        var array2 = new List<string> { "two", "three", "four" };

        var actions = new Arrays(InvocationContext);
        var result = actions.ArrayFilter(new ArrayFilterRequest { Control = ["Location"], Array = new[] { "test", "Location" } });
        Console.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(result));

        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void GetEntryInPositionNonComposable_ReturnsSecondEntryFromScreenshotExample()
    {
        var input = new GetEntryByPositionNonComposableRequest
        {
            Array = new List<string>
            {
                "60015",
                "737813191903",
                "Alix",
                "PEIGNE CHABOT",
                "421627061433"
            }
        };

        var actions = new Arrays(InvocationContext);
        var result = actions.GetEntryInPositionNonComposable(input, 2);

        Assert.AreEqual("737813191903", result);
    }

    [DataTestMethod]
    [DataRow("alpha", 1, DisplayName = "First element")]
    [DataRow("beta", 2, DisplayName = "First occurrence of duplicate element")]
    [DataRow("gamma", 3, DisplayName = "Last unique element")]
    public void FindElementPositionInArray_ReturnsFirstOneBasedPosition_WhenElementExists(string element, int expectedPosition)
    {
        var actions = new Arrays(InvocationContext);
        var result = actions.FindElementPositionInArray(new FindElementPositionInArrayRequest
        {
            Array = ["alpha", "beta", "gamma", "beta"],
            Element = element
        });

        Assert.AreEqual(expectedPosition, result.FirstPosition);
    }

    [DataTestMethod]
    [DataRow(new[] { "alpha", "beta", "gamma" }, "delta", DisplayName = "Element not found")]
    [DataRow(new string[0], "alpha", DisplayName = "Empty array")]
    public void FindElementPositionInArray_ReturnsNull_WhenElementNotFoundOrArrayEmpty(string[] array, string element)
    {
        var actions = new Arrays(InvocationContext);
        var result = actions.FindElementPositionInArray(new FindElementPositionInArrayRequest
        {
            Array = array,
            Element = element
        });

        Assert.IsNull(result.FirstPosition);
    }

    [DataTestMethod]
    [DataRow(null, "bEtA", null, DisplayName = "Default case sensitive returns null on mismatch")]
    [DataRow(true, "bEtA", null, DisplayName = "Explicit case sensitive returns null on mismatch")]
    [DataRow(null, "beta", 2, DisplayName = "Default case sensitive matches exact casing")]
    [DataRow(true, "beta", 2, DisplayName = "Explicit case sensitive matches exact casing")]
    [DataRow(false, "BETA", 1, DisplayName = "Case insensitive matches first occurrence")]
    public void FindElementPositionInArray_RespectsCaseSensitivity(bool? caseSensitive, string element, int? expectedPosition)
    {
        var actions = new Arrays(InvocationContext);
        var result = actions.FindElementPositionInArray(new FindElementPositionInArrayRequest
        {
            Array = ["Beta", "beta", "BETA"],
            Element = element,
            CaseSensitive = caseSensitive
        });

        Assert.AreEqual(expectedPosition, result.FirstPosition);
    }

    [DataTestMethod]
    [DataRow("", 3, DisplayName = "Matches empty string after null entry")]
    [DataRow("a", 2, DisplayName = "Skips null entry and matches later element")]
    public void FindElementPositionInArray_SkipsNullItemsAndMatchesEmptyString(string element, int expectedPosition)
    {
        var actions = new Arrays(InvocationContext);
        var result = actions.FindElementPositionInArray(new FindElementPositionInArrayRequest
        {
            Array = [null!, "a", "", "b"],
            Element = element
        });

        Assert.AreEqual(expectedPosition, result.FirstPosition);
    }

    [TestMethod]
    public void FindElementPositionInArray_ThrowsMisconfiguration_WhenInputIsNull()
    {
        var actions = new Arrays(InvocationContext);
        var exception = Assert.ThrowsException<PluginMisconfigurationException>(() => actions.FindElementPositionInArray(null!));

        Assert.AreEqual("Input is required.", exception.Message);
    }

    [TestMethod]
    public void FindElementPositionInArray_ThrowsMisconfiguration_WhenArrayIsNull()
    {
        var actions = new Arrays(InvocationContext);
        var exception = Assert.ThrowsException<PluginMisconfigurationException>(() => actions.FindElementPositionInArray(new FindElementPositionInArrayRequest
        {
            Array = null!,
            Element = "value"
        }));

        Assert.AreEqual("Array is required and cannot be null.", exception.Message);
    }

    [TestMethod]
    public void FindElementPositionInArray_ThrowsMisconfiguration_WhenElementIsNull()
    {
        var actions = new Arrays(InvocationContext);
        var exception = Assert.ThrowsException<PluginMisconfigurationException>(() => actions.FindElementPositionInArray(new FindElementPositionInArrayRequest
        {
            Array = ["a", "b"],
            Element = null!
        }));

        Assert.AreEqual("Element is required and cannot be null.", exception.Message);
    }
}
