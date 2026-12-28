using System.Collections.Generic;
using System.Text.Json;

namespace RimeLib.Serialization.Generation;

public class FieldType
{
    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;
    
    public bool Array { get; set; } = false;

    public int Offset { get; set; }
    
    public List<string>? Flags { get; set; }

    /// <summary>
    /// Value of this field in a new instance: a number, boolean, string, or an object of member values for value types.
    /// Enums are their number. Null when unknown, as ebx does not store defaults.
    /// </summary>
    public JsonElement? DefaultValue { get; set; }
    
    public override string ToString() => $"Field {Type} {Name} Offset {Offset} Array {Array}";
}