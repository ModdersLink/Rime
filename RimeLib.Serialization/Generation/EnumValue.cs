namespace RimeLib.Serialization.Generation;

public class EnumValue
{
    public string Name { get; set; } = string.Empty;

    public uint NameHash { get; set; }

    public long Value { get; set; }

    public override string ToString() => $"{Name} = {Value}";
}
