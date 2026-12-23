using System.Linq;
using fb.Core;
using fb.Entity;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2013_2.Ebx;
using FbUtils = RimeLib.Frostbite.Utils;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// What a switch says as the level starts, for an engine whose switches only speak when they change. A client is told its
/// value as it joins, which is a change, so without this only the server is left as it was built.
/// </summary>
internal static class Starts
{
    /// <summary>How long after its start a switch speaks, in seconds: what it speaks to is there by then.</summary>
    private const float c_Wait = 0.1f;

    /// <summary>The partition with its switches asked once by the server; the same partition where none speaks at the start.</summary>
    public static DatabasePartitionBase Ask(DatabasePartitionBase p_Partition)
    {
        var s_Switches = p_Partition.Instances.OfType<CompareBoolEntityData>().Where(p_S => p_S.TriggerOnStart && p_S.Realm != Realm.Realm_Client).ToList();
        if (p_Partition.PrimaryInstance is not PrefabBlueprint s_Prefab || s_Switches.Count == 0)
            return p_Partition;

        var (s_Result, s_Changed) = Glides.Open(p_Partition, s_Prefab);
        var s_Start = new DelayEntityData { Delay = c_Wait, Realm = Realm.Realm_Server, AutoStart = true, RunOnce = true, Partition = s_Result };
        s_Start.InstanceId = new DataContainerId.Guid(PartitionConversion.Derived(p_Partition.PartitionGuid, "start"));
        s_Result.InstanceMap.Add(s_Start.InstanceId, s_Start);
        s_Changed.Objects.AddRef(new CtrRefBase(p_Partition.PartitionGuid, s_Start.InstanceId));
        foreach (var s_Switch in s_Switches)
        {
            var s_Asked = Glides.Copy(s_Switch);
            s_Asked.Flags |= Glides.TakesEvents;
            s_Result.InstanceMap[s_Switch.InstanceId] = s_Asked;
            s_Changed.EventConnections.Add(new EventConnection
            {
                Source = new(p_Partition.PartitionGuid, s_Start.InstanceId), Target = new(p_Partition.PartitionGuid, s_Switch.InstanceId),
                SourceEvent = new EventSpec { Id = (int)FbUtils.HashQuick("Out") }, TargetEvent = new EventSpec { Id = (int)FbUtils.HashQuick("In") },
                TargetType = EventConnectionTargetType.EventConnectionTargetType_Server,
            });
        }

        return s_Result;
    }
}
