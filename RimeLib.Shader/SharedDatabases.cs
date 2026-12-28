using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using RimeLib.Frostbite;

namespace RimeLib.Shader;

/// <summary>
/// The shader databases several conversions read, each read once, by the first that asks for it. A parsed database takes
/// hundreds of megabytes, so only the shaders any of the conversions takes stay.
/// </summary>
/// <param name="p_Keys">The keys of those shaders.</param>
public sealed class SharedDatabases(IReadOnlySet<uint> p_Keys)
{
    private readonly ConcurrentDictionary<IReadableObject, Lazy<object>> m_Read = new(ReferenceEqualityComparer.Instance);

    /// <param name="p_Read">Reads the shaders with the keys out of the database.</param>
    public T Get<T>(IReadableObject p_Database, Func<IReadableObject, IReadOnlySet<uint>, T> p_Read) where T : class =>
        (T)m_Read.GetOrAdd(p_Database, p_D => new Lazy<object>(() => p_Read(p_D, p_Keys))).Value;
}
