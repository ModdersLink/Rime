using System;
using System.Collections.Frozen;
using System.Linq;
using RimeLib.Serialization.Attributes;
using System.Collections.Generic;
using System.Reflection;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>
/// Frostbite 2.0's own EBX types: the <c>fb</c> types compiled into this assembly, by name. Every game
/// without game types shares it; a game's types are its <see cref="RimeLib.Serialization.Types.GameTypes"/>.
/// </summary>
public sealed class ContainerTypeResolver : IContainerTypeResolver
{
    public static ContainerTypeResolver Instance { get; } = new();

    private readonly Lazy<FrozenDictionary<string, Type>> m_Types = new(() =>
        typeof(ContainerTypeResolver).Assembly.GetTypes()
            .Where(p_T => p_T.Namespace == "fb" && p_T.GetCustomAttribute<ContainerTypeAttribute>() != null)
            .ToFrozenDictionary(p_T => p_T.Name, StringComparer.Ordinal));

    private ContainerTypeResolver()
    {
    }

    public Type? FindType(string p_Name) => m_Types.Value.GetValueOrDefault(p_Name);
}

public sealed class ContainerTypeResolverFactory : IContainerTypeResolverFactory
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    /// <summary>The shared resolver; Frostbite 2.0 has no binding assemblies, so any given are ignored.</summary>
    public IContainerTypeResolver Create(IReadOnlyList<Assembly> p_Bindings) => ContainerTypeResolver.Instance;
}
