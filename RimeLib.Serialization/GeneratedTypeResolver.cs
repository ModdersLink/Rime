using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Serialization;

/// <summary>
/// The types of one game, from the assembly TypeGenerator made for it (<c>RimeLib.Serialization.&lt;game&gt;</c>).
/// </summary>
public sealed class GeneratedTypeResolver : IContainerTypeResolver
{
    private readonly FrozenDictionary<string, Type> m_Types;
    private readonly FrozenDictionary<GUID, Type> m_TypesByGuid;

    public GeneratedTypeResolver(Assembly p_Assembly)
    {
        m_Types = p_Assembly.GetExportedTypes()
            .Where(p_Type => p_Type.IsEnum || p_Type.GetCustomAttribute<ContainerTypeAttribute>() != null)
            .ToDictionary(p_Type => p_Type.Name, StringComparer.Ordinal)
            .ToFrozenDictionary(StringComparer.Ordinal);

        m_TypesByGuid = m_Types.Values
            .Select(p_Type => (Type: p_Type, Id: p_Type.GetCustomAttribute<ContainerIdAttribute>(false)))
            .Where(p_Entry => p_Entry.Id != null)
            .ToFrozenDictionary(p_Entry => p_Entry.Id!.Guid, p_Entry => p_Entry.Type);
    }

    public Type? FindType(string p_Name) => m_Types.GetValueOrDefault(p_Name) ?? m_Types.GetValueOrDefault(p_Name.Replace("::", "__"));

    public Type? FindType(GUID p_TypeGuid) => m_TypesByGuid.GetValueOrDefault(p_TypeGuid);
}
