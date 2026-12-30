using System.Text;
using System.Text.RegularExpressions;

namespace TypeGenerator;

/// <summary>
/// C# names for the names in the game jsons.
/// </summary>
internal static partial class Naming
{
    private static readonly HashSet<string> s_ReportedIdentifiers = new(StringComparer.Ordinal);

    private static readonly HashSet<string> s_CSharpKeywords = new(StringComparer.Ordinal)
    {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class", "const",
        "continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event", "explicit", "extern",
        "false", "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit", "in", "int", "interface",
        "internal", "is", "lock", "long", "namespace", "new", "null", "object", "operator", "out", "override",
        "params", "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
        "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true", "try", "typeof",
        "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual", "void", "volatile", "while",
    };

    [GeneratedRegex("_0x[0-9a-fA-F]{8}")]
    private static partial Regex PlaceholderRegex();

    /// <summary>Whether a name is only a hash whose real name isn't known.</summary>
    public static bool IsPlaceholder(string p_Name) => PlaceholderRegex().IsMatch(p_Name);

    /// <summary>
    /// A C# identifier for an ebx name: invalid characters become '_', and a leading digit gets a '_' prefix.
    /// </summary>
    public static string Clean(string p_Name)
    {
        var s_Builder = new StringBuilder(p_Name.Length + 1);

        foreach (var s_Char in p_Name)
            s_Builder.Append(char.IsLetterOrDigit(s_Char) || s_Char == '_' ? s_Char : '_');

        if (s_Builder.Length == 0 || char.IsDigit(s_Builder[0]))
            s_Builder.Insert(0, '_');

        var s_Clean = s_Builder.ToString();

        if (s_Clean != p_Name && s_ReportedIdentifiers.Add(p_Name))
            Report.Add("Name", $"'{p_Name}' is not a valid C# identifier; using '{s_Clean}'.");

        return s_Clean;
    }

    /// <summary><see cref="Clean"/>, with C# keywords escaped by '@'.</summary>
    public static string Identifier(string p_Name)
    {
        var s_Clean = Clean(p_Name);
        return s_CSharpKeywords.Contains(s_Clean) ? "@" + s_Clean : s_Clean;
    }

    /// <summary>The name of a property; C# doesn't allow one to be named like its type.</summary>
    public static string Property(string p_Name, string p_TypeIdentifier)
    {
        var s_Identifier = Identifier(p_Name);
        return s_Identifier == p_TypeIdentifier ? s_Identifier + "_" : s_Identifier;
    }

    public static string Interface(string p_ClassName) => "I" + Clean(p_ClassName);

    /// <summary>Text escaped for an xml doc comment.</summary>
    public static string Xml(string p_Text) => p_Text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    public static string JoinGames(IEnumerable<string> p_Games) => string.Join(", ", p_Games);
}
