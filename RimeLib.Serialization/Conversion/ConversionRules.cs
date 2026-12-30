using RimeLib.Frostbite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Instances a partition needs in the target beside its own, given the partition and the source's
    /// others by GUID: what the source refers to with changes the target can only hold in a copy.
    /// </summary>
    public Func<DatabasePartitionBase, Func<GUID, DatabasePartitionBase?>, IEnumerable<DataContainerBase>>? Added { get; init; }

    /// <summary>
    /// A partition as the source would have it with objects the target has: what stands in for some only the source has,
    /// with its connections. It returns the partition itself where it has nothing to replace, and never changes it.
    /// </summary>
    public Func<DatabasePartitionBase, DatabasePartitionBase>? Replaced { get; init; }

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
    /// What becomes of the source's physics properties, whose rows relate damage only and so name no asset.
    /// </summary>
    public PropertyRules MaterialProperties { get; init; } = new();

    /// <summary>
    /// Objects the target has none of that put a value out from the start, by type: the value. A field a property
    /// connection sets from one takes it, as what the field itself says is never used in the source.
    /// </summary>
    public IReadOnlyDictionary<string, Func<object, object>> Outputs { get; init; } = new Dictionary<string, Func<object, object>>();

    /// <summary>
    /// What a source sub-world's network registry is named after the sub-world, for a source that
    /// keeps its registries apart from its sub-worlds; none for one that keeps them inside.
    /// </summary>
    public string? NetworkRegistrySuffix { get; init; }

    /// <summary>
    /// The rules of all parts together. Where two parts say something of the same thing, the later one's is taken;
    /// what <see cref="Added"/> and <see cref="Replaced"/> do is done one part after the other.
    /// </summary>
    public static ConversionRules Combine(params IReadOnlyList<ConversionRules> p_Parts)
    {
        IReadOnlyDictionary<TKey, TValue> Merged<TKey, TValue>(Func<ConversionRules, IReadOnlyDictionary<TKey, TValue>> p_Of) where TKey : notnull
        {
            var s_All = new Dictionary<TKey, TValue>();
            foreach (var (s_Key, s_Value) in p_Parts.SelectMany(p_Of))
                s_All[s_Key] = s_Value;
            return s_All;
        }

        IReadOnlySet<string> United(Func<ConversionRules, IReadOnlySet<string>> p_Of) => p_Parts.SelectMany(p_Of).ToHashSet();

        var s_Added = p_Parts.Select(p_P => p_P.Added).OfType<Func<DatabasePartitionBase, Func<GUID, DatabasePartitionBase?>, IEnumerable<DataContainerBase>>>().ToList();
        var s_Replaced = p_Parts.Select(p_P => p_P.Replaced).OfType<Func<DatabasePartitionBase, DatabasePartitionBase>>().ToList();
        return new ConversionRules
        {
            Types = Merged(p_P => p_P.Types),
            Fields = Merged(p_P => p_P.Fields),
            Primary = Merged(p_P => p_P.Primary),
            Added = s_Added.Count == 0 ? null : (p_Partition, p_Find) => s_Added.SelectMany(p_A => p_A(p_Partition, p_Find)),
            Replaced = s_Replaced.Count == 0 ? null : p_Partition => s_Replaced.Aggregate(p_Partition, (p_Result, p_R) => p_R(p_Result)),
            HeldByReferrers = United(p_P => p_P.HeldByReferrers),
            EnumValues = Merged(p_P => p_P.EnumValues),
            Unwrap = Merged(p_P => p_P.Unwrap),
            NamedResources = United(p_P => p_P.NamedResources),
            PositionalLists = United(p_P => p_P.PositionalLists),
            EquivalentReferences = Merged(p_P => p_P.EquivalentReferences),
            MaterialKeywords = p_Parts.SelectMany(p_P => p_P.MaterialKeywords).ToList(),
            MaterialProperties = new PropertyRules
            {
                Same = Merged(p_P => p_P.MaterialProperties.Same),
                Carried = Merged(p_P => p_P.MaterialProperties.Carried),
                Weapons = Merged(p_P => p_P.MaterialProperties.Weapons),
            },
            Outputs = Merged(p_P => p_P.Outputs),
            NetworkRegistrySuffix = p_Parts.Select(p_P => p_P.NetworkRegistrySuffix).LastOrDefault(p_S => p_S != null),
        };
    }
}

/// <summary>
/// The source's physics properties in the target, by global material index.
/// </summary>
public sealed class PropertyRules
{
    /// <summary>Properties the target has too, taking the same damage from the same weapons: the target's index.</summary>
    public IReadOnlyDictionary<uint, uint> Same { get; init; } = new Dictionary<uint, uint>();

    /// <summary>
    /// Properties the target has none of: the index no grid of the target uses that each gets, with the
    /// source's own relations, and the target's property it is like, for what the source does not have.
    /// </summary>
    public IReadOnlyDictionary<uint, (uint Target, uint Like)> Carried { get; init; } = new Dictionary<uint, (uint, uint)>();

    /// <summary>The properties of the target's weapons, and the source's property of the same weapon.</summary>
    public IReadOnlyDictionary<uint, uint> Weapons { get; init; } = new Dictionary<uint, uint>();
}

/// <summary>
/// Where a target field's value comes from: a path of source fields separated by dots (empty for the
/// source instance itself) and places in lists, a reference on the way followed to its instance in the
/// partition, and what the value at its end becomes.
/// </summary>
public sealed record FieldSource(string Path, Func<object, object>? Map = null)
{
    /// <summary>Other source fields the mapping reads, which are therefore not dropped.</summary>
    public IReadOnlyList<string> Reads { get; init; } = [];
}

/// <summary>An engine's rules for converting its partitions to other engines, which hold for every game of both.</summary>
public interface IConversionRules : IEngineInterface
{
    /// <summary>The rules for converting to <paramref name="p_Target"/>, or none.</summary>
    ConversionRules? For(EngineType p_Target);
}

/// <summary>
/// What converting one game's partitions to another game takes on top of their engines' rules: names, numbers and ids of
/// the games' own content. The engine it supports is the source game's.
/// </summary>
public interface IGameConversionRules : IEngineInterface
{
    /// <summary>The codename of the game the partitions are of.</summary>
    string Source { get; }

    /// <summary>The codename of the game they are converted to.</summary>
    string Target { get; }

    ConversionRules Rules { get; }
}
