namespace TypeGenerator;

/// <summary>
/// Ebx primitive type names and the C# type a property uses for them.
/// </summary>
internal static class Primitives
{
    public static readonly Dictionary<string, string> Types = new(StringComparer.Ordinal)
    {
        ["Boolean"] = "bool",
        ["Int8"] = "sbyte",
        ["UInt8"] = "byte",
        ["Int16"] = "short",
        ["UInt16"] = "ushort",
        ["Int32"] = "int",
        ["UInt32"] = "uint",
        ["Int64"] = "long",
        ["UInt64"] = "ulong",
        ["Float32"] = "float",
        ["Float64"] = "double",
        ["String"] = "string",
        ["CString"] = "string",
        ["Guid"] = "Core::GUID",
        ["Sha1"] = "Core::Sha1",
        ["SHA1"] = "Core::Sha1",
        ["ResourceRef"] = "Core::ResourceRef",
        ["FileRef"] = "string",
        ["TypeRef"] = "Rime::TypeRef",
        ["BoxedValueRef"] = "Rime::BoxedValueRef",
    };

    /// <summary>The integer types, smallest first, with the bits they have for the sign and the value.</summary>
    private static readonly (string Name, bool Signed, int ValueBits)[] s_Integers =
    [
        ("sbyte", true, 7), ("byte", false, 8), ("short", true, 15), ("ushort", false, 16),
        ("int", true, 31), ("uint", false, 32), ("long", true, 63), ("ulong", false, 64),
    ];

    /// <summary>The smallest number type that holds every value of all these types; null when there is none.</summary>
    public static string? Widest(IReadOnlyCollection<string> p_Types)
    {
        if (p_Types.All(p_Type => p_Type is "float" or "double"))
            return p_Types.Contains("double") ? "double" : "float";

        var s_Integer = s_Integers.Where(p_Integer => p_Types.Contains(p_Integer.Name)).ToList();

        if (s_Integer.Count != p_Types.Count)
            return null;

        var s_Signed = s_Integer.Any(p_Integer => p_Integer.Signed);
        var s_Bits = s_Integer.Max(p_Integer => p_Integer.ValueBits);
        return s_Integers.FirstOrDefault(p_Integer => (p_Integer.Signed || !s_Signed) && p_Integer.ValueBits >= s_Bits).Name;
    }
}
