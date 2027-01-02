using System.Collections.Concurrent;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;

/// <summary>
/// Entries that several bundles have, once each. Later games list millions of entries, most of them again and again.
/// </summary>
internal sealed class EntryPool
{
    private readonly ConcurrentDictionary<PartitionEntry, PartitionEntry> m_Partitions = new();
    private readonly ConcurrentDictionary<(string, CasLocation), ResourceEntry> m_Resources = new();
    private readonly ConcurrentDictionary<(GUID, uint, CasLocation), ChunkEntry> m_Chunks = new();

    public PartitionEntry Share(PartitionEntry p_Entry) => m_Partitions.GetOrAdd(p_Entry, p_Entry);

    public ResourceEntry Share(ResourceEntry p_Entry)
    {
        // Records compare arrays by reference
        var s_Shared = m_Resources.GetOrAdd((p_Entry.Name, p_Entry.Location), p_Entry);
        return s_Shared.Meta.AsSpan().SequenceEqual(p_Entry.Meta) && s_Shared with { Meta = p_Entry.Meta } == p_Entry ? s_Shared : p_Entry;
    }

    public ChunkEntry Share(ChunkEntry p_Entry)
    {
        var s_Shared = m_Chunks.GetOrAdd((p_Entry.Id, p_Entry.LogicalOffset, p_Entry.Location), p_Entry);
        return s_Shared == p_Entry ? s_Shared : p_Entry;
    }
}
