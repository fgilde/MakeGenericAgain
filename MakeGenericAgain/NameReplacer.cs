namespace MakeGenericAgain;

public static class NameReplacer
{
    public static string ReplaceToGeneric(string str, ICollection<string> typesToIgnore)
    {
        return Regex.Replace(str, @"[\w@-]+", match =>
        {
            string word = match.Value;
            if (!word.Contains("Of") || word.StartsWith("Of") || word.EndsWith("Of") ||
                word.StartsWith("DateTime") || typesToIgnore.Contains(word))
                return word;

            return GetGenericWordFor(word);
        }, RegexOptions.None, TimeSpan.FromSeconds(1.5));
    }

    internal static string GetGenericWordFor(string word)
    {
        string[] parts = word.Split("Of");

        string closing = string.Join("", Enumerable.Repeat(">", parts.Length - 1));

        string opening = string.Join("", parts.Select((p, i) => i < parts.Length - 1
            ? $"{TypeNameFor(p)}<"
            : TypeNameFor(p)));

        string result = opening + closing;

        return result;
    }

    private static string TypeNameFor(string type)
    {
        if (type.Contains("And"))
            return string.Join(",", type.Split("And").Select(TypeNameFor));

        return type switch
        {
            "Integer" => "int",
            "String" => "string",
            "Boolean" or "Bool" => "bool",
            "Double" => "double",
            "Float" => "float",
            "Decimal" => "decimal",
            _ => type
        };
    }
}