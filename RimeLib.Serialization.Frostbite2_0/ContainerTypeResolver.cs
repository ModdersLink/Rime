using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>
/// Frostbite 2.0's EBX types: the <c>fb</c> types compiled into this assembly, found the way the
/// readers find them (<c>Type.GetType("fb." + name)</c>, which only searches this assembly). They
/// don't vary per game, so every game shares one resolver.
/// </summary>
public sealed class ContainerTypeResolver : IContainerTypeResolver
{
    public static ContainerTypeResolver Instance { get; } = new();

    private readonly ConcurrentDictionary<string, Type?> m_Types = new(StringComparer.Ordinal);

    private ContainerTypeResolver()
    {
    }

    public Type? FindType(string p_Name) => m_Types.GetOrAdd(p_Name, p_N => Type.GetType($"fb.{p_N}"));
}

public sealed class ContainerTypeResolverFactory : IContainerTypeResolverFactory
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    /// <summary>The shared resolver; Frostbite 2.0 has no binding assemblies, so any given are ignored.</summary>
    public IContainerTypeResolver Create(IReadOnlyList<Assembly> p_Bindings) => ContainerTypeResolver.Instance;
}
