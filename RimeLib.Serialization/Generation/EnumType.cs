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
    /// Sorted values from lowest to highest
    /// Value, Key
    /// </summary>
    public SortedDictionary<long, string> ValueKeys { get; set; } = [];

    /// <summary>
    /// Members in declaration order. Unlike <see cref="ValueKeys"/> this can hold several names for one value.
    /// Jsons have either this or <see cref="ValueKeys"/>; use <see cref="Members"/> to read both.
    /// </summary>
    public List<EnumValue> Values { get; set; } = [];

    /// <summary>
    /// The members, from whichever of <see cref="Values"/> and <see cref="ValueKeys"/> the json has
    /// </summary>
    [JsonIgnore]
    public IEnumerable<EnumValue> Members => Values.Count > 0
        ? Values
        : ValueKeys.Select(p_Entry => new EnumValue { Name = p_Entry.Value, Value = p_Entry.Key });

    public override string ToString() => $"Enum {Name}";
}
