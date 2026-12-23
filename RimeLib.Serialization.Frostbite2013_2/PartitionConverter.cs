using System.IO;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite2013_2.Ebx;

namespace RimeLib.Serialization.Frostbite2013_2;


// public delegate void unmanaged(fb.Asset, );
public class PartitionConverter : IPartitionConverter
{
    private readonly IContainerTypeResolver m_Types;

    /// <summary>A converter using <see cref="DataContainerTypeRegistry.Default"/>.</summary>
    public PartitionConverter() : this(DataContainerTypeRegistry.Default)
    {
    }

    private PartitionConverter(IContainerTypeResolver p_Types)
    {
        m_Types = p_Types;
    }

    public EngineType[] GetSupportedEngines()
    {
        return new[] { EngineType.Frostbite2013_2 };
    }

    public DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object) =>
        FromPartitionObject(p_Name, p_Object, m_Types);

    public DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object, IContainerTypeResolver p_Types)
    {
        using var s_Reader = new EbxReader(p_Types);
        return s_Reader.ParsePartition(p_Name, p_Object);
    }

    public DatabasePartitionBase FromJsonStream(TextReader p_JsonReader, IContainerTypeResolver p_Types)
    {
        return DatabasePartition.FromJsonStream(p_JsonReader, p_Types);
    }

    public DatabasePartitionBase FromJsonString(string p_JsonString)
    {
        using var s_Reader = new StringReader(p_JsonString);
        return FromJsonStream(s_Reader, m_Types);
    }

    public DatabasePartitionBase FromJsonStream(TextReader p_JsonReader) => FromJsonStream(p_JsonReader, m_Types);

    public IPartitionConverter ForGame(IContainerTypeResolver p_Types) => new PartitionConverter(p_Types);
}
