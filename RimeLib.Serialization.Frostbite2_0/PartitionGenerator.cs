using System;
using RimeLib.Frostbite;
using RimeLib.IO;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2_0;

public class PartitionGenerator : IPartitionGenerator
{
    protected virtual EbxFormat Format => EbxFormat.Frostbite2_0;

    protected virtual EbxFormat FormatFor(DatabasePartition p_Partition) => Format;

    public virtual EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public void Generate(DatabasePartitionBase p_Partition, RimeWriter p_ResourceWriter)
    {
        if (p_Partition is not DatabasePartition s_Partition)
            throw new ArgumentException("Cannot generate a partition resource from a partition created for a different engine type.", nameof(p_Partition));

        new EbxWriter(FormatFor(s_Partition)).Write(p_ResourceWriter, s_Partition);
    }
}
