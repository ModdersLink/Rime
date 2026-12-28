using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Shared;

/// <summary>A type, named by its guid.</summary>
public class TypeRef
{
    public GUID TypeGuid { get; set; } = GUID.Empty;

    /// <summary>The basic type, for one that has no guid.</summary>
    public FieldType? BasicType { get; set; }
}

/// <summary>A value stored together with its type.</summary>
public class BoxedValueRef
{
    public TypeRef Type { get; set; } = new();

    public object? Value { get; set; }
}
