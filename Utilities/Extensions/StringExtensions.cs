namespace Apps.Utilities.Extensions;

public static class StringExtensions
{
    public static string RemoveFromBeginning(this string value, int chars)
    {
        if (chars > value.Length)
            chars = value.Length;
        
        return value.Remove(0, chars);
    }
    
    public static string RemoveFromEnd(this string value, int chars)
    {
        if (chars > value.Length)
            chars = value.Length;

        return value.Remove(value.Length - chars);
    }
}