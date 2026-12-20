using System.Collections.Generic;

namespace RimeLib.Serialization.Generation;

public class EnumType
{
    /// <summary>
    /// Name of this enum
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Sorted values from lowest to highest
    /// Value, Key
    /// </summary>
    public SortedDictionary<long, string> ValueKeys { get; set; } = [];

    public override string ToString() => $"Enum {Name}";
}