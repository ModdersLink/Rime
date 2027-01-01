using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace RimeLib.Serialization.Generation;

public class EnumType
{
    /// <summary>
    /// Name of this enum
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Module that declares this enum
    /// </summary>
    public string? Module { get; set; }

    public uint NameHash { get; set; }

    /// <summary>
    /// Guid newer engines name this enum by, if known
    /// </summary>
    public string? TypeGuid { get; set; }

    /// <summary>
    /// What newer engines tell versions of this enum apart by, or 0 if it isn't known
    /// </summary>
    public uint Signature { get; set; }

    /// <summary>
    /// Members in the game's order; several can share a value
    /// </summary>
    public List<EnumValue> Values { get; set; } = [];

    /// <summary>
    /// Reads game jsons that list the members as a value to name map
    /// </summary>
    [JsonPropertyName("ValueKeys")]
    public Dictionary<long, string> ValueKeys
    {
        set => Values = value.Select(p_Pair => new EnumValue { Name = p_Pair.Value, Value = p_Pair.Key }).ToList();
    }

    public override string ToString() => $"Enum {Name}";
}