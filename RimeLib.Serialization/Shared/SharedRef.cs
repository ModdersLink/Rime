using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Shared;

/// <summary>A reference by shared interface, for giving to a game's property, which keeps it as a reference of its own type.</summary>
public class SharedRef<T> : CtrRefBase, ICtrRef<T> where T : class
{
    public SharedRef()
    {
    }

    public SharedRef(GUID p_PartitionGuid, DataContainerId p_InstanceId) : base(p_PartitionGuid, p_InstanceId)
    {
    }

    public SharedRef(CtrRefBase p_Other) : base(p_Other.PartitionGuid, p_Other.InstanceId)
    {
    }

    public new T? Get() => base.Get() as T;
}
