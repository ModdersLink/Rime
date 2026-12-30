using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using FbUtils = RimeLib.Frostbite.Utils;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// What a switch says as the level starts, for an engine whose switches only speak when they change. A client is told its
/// value as it joins, which is a change, so without this only the server is left as it was built.
/// </summary>
internal static class Starts
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2013_2);

    /// <summary>How long after its start a switch speaks, in seconds: what it speaks to is there by then.</summary>
    private const float c_Wait = 0.1f;

    /// <summary>The partition with its switches asked once by the server; the same partition where none speaks at the start.</summary>
    public static DatabasePartitionBase Ask(DatabasePartitionBase p_Partition)
    {
        var s_Switches = p_Partition.Instances.OfType<ICompareBoolEntityData>().Where(p_S => p_S.TriggerOnStart && p_S.Realm != Realm.Realm_Client).ToList();
        if (p_Partition.PrimaryInstance is not IPrefabBlueprint s_Prefab || s_Switches.Count == 0)
            return p_Partition;

        var (s_Result, s_Changed) = Glides.Open(p_Partition, s_Prefab);
        var s_Start = s_Types.Create<IDelayEntityData>(p_New =>
        {
            p_New.Delay = c_Wait;
            p_New.Realm = Realm.Realm_Server;
            p_New.AutoStart = true;
            p_New.RunOnce = true;
            ((DataContainerBase)p_New).Partition = s_Result;
        });
        ((DataContainerBase)s_Start).InstanceId = new DataContainerId.Guid(PartitionConversion.Derived(p_Partition.PartitionGuid, "start"));
        s_Result.InstanceMap.Add(((DataContainerBase)s_Start).InstanceId, (DataContainerBase)s_Start);
        s_Changed.Objects.Add(new SharedRef<IGameObjectData>(p_Partition.PartitionGuid, ((DataContainerBase)s_Start).InstanceId));
        foreach (var s_Switch in s_Switches)
        {
            var s_Asked = Glides.Copy(s_Switch);
            s_Asked.Flags |= Glides.TakesEvents;
            s_Result.InstanceMap[((DataContainerBase)s_Switch).InstanceId] = (DataContainerBase)s_Asked;
            s_Changed.EventConnections.Add(s_Types.Create<IEventConnection>(p_New =>
            {
                p_New.Source = new SharedRef<IDataContainer>(p_Partition.PartitionGuid, ((DataContainerBase)s_Start).InstanceId);
                p_New.Target = new SharedRef<IDataContainer>(p_Partition.PartitionGuid, ((DataContainerBase)s_Switch).InstanceId);
                p_New.SourceEvent = s_Types.Create<IEventSpec>(p_EventSpec => p_EventSpec.Id = (int)FbUtils.HashQuick("Out"));
                p_New.TargetEvent = s_Types.Create<IEventSpec>(p_EventSpec => p_EventSpec.Id = (int)FbUtils.HashQuick("In"));
                p_New.TargetType = EventConnectionTargetType.EventConnectionTargetType_Server;
            }));
        }

        return s_Result;
    }
}
