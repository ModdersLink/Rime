using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite1_5;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>The partitions and resources of a mounted game by their names, each partition read once.</summary>
public sealed class GameContent(IEngineMounter p_Mounter)
{
    private readonly Dictionary<string, DbxPartition?> m_Partitions = new(StringComparer.OrdinalIgnoreCase);

    public DbxPartition? Partition(string p_Name)
    {
        if (!m_Partitions.TryGetValue(p_Name, out var s_Partition))
        {
            m_Partitions[p_Name] = s_Partition = p_Mounter.TryGetPartition(p_Name.ToLowerInvariant(), out var s_Object)
                ? new DbxPartition(p_Name, s_Object.FirstVariant.ReadAll())
                : null;
        }

        return s_Partition;
    }

    /// <summary>What a reference of the partition leads to, none when that is not in the game.</summary>
    public DbxInstance? Follow(DbxPartition p_From, string? p_Reference)
    {
        if (p_Reference == null)
            return null;

        var (s_Partition, s_Id) = DbxPartition.Split(p_Reference);
        return (s_Partition == null ? p_From : Partition(s_Partition))?.Find(s_Id);
    }

    public DbxInstance? Follow(DbxInstance? p_From, string p_Field) => p_From == null ? null : Follow(p_From.Partition, p_From.Reference(p_Field));

    public IEnumerable<DbxInstance> FollowAll(DbxInstance p_From, string p_Field) =>
        p_From.References(p_Field).Select(p_Reference => Follow(p_From.Partition, p_Reference)).OfType<DbxInstance>();

    public (byte[] Data, ResourceType Type)? Resource(string p_Name) =>
        p_Mounter.TryGetResource(p_Name.ToLowerInvariant(), out var s_Object) && s_Object.FirstVariant is { } s_Variant
            ? (s_Variant.ReadAll(), s_Variant.GetResourceType())
            : null;
}
