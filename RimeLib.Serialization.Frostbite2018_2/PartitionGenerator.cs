using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2018_2;

/// <summary>
/// Writes partitions in the format the game has its own in: the games of this engine don't share one, Battlefield V still has
/// that of Frostbite 2013.2.
/// </summary>
public class PartitionGenerator : Frostbite2_0.PartitionGenerator
{
    protected override EbxFormat FormatFor(DatabasePartition p_Partition) =>
        p_Partition.FileFormat ?? EbxLayoutLibrary.FormatOf(p_Partition.PrimaryInstance.GetType().Assembly)
        ?? throw new InvalidOperationException("The format of the game's partitions isn't known until one of them was read.");

    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2018_2];
}
