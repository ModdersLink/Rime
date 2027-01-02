using System.Collections.Generic;
using System.IO;
using RimeLib.IO;

namespace RimeLib.Serialization;

public interface IPartitionGenerator : IEngineInterface
{
    public void Generate(DatabasePartitionBase p_Partition, RimeWriter p_ResourceWriter);

    /// <summary>
    /// A generator that writes with what one game's resolver learned when reading that game's
    /// partitions. Engines that write without learned data return themselves.
    /// </summary>
    public IPartitionGenerator ForGame(IContainerTypeResolver p_Types) => this;

    /// <summary>What of a partition isn't written because the game has no field for it, for someone to read.</summary>
    public IReadOnlyList<string> GetLeftOut(DatabasePartitionBase p_Partition) => [];
}

public static class PartitionGenerators
{
    /// <summary>The partition as the game stores it.</summary>
    public static byte[] ToBytes(this IPartitionGenerator p_Generator, DatabasePartitionBase p_Partition)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream))
            p_Generator.Generate(p_Partition, s_Writer);

        return s_Stream.ToArray();
    }
}
