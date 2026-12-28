namespace RimeLib.Serialization.Generation;

public class EnumValue
{
    /// <summary>
    /// Name of this enum member
    /// </summary>
    public string Name { get; set; } = string.Empty;

    public long Value { get; set; }

    public override string ToString() => $"{Name} = {Value}";
}
