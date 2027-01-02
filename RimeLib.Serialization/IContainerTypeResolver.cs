using System;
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

    /// <summary>The type with this guid, or none; before Frostbite 2021 files name types instead.</summary>
    Type? FindType(GUID p_TypeGuid) => null;

    /// <summary>The type of this name; throws if there is none.</summary>
    Type GetType(string p_Name) =>
        FindType(p_Name) ?? throw new ArgumentException($"The type you provided does not exist, or is not loaded: {p_Name}");
}
