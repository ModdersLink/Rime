using System.IO;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2_0;

public class PartitionConverter : IPartitionConverter
{
    /// <summary>The types used when the caller names none.</summary>
    protected virtual IContainerTypeResolver DefaultTypes => GameTypes.Default(EngineType.Frostbite2_0);

    public virtual EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object) => FromPartitionObject(p_Name, p_Object, DefaultTypes);

    public DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object, IContainerTypeResolver p_Types)
    {
        using var s_Reader = new EbxReader(p_Types);
        return s_Reader.ParsePartition(p_Name, p_Object);
    }

    public DatabasePartitionBase FromJsonString(string p_JsonString) => FromJsonStream(new StringReader(p_JsonString));

    public DatabasePartitionBase FromJsonStream(TextReader p_JsonReader) => FromJsonStream(p_JsonReader, DefaultTypes);

    public DatabasePartitionBase FromJsonStream(TextReader p_JsonReader, IContainerTypeResolver p_Types) => DatabasePartition.FromJsonStream(p_JsonReader, p_Types);
}
