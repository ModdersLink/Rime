using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization;

/// <summary>
/// The types of one game, from the assembly TypeGenerator made for it (<c>RimeLib.Serialization.&lt;game&gt;</c>).
/// </summary>
public sealed class GeneratedTypeResolver : IContainerTypeResolver
{
    private readonly FrozenDictionary<string, Type> m_Types;

    /// <summary>The assembly with the game's types.</summary>
    public Assembly Game { get; }

    public GeneratedTypeResolver(Assembly p_Assembly)
    {
        Game = p_Assembly;
        m_Types = p_Assembly.GetExportedTypes()
            .Where(p_Type => p_Type.IsEnum || p_Type.GetCustomAttribute<ContainerTypeAttribute>() != null)
            .ToDictionary(p_Type => p_Type.Name, StringComparer.Ordinal)
            .ToFrozenDictionary(StringComparer.Ordinal);
    }

    public Type? FindType(string p_Name) => m_Types.GetValueOrDefault(p_Name) ?? m_Types.GetValueOrDefault(p_Name.Replace("::", "__"));
}
