using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace RimeLib.Content.Frostbite2_0.Mounting
{
    /// <summary>
    /// A dictionary that can be made over another one, which it adds to and never changes. Unlike a copy of a
    /// ConcurrentDictionary it keeps the order, and what a build takes from the game depends on the order.
    /// </summary>
    internal sealed class LayeredDictionary<TKey, TValue> : IReadOnlyDictionary<TKey, TValue> where TKey : notnull
    {
        private readonly LayeredDictionary<TKey, TValue>? m_Below;
        private readonly Func<TValue, TValue>? m_CopyValue;
        private readonly ConcurrentDictionary<TKey, TValue> m_Own = new();

        public LayeredDictionary()
        {
        }

        /// <param name="p_CopyValue">Copies a value of the dictionary below, for an update that changes it.</param>
        public LayeredDictionary(LayeredDictionary<TKey, TValue> p_Below, Func<TValue, TValue> p_CopyValue)
        {
            m_Below = p_Below;
            m_CopyValue = p_CopyValue;
        }

        public TValue this[TKey p_Key] => TryGetValue(p_Key, out var s_Value) ? s_Value : throw new KeyNotFoundException($"There is no '{p_Key}'.");

        public void AddOrUpdate(TKey p_Key, Func<TKey, TValue> p_Add, Func<TKey, TValue, TValue> p_Update)
        {
            m_Own.AddOrUpdate(p_Key,
                p_New => m_Below != null && m_Below.TryGetValue(p_New, out var s_Below) ? p_Update(p_New, m_CopyValue!(s_Below)) : p_Add(p_New),
                p_Update);
        }

        public bool TryGetValue(TKey p_Key, [MaybeNullWhen(false)] out TValue p_Value) =>
            m_Own.TryGetValue(p_Key, out p_Value) || m_Below != null && m_Below.TryGetValue(p_Key, out p_Value);

        public bool ContainsKey(TKey p_Key) => TryGetValue(p_Key, out _);

        public int Count => m_Below == null ? m_Own.Count : this.Count();

        public IEnumerable<TKey> Keys => this.Select(p_P => p_P.Key);

        public IEnumerable<TValue> Values => this.Select(p_P => p_P.Value);

        /// <summary>In the order of the dictionary below, with what this one adds at the end.</summary>
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            if (m_Below == null)
                return m_Own.GetEnumerator();

            return m_Below.Select(p_P => m_Own.TryGetValue(p_P.Key, out var s_Own) ? new(p_P.Key, s_Own) : p_P)
                .Concat(m_Own.Where(p_P => !m_Below.ContainsKey(p_P.Key))).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
