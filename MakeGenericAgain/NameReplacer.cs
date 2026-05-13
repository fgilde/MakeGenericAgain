namespace MakeGenericAgain;

public static class NameReplacer
{
    public static string ReplaceToGeneric(string str, ICollection<string> typesToIgnore)
    {
        string toSplit = Regex.Replace(str, @"[^\w\.@-]", " ", RegexOptions.None, TimeSpan.FromSeconds(1.5)).Replace(".", " ");

        foreach (string word in toSplit.Split(" "))
        {
            // ignore any types provided in options
            if (typesToIgnore.Contains(word))
                continue;

            if (!word.Contains("Of") || word.StartsWith("Of") || word.EndsWith("Of") || word.StartsWith("DateTime"))
                continue;

            string genericWordFor = GetGenericWordFor(word);
            if (word != genericWordFor)
                str = str.Replace(word, genericWordFor);
        }

        return str;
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