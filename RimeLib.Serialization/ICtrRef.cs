using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization;

/// <summary>
/// A reference to a <typeparamref name="T"/> that also converts to references to the types T extends or implements.
/// </summary>
public interface ICtrRef<out T> where T : class
{
    GUID PartitionGuid { get; }

    DataContainerId InstanceId { get; }

    /// <summary>The referenced instance, or null when it isn't loaded or isn't a T.</summary>
    T? Get();

    bool IsNull();

    void SetValue(CtrRefBase p_Other);
}
