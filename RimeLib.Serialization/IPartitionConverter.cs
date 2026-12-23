using System.IO;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Serialization;

public interface IPartitionConverter : IEngineInterface
{
    public DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object);

    /// <summary>
    /// Parses a partition, finding types through one game's resolver. Engines whose types don't
    /// vary per game ignore the resolver.
    /// </summary>
    public DatabasePartitionBase FromPartitionObject(string p_Name, IObjectVariant p_Object, IContainerTypeResolver p_Types) =>
        FromPartitionObject(p_Name, p_Object);

    /// <summary>Reads a partition from JSON, finding types through one game's resolver.</summary>
    public DatabasePartitionBase FromJsonStream(TextReader p_JsonReader, IContainerTypeResolver p_Types) =>
        FromJsonStream(p_JsonReader);
    public DatabasePartitionBase FromJsonString(string p_JsonString);
    public DatabasePartitionBase FromJsonStream(TextReader p_JsonReader);

    /// <summary>
    /// A converter whose reads without a resolver use one game's resolver. Engines whose reads don't
    /// depend on the game return themselves.
    /// </summary>
    public IPartitionConverter ForGame(IContainerTypeResolver p_Types) => this;
}
