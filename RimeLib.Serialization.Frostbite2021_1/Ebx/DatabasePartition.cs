using Newtonsoft.Json;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Frostbite2021_1.Ebx;

public class DatabasePartition : DatabasePartitionBase
{
    private readonly List<DataContainerBase> m_Instances = new();

    /// <summary>All instances in the file's order; the first is the primary one.</summary>
    public override IEnumerable<DataContainerBase> Instances => m_Instances;

    public override DataContainerBase PrimaryInstance => m_Instances[0];

    /// <summary>
    /// Pointers in the file that no field of the types accounts for. Any mean that the types differ from the ones the file was made
    /// with, so values can be missing.
    /// </summary>
    public int UnreadPointers { get; internal set; }

    /// <summary>Fields that point somewhere where the file has no pointer; they keep their default.</summary>
    public int UnlistedPointers { get; internal set; }

    public override bool AddInstance(DataContainerBase p_Instance)
    {
        if (m_Instances.Any(p_Other => p_Other.InstanceId == p_Instance.InstanceId))
            return false;

        m_Instances.Add(p_Instance);
        return true;
    }

    internal void Append(DataContainerBase p_Instance) => m_Instances.Add(p_Instance);

    public override string ToJsonString(Formatting p_Formatting = Formatting.None) => throw new NotSupportedException();

    public override void ToJsonStream(TextWriter p_Writer, Formatting p_Formatting = Formatting.None) => throw new NotSupportedException();
}
