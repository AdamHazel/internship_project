using System.Text.RegularExpressions;

namespace cy_api.Domain.Services.Helpers;

public static class StringExtensions
{
    /// <summary>
    /// Uses REGEX to remove multiple, consecutive whitespaces, and removes leading and trailing whitespaces
    /// </summary>
    /// <param name="str">Current string</param>
    /// <returns>String without multiple whitespaces and without trailing and leading whitespaces</returns>
    public static string RemoveMultipleSpacesRegex(this string str)
    {
        string result = Regex.Replace(str, @"\s+", " ");
        return result.Trim();
    }
    
    public static string NormalizeString(this string str)
    {
       return str.Replace(" ", "_").ToLower().Trim();
    }
}