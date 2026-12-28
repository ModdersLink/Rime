using System;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.IO;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2_0;

public class PartitionGenerator : IPartitionGenerator
{
    public EngineType[] GetSupportedEngines()
    {
        return new[] { EngineType.Frostbite2_0 };
    }

    public void Generate(DatabasePartitionBase p_Partition, RimeWriter p_ResourceWriter)
    {
        if (p_Partition is not DatabasePartition s_Partition)
            throw new ArgumentException("Cannot generate a partition resource from a partition created for a different engine type.", nameof(p_Partition));

        // The classes of this assembly write themselves; those TypeGenerator makes are written by layout.
        if (s_Partition.InstanceMap.Values.Any(p_Instance => p_Instance is not fb.DataContainer))
        {
            new EbxLayoutWriter().Write(p_ResourceWriter, s_Partition);
            return;
        }

        var s_Writer = new EbxWriter();
        s_Writer.Serialize(p_ResourceWriter, s_Partition);
    }
}
