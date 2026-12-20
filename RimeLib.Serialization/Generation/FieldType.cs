using System.Collections.Generic;

namespace RimeLib.Serialization.Generation;

public class FieldType
{
    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;
    
    public bool Array { get; set; } = false;

    public int Offset { get; set; }
    
    public List<string>? Flags { get; set; }

    public string DefaultValue { get; set; } = string.Empty;
    
    public override string ToString() => $"Field {Type} {Name} Offset {Offset} Array {Array}";
}