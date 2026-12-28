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
        ["FileRef"] = "Rime::FileRef",
        ["TypeRef"] = "Rime::TypeRef",
        ["BoxedValueRef"] = "Rime::BoxedValueRef",
    };
}
