using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using FbUtils = RimeLib.Frostbite.Utils;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>A prefab in a copy of its partition, in which some objects give way to others along with their connections.</summary>
internal sealed class PrefabChange
{
    /// <summary>The flags of an object that events and properties reach on client and server.</summary>
    private const uint c_Connected = 3u << 25 | 3u << 27;

    private readonly string m_Rule;
    private readonly IContainerTypeResolver m_Types;

    /// <param name="p_Rule">What makes the change, which the ids of what it adds are derived from.</param>
    public PrefabChange(DatabasePartitionBase p_Partition, IPrefabBlueprint p_Prefab, string p_Rule)
    {
        (m_Rule, m_Types) = (p_Rule, GameTypes.Of(p_Prefab));
        (Partition, Prefab) = Glides.Open(p_Partition, p_Prefab);
        Prefab.LinkConnections = p_Prefab.LinkConnections.ToList();
    }

    public DatabasePartition Partition { get; }

    public IPrefabBlueprint Prefab { get; }

    public static int Hash(string p_Name) => (int)FbUtils.HashQuick(p_Name);

    /// <summary>The instance of the partition a reference is to, if it is to one.</summary>
    public DataContainerBase? At(ICtrRef<IDataContainer> p_Ref) => At(Partition, p_Ref);

    public static DataContainerBase? At(DatabasePartitionBase p_Partition, ICtrRef<IDataContainer> p_Ref) =>
        p_Ref.IsNull() || p_Ref.PartitionGuid != p_Partition.PartitionGuid ? null : p_Partition.FindInstance(p_Ref.InstanceId);

    public T New<T>(Action<T> p_Set) where T : class => m_Types.Create(p_Set);

    /// <summary>Adds an object, under an id that stays the same with every conversion.</summary>
    /// <param name="p_For">What it stands in for.</param>
    /// <param name="p_What">What it is of that.</param>
    public T Add<T>(object p_For, string p_What, Action<T> p_Set) where T : class, IGameObjectData
    {
        var s_Object = New(p_Set);
        s_Object.Flags |= c_Connected;
        var s_Instance = (DataContainerBase)(object)s_Object;
        s_Instance.InstanceId = new DataContainerId.Guid(PartitionConversion.Derived(Partition.PartitionGuid, $"{m_Rule}/{((DataContainerBase)p_For).InstanceId}/{p_What}"));
        s_Instance.Partition = Partition;
        Partition.InstanceMap.Add(s_Instance.InstanceId, s_Instance);
        Prefab.Objects.Add(new SharedRef<IGameObjectData>(Partition.PartitionGuid, s_Instance.InstanceId));
        return s_Object;
    }

    /// <summary>Takes an object out, with what is still connected to it.</summary>
    public void Remove(object p_Object)
    {
        var s_Id = ((DataContainerBase)p_Object).InstanceId;
        bool Is(CtrRefBase p_Ref) => p_Ref.PartitionGuid == Partition.PartitionGuid && p_Ref.InstanceId.Equals(s_Id);
        Partition.InstanceMap.Remove(s_Id);
        Prefab.Objects = Prefab.Objects.Where(p_O => !Is((CtrRefBase)p_O)).ToList();
        Prefab.EventConnections = Prefab.EventConnections.Where(p_C => !Is((CtrRefBase)p_C.Source) && !Is((CtrRefBase)p_C.Target)).ToList();
        Prefab.PropertyConnections = Prefab.PropertyConnections.Where(p_C => !Is((CtrRefBase)p_C.Source) && !Is((CtrRefBase)p_C.Target)).ToList();
        Prefab.LinkConnections = Prefab.LinkConnections.Where(p_C => !Is((CtrRefBase)p_C.Source) && !Is((CtrRefBase)p_C.Target)).ToList();
    }

    /// <summary>Puts connections in the place of each event connection, itself where there is nothing to replace.</summary>
    public void ReplaceEvents(Func<IEventConnection, IEnumerable<IEventConnection>> p_By) => Prefab.EventConnections = Prefab.EventConnections.SelectMany(p_By).ToList();

    /// <summary>Puts connections in the place of each property connection, itself where there is nothing to replace.</summary>
    public void ReplaceProperties(Func<IPropertyConnection, IEnumerable<IPropertyConnection>> p_By) => Prefab.PropertyConnections = Prefab.PropertyConnections.SelectMany(p_By).ToList();

    public IEventConnection Event(ICtrRef<IDataContainer> p_Source, int p_Event, ICtrRef<IDataContainer> p_Target, int p_Does, EventConnectionTargetType p_Where) => New<IEventConnection>(p_New =>
    {
        p_New.Source = p_Source;
        p_New.Target = p_Target;
        p_New.SourceEvent = New<IEventSpec>(p_Spec => p_Spec.Id = p_Event);
        p_New.TargetEvent = New<IEventSpec>(p_Spec => p_Spec.Id = p_Does);
        p_New.TargetType = p_Where;
    });

    public IPropertyConnection Property(ICtrRef<IDataContainer> p_Source, int p_From, ICtrRef<IDataContainer> p_Target, int p_To) => New<IPropertyConnection>(p_New =>
    {
        p_New.Source = p_Source;
        p_New.Target = p_Target;
        p_New.SourceFieldId = p_From;
        p_New.TargetFieldId = p_To;
    });

    /// <summary>Has the server do something at an object when another says something.</summary>
    public void Tell(object p_Source, string p_Event, object p_Target, string p_Does) =>
        Prefab.EventConnections.Add(Event(To(p_Source), Hash(p_Event), To(p_Target), Hash(p_Does), EventConnectionTargetType.EventConnectionTargetType_Server));

    public void Lead(object p_Source, int p_From, object p_Target, string p_To) => Prefab.PropertyConnections.Add(Property(To(p_Source), p_From, To(p_Target), Hash(p_To)));

    public ICtrRef<IDataContainer> To(object p_Instance) => new SharedRef<IDataContainer>(Partition.PartitionGuid, ((DataContainerBase)p_Instance).InstanceId);
}
