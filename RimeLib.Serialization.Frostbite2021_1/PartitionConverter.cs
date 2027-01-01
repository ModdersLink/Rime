using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite2021_1.Ebx;

namespace RimeLib.Serialization.Frostbite2021_1;

/// <summary>Reads partitions that name types only by their guid and don't describe them.</summary>
public class PartitionConverter : Frostbite2_0.PartitionConverter
{
    public PartitionConverter() : this(null)
    {
    }

    private PartitionConverter(IContainerTypeResolver? p_Types) : base(p_Types)
    {
    }

    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2021_1, EngineType.Frostbite2024_1, EngineType.Frostbite2025_1];

    public override IPartitionConverter ForGame(IContainerTypeResolver p_Types) => new PartitionConverter(p_Types);

    public override DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object, IContainerTypeResolver p_Types)
    {
        using var s_Reader = p_Object.GetReader();
        var s_Partition = new RiffPartitionReader(s_Reader.ReadBytes((int)s_Reader.Length), p_Types).Read(p_Name);
        s_Partition.AssociatedVariant = p_Object;
        return s_Partition;
    }

    public override DatabasePartitionBase FromJsonStream(TextReader p_JsonReader, IContainerTypeResolver p_Types) =>
        Frostbite2_0.Ebx.DatabasePartition.FromJsonStream<RiffPartition>(p_JsonReader, p_Types);
}
