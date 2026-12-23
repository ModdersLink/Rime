using System.Linq;
using fb.Entity;
using fb.GameShared;
using RimeLib.Serialization.Frostbite2013_2.Ebx;
using FbUtils = RimeLib.Frostbite.Utils;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>What a looping movie does, for an engine whose movies say when they end but do not loop: its end starts it again.</summary>
internal static class Movies
{
    /// <summary>The partition with its looping movies started by their own end; the same partition where it has none.</summary>
    public static DatabasePartitionBase Loop(DatabasePartitionBase p_Partition)
    {
        var s_Movies = p_Partition.Instances.OfType<MovieEntityData>().Where(p_M => p_M.IsLooping).ToList();
        if (p_Partition.PrimaryInstance is not PrefabBlueprint s_Prefab || s_Movies.Count == 0)
            return p_Partition;

        var (s_Result, s_Changed) = Glides.Open(p_Partition, s_Prefab);
        foreach (var s_Movie in s_Movies)
        {
            s_Changed.EventConnections.Add(new EventConnection
            {
                Source = new(p_Partition.PartitionGuid, s_Movie.InstanceId), Target = new(p_Partition.PartitionGuid, s_Movie.InstanceId),
                SourceEvent = new EventSpec { Id = (int)FbUtils.HashQuick("Stop") }, TargetEvent = new EventSpec { Id = (int)FbUtils.HashQuick("Start") },
                TargetType = EventConnectionTargetType.EventConnectionTargetType_Client,
            });
        }

        return s_Result;
    }
}
