
namespace GestorAdquisiciones.Domain.Extensions;

public static class StringExtension
{
    public static string RemoveDuplicateElements(this string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var elements = input.Split(',')
                            .Select(e => e.Trim())
                            .Where(e => !string.IsNullOrEmpty(e));

        var seen = new HashSet<string>();
        var distinctElements = elements.Where(e => seen.Add(e));
        return string.Join(",", distinctElements);
    }
}