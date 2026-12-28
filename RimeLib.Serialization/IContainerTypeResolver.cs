using System;
using System.Collections.Generic;
using System.Reflection;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization;

/// <summary>
/// Finds the C# type for an EBX type name (container, struct or enum) for one game. Each open game
/// has its own, so two games on the same engine with different bindings don't see each other's types.
/// </summary>
public interface IContainerTypeResolver
{
    /// <summary>The type of this name, or none.</summary>
    Type? FindType(string p_Name);

    /// <summary>The type with this guid, or none; engines before Frostbite 2021 name types instead.</summary>
    Type? FindType(GUID p_TypeGuid) => null;

    /// <summary>The type of this name; throws if there is none.</summary>
    Type GetType(string p_Name) =>
        FindType(p_Name) ?? throw new ArgumentException($"The type you provided does not exist, or is not loaded: {p_Name}");
}

/// <summary>Makes an engine's <see cref="IContainerTypeResolver"/> for a game.</summary>
public interface IContainerTypeResolverFactory : IEngineInterface
{
    /// <summary>
    /// A resolver over the engine's own types and <paramref name="p_Bindings"/>, the game's binding
    /// assemblies (none for a game without bindings). Nothing else loaded in the process is used.
    /// </summary>
    IContainerTypeResolver Create(IReadOnlyList<Assembly> p_Bindings);
}
