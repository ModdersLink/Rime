using RimeLib.Serialization.Types;
using RimeLib.Frostbite.Core;
using System;
using System.Collections.Generic;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Conversion;

/// <summary>What converting an engine's partitions to another engine takes beyond names that match.</summary>
public sealed class ConversionRules
{
    /// <summary>Types the target names differently: by source type, the target's.</summary>
    public IReadOnlyDictionary<string, string> Types { get; init; } = new Dictionary<string, string>();

    /// <summary>
    /// Target fields set from another source field than the one of the same name: by the source type
    /// (or a base) and target field, where the value comes from.
    /// </summary>
    public IReadOnlyDictionary<(string Type, string Field), FieldSource> Fields { get; init; } = new Dictionary<(string, string), FieldSource>();

    /// <summary>
    /// Partitions whose primary instance is another one in the target: by the source primary's type,
    /// the path to the reference to it.
    /// </summary>
    public IReadOnlyDictionary<string, string> Primary { get; init; } = new Dictionary<string, string>();

    /// <summary>
    /// Partitions the target has no counterpart of, as it holds what they say in what references
    /// them: by the type of their primary instance. A closure leaves them out.
    /// </summary>
    public IReadOnlySet<string> HeldByReferrers { get; init; } = new HashSet<string>();

    /// <summary>Enum values the target names differently: by enum type and source value, the target's value.</summary>
    public IReadOnlyDictionary<(string Enum, string Value), string> EnumValues { get; init; } = new Dictionary<(string, string), string>();

    /// <summary>
    /// Structs where the target keeps one of their fields in their place: by struct type, that
    /// field. The other fields are dropped.
    /// </summary>
    public IReadOnlyDictionary<string, string> Unwrap { get; init; } = new Dictionary<string, string>();

    /// <summary>
    /// Resource references, by type and field, that the target has no field for because it finds
    /// the resource by the partition's name, which the source's resource has.
    /// </summary>
    public IReadOnlySet<string> NamedResources { get; init; } = new HashSet<string>();

    /// <summary>
    /// Lists of references, by type and field, whose entries line up with another list's: a
    /// reference the target cannot resolve is left a null in its place rather than left out.
    /// </summary>
    public IReadOnlySet<string> PositionalLists { get; init; } = new HashSet<string>();

    /// <summary>
    /// Instances of the source the target has its own of, which game logic compares against its
    /// own: by partition and instance in the source, the target's partition and instance.
    /// </summary>
    public IReadOnlyDictionary<(GUID Partition, GUID Instance), (GUID Partition, GUID Instance)> EquivalentReferences { get; init; } =
        new Dictionary<(GUID, GUID), (GUID, GUID)>();

    /// <summary>
    /// Keywords of the assets a source material's grid row references, and the target material each
    /// names, for a source that ships no material names: see <see cref="MaterialMapping"/>.
    /// </summary>
    public IReadOnlyList<(string Keyword, string Material)> MaterialKeywords { get; init; } = [];

    /// <summary>
    /// What a source sub-world's network registry is named after the sub-world, for a source that
    /// keeps its registries apart from its sub-worlds; none for one that keeps them inside.
    /// </summary>
    public string? NetworkRegistrySuffix { get; init; }
}

/// <summary>
/// Where a target field's value comes from: a path of source fields separated by dots (empty for the
/// source instance itself), a reference on the way followed to its instance in the partition, and
/// what the value at its end becomes.
/// </summary>
public sealed record FieldSource(string Path, Func<object, object>? Map = null)
{
    /// <summary>
    /// A source whose value the mapping makes as the target game's objects, with its factory: for a
    /// struct the target has and the source may not.
    /// </summary>
    public FieldSource(string p_Path, Func<object, ITypeFactory, object> p_Make) : this(p_Path) => Make = p_Make;

    /// <summary>What the value at the path's end becomes, made with the target game's factory; see <see cref="Map"/>.</summary>
    public Func<object, ITypeFactory, object>? Make { get; }

    /// <summary>Other source fields the mapping reads, which are therefore not dropped.</summary>
    public IReadOnlyList<string> Reads { get; init; } = [];
}

/// <summary>An engine's rules for converting its partitions to other engines.</summary>
public interface IConversionRules : IEngineInterface
{
    /// <summary>The rules for converting to <paramref name="p_Target"/>, or none.</summary>
    ConversionRules? For(EngineType p_Target);
}
