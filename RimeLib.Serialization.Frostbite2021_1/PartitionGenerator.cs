using RimeLib.Frostbite;
using RimeLib.IO;
using RimeLib.Serialization.Frostbite2021_1.Ebx;

namespace RimeLib.Serialization.Frostbite2021_1;

/// <summary>
/// Writes partitions with what the ones read before tell of the game's types: only files have the signatures of types, so at least
/// one with each type has to have been read.
/// </summary>
public class PartitionGenerator : IPartitionGenerator
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2021_1, EngineType.Frostbite2024_1, EngineType.Frostbite2025_1];

    public void Generate(DatabasePartitionBase p_Partition, RimeWriter p_ResourceWriter)
    {
        if (p_Partition is not Frostbite2_0.Ebx.DatabasePartition s_Partition)
            throw new ArgumentException("Cannot generate a partition resource from a partition created for a different engine type.", nameof(p_Partition));

        new RiffPartitionWriter(s_Partition).Write(p_ResourceWriter);
    }
}
