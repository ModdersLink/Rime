using System.Collections.Generic;

namespace RimeLib.Serialization.Generation;

public class ClassType
{
    /// <summary>
    /// Name of this class
    /// </summary>
    public string Name { get; set; } =  string.Empty;

    /// <summary>
    /// Class base type
    /// </summary>
    public string? Base { get; set; } = string.Empty;

    /// <summary>
    /// Module that declares this class
    /// </summary>
    public string? Module { get; set; }

    public uint NameHash { get; set; }

    /// <summary>
    /// Guid newer engines name this class by, if known
    /// </summary>
    public string? TypeGuid { get; set; }

    /// <summary>
    /// What newer engines tell versions of this class apart by, or 0 if it isn't known
    /// </summary>
    public uint Signature { get; set; }

    public int Alignment { get; set; }

    public int Size { get; set; }

    /// <summary>
    /// How many interfaces this class has itself, without those of its base. Only some games' types tell; the others have 0 for all.
    /// </summary>
    public int Interfaces { get; set; }

    public List<string>? Flags { get; set; }

    /// <summary>
    /// Fields declared by this class, in layout order (inherited fields excluded)
    /// </summary>
    public List<FieldType> Fields { get; set; } = [];

    /// <summary>
    /// Inherited fields this class gives another default
    /// </summary>
    public List<DefaultOverride> DefaultOverrides { get; set; } = [];

    public override string ToString() => $"Class {Name}";
}