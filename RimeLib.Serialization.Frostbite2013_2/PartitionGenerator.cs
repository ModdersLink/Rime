using System;
using RimeLib.Frostbite;
using RimeLib.IO;
using RimeLib.Serialization.Frostbite2013_2.Ebx;

namespace RimeLib.Serialization.Frostbite2013_2;

public class PartitionGenerator : IPartitionGenerator
{
    private readonly IContainerTypeResolver m_Types;

    /// <summary>A generator using the layouts read through <see cref="DataContainerTypeRegistry.Default"/>.</summary>
    public PartitionGenerator() : this(DataContainerTypeRegistry.Default)
    {
    }

    private PartitionGenerator(IContainerTypeResolver p_Types)
    {
        m_Types = p_Types;
    }

    public EngineType[] GetSupportedEngines()
    {
        return new[] { EngineType.Frostbite2013_2 };
    }

    public void Generate(DatabasePartitionBase p_Partition, RimeWriter p_ResourceWriter)
    {
        if (p_Partition is not DatabasePartition s_Partition)
            throw new ArgumentException("Cannot generate a partition resource from a partition created for a different engine type.", nameof(p_Partition));

        new EbxWriter(m_Types).Write(p_ResourceWriter, s_Partition);
    }

    public IPartitionGenerator ForGame(IContainerTypeResolver p_Types) => new PartitionGenerator(p_Types);
}
