namespace sports_mcp.Models;

internal static class StrictEnumParsing
{
    /// <summary>
    /// Parses an enum by exact member name only (case-insensitive). Unlike
    /// Enum.TryParse this rejects numeric strings and comma-separated lists.
    /// </summary>
    public static bool TryParse<TEnum>(string? value, out TEnum result)
        where TEnum : struct, Enum
    {
        result = default;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var trimmed = value.Trim();
        foreach (var name in Enum.GetNames<TEnum>())
        {
            if (string.Equals(name, trimmed, StringComparison.OrdinalIgnoreCase))
            {
                result = Enum.Parse<TEnum>(name);
                return true;
            }
        }

        return false;
    }
}
