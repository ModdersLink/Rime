using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using FbUtils = RimeLib.Frostbite.Utils;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>What a looping movie does, for an engine whose movies say when they end but do not loop: its end starts it again.</summary>
internal static class Movies
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2013_2);

    /// <summary>The partition with its looping movies started by their own end; the same partition where it has none.</summary>
    public static DatabasePartitionBase Loop(DatabasePartitionBase p_Partition)
    {
        var s_Movies = p_Partition.Instances.OfType<IMovieEntityData>().Where(p_M => p_M.IsLooping).ToList();
        if (p_Partition.PrimaryInstance is not IPrefabBlueprint s_Prefab || s_Movies.Count == 0)
            return p_Partition;

        var (s_Result, s_Changed) = Glides.Open(p_Partition, s_Prefab);
        foreach (var s_Movie in s_Movies)
        {
            s_Changed.EventConnections.Add(s_Types.Create<IEventConnection>(p_New =>
            {
                p_New.Source = new SharedRef<IDataContainer>(p_Partition.PartitionGuid, ((DataContainerBase)s_Movie).InstanceId);
                p_New.Target = new SharedRef<IDataContainer>(p_Partition.PartitionGuid, ((DataContainerBase)s_Movie).InstanceId);
                p_New.SourceEvent = s_Types.Create<IEventSpec>(p_EventSpec => p_EventSpec.Id = (int)FbUtils.HashQuick("Stop"));
                p_New.TargetEvent = s_Types.Create<IEventSpec>(p_EventSpec => p_EventSpec.Id = (int)FbUtils.HashQuick("Start"));
                p_New.TargetType = EventConnectionTargetType.EventConnectionTargetType_Client;
            }));
        }

        return s_Result;
    }
}
