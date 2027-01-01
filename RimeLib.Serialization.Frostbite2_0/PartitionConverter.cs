using System.IO;
using System.Reflection;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2_0;

public class PartitionConverter : IPartitionConverter, IGameInterface
{
    private IContainerTypeResolver? m_Types;

    public PartitionConverter()
    {
    }

    protected PartitionConverter(IContainerTypeResolver? p_Types)
    {
        m_Types = p_Types;
    }

    /// <summary>The types used when the caller names none.</summary>
    private IContainerTypeResolver DefaultTypes => m_Types ?? GameTypes.Default(GetSupportedEngines()[0]);

    public virtual EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public void UseGame(Assembly p_Types) => m_Types = GameTypes.In(p_Types);

    public Assembly UsedTypes => DefaultTypes.GetType("DataContainer").Assembly;

    public virtual IPartitionConverter ForGame(IContainerTypeResolver p_Types) => new PartitionConverter(p_Types);

    public DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object) => FromPartitionObject(p_Name, p_Object, DefaultTypes);

    public virtual DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object, IContainerTypeResolver p_Types)
    {
        using var s_Reader = new EbxReader(p_Types);
        return s_Reader.ParsePartition(p_Name, p_Object);
    }

    public DatabasePartitionBase FromJsonString(string p_JsonString) => FromJsonStream(new StringReader(p_JsonString));

    public DatabasePartitionBase FromJsonStream(TextReader p_JsonReader) => FromJsonStream(p_JsonReader, DefaultTypes);

    public virtual DatabasePartitionBase FromJsonStream(TextReader p_JsonReader, IContainerTypeResolver p_Types) => DatabasePartition.FromJsonStream(p_JsonReader, p_Types);
}
