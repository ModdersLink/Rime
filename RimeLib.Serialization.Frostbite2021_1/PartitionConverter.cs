using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite2021_1.Ebx;

namespace RimeLib.Serialization.Frostbite2021_1;

/// <summary>
/// Reads the engine's partitions. Its files name types by guid only, so a game's types are always needed.
/// </summary>
public class PartitionConverter : IPartitionConverter
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2021_1];

    public DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object, IContainerTypeResolver p_Types)
    {
        using var s_Reader = p_Object.GetReader();
        var s_Partition = new EbxReader(s_Reader.ReadBytes((int)s_Reader.Length), p_Types).Read(p_Name);
        s_Partition.AssociatedVariant = p_Object;
        return s_Partition;
    }

    public DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object) =>
        throw new NotSupportedException("This engine's partitions can only be read with a game's types.");

    public DatabasePartitionBase FromJsonString(string p_JsonString) => throw new NotSupportedException();

    public DatabasePartitionBase FromJsonStream(TextReader p_JsonReader) => throw new NotSupportedException();
}
