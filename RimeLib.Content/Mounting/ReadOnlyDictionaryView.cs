using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace RimeLib.Content.Mounting
{
    /// <summary>
    /// A live, read-only view of a mounter's dictionary, typed by the interface its values implement.
    /// It copies nothing: reads go to the dictionary, so they see objects mounted after the view was
    /// made. Enumerating it is safe while mounting continues, as for any <see cref="ConcurrentDictionary{TKey,TValue}"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="IReadOnlyDictionary{TKey,TValue}"/> is not covariant, so a dictionary of
    /// <c>MountedObject</c> can't be handed out as one of <c>IMountedObject</c> without this.
    /// <see cref="Count"/>, <see cref="Keys"/> and <see cref="Values"/> take a snapshot of the whole
    /// dictionary; enumerate the view itself on hot paths.
    /// </remarks>
    public sealed class ReadOnlyDictionaryView<TKey, TSource, TValue> : IReadOnlyDictionary<TKey, TValue>
        where TKey : notnull
        where TSource : TValue
    {
        private readonly ConcurrentDictionary<TKey, TSource> m_Source;

        public ReadOnlyDictionaryView(ConcurrentDictionary<TKey, TSource> p_Source)
        {
            m_Source = p_Source;
        }

        public TValue this[TKey p_Key] => m_Source[p_Key];

        public IEnumerable<TKey> Keys => m_Source.Keys;

        public IEnumerable<TValue> Values
        {
            get
            {
                foreach (var s_Pair in m_Source)
                    yield return s_Pair.Value;
            }
        }

        public int Count => m_Source.Count;

        public bool ContainsKey(TKey p_Key) => m_Source.ContainsKey(p_Key);

        public bool TryGetValue(TKey p_Key, [MaybeNullWhen(false)] out TValue p_Value)
        {
            if (m_Source.TryGetValue(p_Key, out var s_Value))
            {
                p_Value = s_Value;
                return true;
            }

            p_Value = default;
            return false;
        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            foreach (var s_Pair in m_Source)
                yield return new KeyValuePair<TKey, TValue>(s_Pair.Key, s_Pair.Value);
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
