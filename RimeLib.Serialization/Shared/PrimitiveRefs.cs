using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Shared;

/// <summary>A type: files with their own type descriptors have its name, later ones its guid.</summary>
public class TypeRef
{
    public GUID TypeGuid { get; set; } = GUID.Empty;

    public string? TypeName { get; set; }

    /// <summary>What kind of type it is, for a boxed value and for a basic type without a guid.</summary>
    public FieldType? BasicType { get; set; }

    /// <summary>Whether it is an array of <see cref="BasicType"/>. The guid, if there is one, then is the array's.</summary>
    public bool IsArray { get; set; }

    /// <summary>Only written where it is, as files of most games can't have it.</summary>
    public bool ShouldSerializeIsArray() => IsArray;
}

/// <summary>A value stored together with its type.</summary>
public class BoxedValueRef
{
    public TypeRef Type { get; set; } = new();

    public object? Value { get; set; }
}
