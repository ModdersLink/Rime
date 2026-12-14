using RimeLib.Content.Mounting;
using RimeLib.Serialization;

namespace RimeLib.Editor.Sessions;

/// <summary>
/// One session's parsed partitions, so a partition opened in several places is parsed once. Keeps
/// the most recently used <see cref="Capacity"/> and drops the rest. Callers share what they get
/// and must not change it outside the undo history; partitions that are open or edited are pinned by
/// the session (<see cref="GameSession.EditPartition"/>), so the one shared object outlives the cache.
/// </summary>
public sealed class PartitionCache
{
    private readonly object m_Lock = new();
    private readonly Dictionary<Key, LinkedListNode<Entry>> m_Entries = new();
    private readonly LinkedList<Entry> m_Recent = new(); // most recent first

    public PartitionCache(int p_Capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(p_Capacity, 1);
        Capacity = p_Capacity;
    }

    public int Capacity { get; }

    public int Count
    {
        get
        {
            lock (m_Lock)
                return m_Entries.Count;
        }
    }

    /// <summary>
    /// The partition, parsed by <paramref name="p_Parse"/> on first use. Parallel callers for the same
    /// partition wait for one parse. A parse that throws isn't kept, so the next call tries again.
    /// </summary>
    public DatabasePartitionBase GetOrParse(string p_Name, IObjectVariant p_Variant, Func<string, IObjectVariant, DatabasePartitionBase> p_Parse)
    {
        var s_Key = new Key(p_Variant, p_Name);
        Lazy<DatabasePartitionBase> s_Value;

        lock (m_Lock)
        {
            if (m_Entries.TryGetValue(s_Key, out var s_Node))
            {
                m_Recent.Remove(s_Node);
                m_Recent.AddFirst(s_Node);
                s_Value = s_Node.Value.Value;
            }
            else
            {
                s_Value = new Lazy<DatabasePartitionBase>(() => p_Parse(p_Name, p_Variant));
                m_Entries[s_Key] = m_Recent.AddFirst(new Entry(s_Key, s_Value));

                while (m_Entries.Count > Capacity)
                {
                    m_Entries.Remove(m_Recent.Last!.Value.Key);
                    m_Recent.RemoveLast();
                }
            }
        }

        try
        {
            return s_Value.Value;
        }
        catch
        {
            lock (m_Lock)
            {
                if (m_Entries.TryGetValue(s_Key, out var s_Node) && s_Node.Value.Value == s_Value)
                {
                    m_Entries.Remove(s_Key);
                    m_Recent.Remove(s_Node);
                }
            }

            throw;
        }
    }

    public void Clear()
    {
        lock (m_Lock)
        {
            m_Entries.Clear();
            m_Recent.Clear();
        }
    }

    /// <summary>A variant is the mounted object itself, so it is compared by reference.</summary>
    private readonly record struct Key(IObjectVariant Variant, string Name)
    {
        public bool Equals(Key p_Other) =>
            ReferenceEquals(Variant, p_Other.Variant) && string.Equals(Name, p_Other.Name, StringComparison.Ordinal);

        public override int GetHashCode() =>
            HashCode.Combine(System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Variant), StringComparer.Ordinal.GetHashCode(Name));
    }

    private sealed record Entry(Key Key, Lazy<DatabasePartitionBase> Value);
}
