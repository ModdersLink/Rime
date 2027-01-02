using RimeLib.Frostbite;
using RimeLib.IO;
using RimeLib.Serialization.Frostbite2021_1.Ebx;

namespace RimeLib.Serialization.Frostbite2021_1;

/// <summary>
/// Writes partitions. Types are as the partition's own file had them where that is known, and otherwise as the game's types tell.
/// What those don't say, such as the hashes of arrays, is taken from the partitions read before.
/// </summary>
public class PartitionGenerator : IPartitionGenerator
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2021_1, EngineType.Frostbite2024_1, EngineType.Frostbite2025_1];

    public void Generate(DatabasePartitionBase p_Partition, RimeWriter p_ResourceWriter)
    {
        WriterOf(p_Partition).Write(p_ResourceWriter);
    }

    public IReadOnlyList<string> GetLeftOut(DatabasePartitionBase p_Partition) => WriterOf(p_Partition).GetLeftOut().ToArray();

    private static RiffPartitionWriter WriterOf(DatabasePartitionBase p_Partition) => p_Partition is Frostbite2_0.Ebx.DatabasePartition s_Partition
        ? new RiffPartitionWriter(s_Partition)
        : throw new ArgumentException("Cannot generate a partition resource from a partition created for a different engine type.", nameof(p_Partition));
}
