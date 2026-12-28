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

    public int Alignment { get; set; }

    public int Size { get; set; }

    public List<string>? Flags { get; set; }

    /// <summary>
    /// Fields declared by this class, in layout order (inherited fields excluded)
    /// </summary>
    public List<FieldType> Fields { get; set; } = [];

    /// <summary>
    /// Inherited fields that this class gives another default value than its base does
    /// </summary>
    public List<DefaultOverride> DefaultOverrides { get; set; } = [];

    public override string ToString() => $"Class {Name}";
}