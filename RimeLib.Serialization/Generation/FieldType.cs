using System.Collections.Generic;
using System.Text.Json;

namespace RimeLib.Serialization.Generation;

public class FieldType
{
    public string Name { get; set; } = string.Empty;

    public uint NameHash { get; set; }

    public string Type { get; set; } = string.Empty;
    
    public bool Array { get; set; } = false;

    public int Offset { get; set; }
    
    public List<string>? Flags { get; set; }

    /// <summary>
    /// Default value as the game holds it: a number, bool or string, an object for a value type, or null
    /// </summary>
    public JsonElement? DefaultValue { get; set; }
    
    public override string ToString() => $"Field {Type} {Name} Offset {Offset} Array {Array}";
}