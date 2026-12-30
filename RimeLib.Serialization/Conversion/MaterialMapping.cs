using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Conversion;

/// <summary>
/// One engine's global materials as another's, by name. Where the source ships no names, a
/// material is named by the assets its grid row references, its impact effects, sounds and decals
/// (fx_impact_s_concrete), whose keywords pick the target material of that name; a material none
/// of them names becomes the target's default.
/// </summary>
public sealed class MaterialMapping
{
    /// <summary>Asset names that say nothing of the surface: what every material shares.</summary>
    private static readonly string[] s_Generic = ["tomahawk", "railgun"];

    private readonly IMaterialGridRules m_Source;
    private readonly Func<string, DatabasePartitionBase?> m_SourceParse;
    private readonly IMaterialGridRules m_Target;
    private readonly Func<string, DatabasePartitionBase?> m_TargetParse;
    private readonly IReadOnlyList<(string Keyword, string Material)> m_Keywords;
    private readonly PropertyRules m_Properties;
    private readonly DatabasePartitionBase m_SourceGrid;
    private readonly Dictionary<uint, List<string>> m_RowAssets;
    /// <summary>What a material plays the same of, for its share of the best one's, to be as likely the counterpart.</summary>
    private const double c_Near = 0.75;

    private readonly Dictionary<string, uint> m_TargetByName = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>The target's material for one of the source's by what both play, where the target names none.</summary>
    private readonly Dictionary<uint, uint> m_Alike = new();

    private readonly Dictionary<uint, uint> m_Materials = new();
    private readonly SortedSet<uint> m_Carried = [];
    private readonly SortedSet<uint> m_Same = [];
    private readonly object m_Lock = new();

    /// <summary>Each source material mapped so far, and the target material it became.</summary>
    public IReadOnlyDictionary<uint, uint> Materials => m_Materials;

    /// <summary>Source materials no keyword named, which became the target's default.</summary>
    public HashSet<uint> Unnamed { get; } = new();

    /// <summary>The target material every unnamed source material becomes.</summary>
    public uint DefaultMaterial { get; }

    public MaterialMapping(IMaterialGridRules p_Source, Func<string, DatabasePartitionBase?> p_SourceParse, DatabasePartitionBase p_SourceGrid,
        Func<GUID, string?> p_SourceName, IMaterialGridRules p_Target, Func<string, DatabasePartitionBase?> p_TargetParse,
        IReadOnlyList<(string Keyword, string Material)> p_Keywords, PropertyRules? p_Properties = null,
        IReadOnlyList<DatabasePartitionBase>? p_TargetGrids = null, Func<GUID, string?>? p_TargetName = null)
    {
        (m_Properties, m_SourceGrid) = (p_Properties ?? new PropertyRules(), p_SourceGrid);
        (m_Source, m_SourceParse, m_Target, m_TargetParse, m_Keywords) = (p_Source, p_SourceParse, p_Target, p_TargetParse, p_Keywords);
        m_RowAssets = RowAssets(p_SourceGrid, p_SourceName, s_Generic);

        for (uint i = 0; m_Target.GetMaterialName(i, m_TargetParse) is { } s_Name; ++i)
            m_TargetByName.TryAdd(s_Name, i);
        DefaultMaterial = m_TargetByName.GetValueOrDefault("Default");
        if (m_TargetByName.Count > 0 || p_TargetGrids == null || p_TargetName == null)
            return;

        DefaultMaterial = p_TargetGrids.Select(p_G => p_G.PrimaryInstance).FirstOrDefault() is { } s_Any ? Convert.ToUInt32(s_Any.GetType().GetProperty("DefaultMaterialIndex")!.GetValue(s_Any)) : 0;
        var s_TargetAssets = p_TargetGrids.AsParallel().AsOrdered().Select(p_G => RowAssets(p_G, p_TargetName, s_Generic)).AsSequential().SelectMany(p_R => p_R)
            .Where(p_R => p_R.Value.Count > 0).GroupBy(p_R => p_R.Key, p_R => p_R.Value)
            .ToDictionary(p_G => p_G.Key, p_G => p_G.SelectMany(p_A => p_A).ToHashSet(StringComparer.OrdinalIgnoreCase));
        m_Alike = Alike(m_RowAssets, s_TargetAssets);
        if (p_SourceGrid.PrimaryInstance is { } s_Source)
            m_Alike[Convert.ToUInt32(s_Source.GetType().GetProperty("DefaultMaterialIndex")!.GetValue(s_Source))] = DefaultMaterial;
    }

    /// <summary>
    /// The target's material for each of the source's by what their rows play: the one with the most of the same effects,
    /// sounds and decals, for its share of all that either plays. Many of a kind, all metals, play nearly the same; of those
    /// it is the one in the same order in both games' lists.
    /// </summary>
    public static Dictionary<uint, uint> Alike(IReadOnlyDictionary<uint, List<string>> p_Source, IReadOnlyDictionary<uint, HashSet<string>> p_Target)
    {
        var s_Votes = new Dictionary<(uint, uint), int>();
        foreach (var (s_Material, s_Assets) in p_Source)
        {
            var s_Own = s_Assets.ToHashSet(StringComparer.OrdinalIgnoreCase);
            var s_Shares = p_Target.Select(p_T => (p_T.Key, Shared: p_T.Value.Count(s_Own.Contains), All: p_T.Value.Count)).Where(p_T => p_T.Shared > 0)
                .Select(p_T => (Material: p_T.Key, Share: (double)p_T.Shared / (p_T.All + s_Own.Count - p_T.Shared))).ToList();
            foreach (var s_Near in s_Shares.Where(p_S => p_S.Share >= c_Near * s_Shares.Max(p_O => p_O.Share)))
                s_Votes[(s_Material, s_Near.Material)] = (int)(1000 * s_Near.Share) + 1;
        }

        return PropertyMatching.Match(s_Votes).Where(p_M => p_Source.TryGetValue(p_M.Key, out var s_Row) && s_Row.Count > 0 && p_Target.ContainsKey(p_M.Value)).ToDictionary();
    }

    /// <summary>The target's default material with itself, packed, for a value that maps to nothing.</summary>
    public uint DefaultPacked => m_Target.TryPack(DefaultMaterial, DefaultMaterial, m_TargetParse, out var s_Packed, out _) ? s_Packed : 0;

    /// <summary>The target material a source material becomes.</summary>
    public uint Material(uint p_Source)
    {
        if (m_Materials.TryGetValue(p_Source, out var s_Known))
            return s_Known;

        // A source that names its materials maps by name; one that does not, by its row's assets, as does one whose target has no names.
        uint? s_Target = m_Source.GetMaterialName(p_Source, m_SourceParse) is { } s_Name && m_TargetByName.TryGetValue(s_Name, out var s_Named)
            ? s_Named
            : Keyword(p_Source) is { } s_Material && m_TargetByName.TryGetValue(s_Material, out var s_ByKeyword) ? s_ByKeyword : m_Alike.TryGetValue(p_Source, out var s_Alike) ? s_Alike : null;
        if (s_Target == null)
            Unnamed.Add(p_Source);

        return m_Materials[p_Source] = s_Target ?? DefaultMaterial;
    }

    /// <summary>
    /// A source packed material value as the target's: its material and property each mapped, as
    /// the pair the target has, or the material with itself where it has not that pair. A property
    /// that says what damages it (its row relates damage only, which names no asset) becomes the one
    /// the rules give for it, and the material's own where they give none. Resources converted side by side share the mapping.
    /// </summary>
    public bool TryMap(uint p_Packed, out uint p_TargetPacked, out object p_TargetValue)
    {
        lock (m_Lock)
            return Map(p_Packed, out p_TargetPacked, out p_TargetValue);
    }

    private bool Map(uint p_Packed, out uint p_TargetPacked, out object p_TargetValue)
    {
        (p_TargetPacked, p_TargetValue) = (0, null!);
        if (!m_Source.TryUnpack(p_Packed, m_SourceParse, out var s_Material, out var s_Property))
            return false;

        var s_TargetMaterial = Material(s_Material);
        if (m_Properties.Carried.TryGetValue(s_Property, out var s_Carried))
        {
            m_Carried.Add(s_Property);
            // Its own index holds what it takes; without the pair it would take what the surface does.
            return m_Target.TryPack(s_TargetMaterial, s_Carried.Target, m_TargetParse, out p_TargetPacked, out p_TargetValue)
                ? true : throw new InvalidOperationException($"The target has no pair of material {s_TargetMaterial} and property {s_Carried.Target}.");
        }

        if (m_Properties.Same.TryGetValue(s_Property, out var s_TargetProperty))
            m_Same.Add(s_TargetProperty);
        else
        {
            s_TargetProperty = Material(s_Property);
            if (Unnamed.Contains(s_Property))
                s_TargetProperty = s_TargetMaterial;
        }

        return m_Target.TryPack(s_TargetMaterial, s_TargetProperty, m_TargetParse, out p_TargetPacked, out p_TargetValue)
            || m_Target.TryPack(s_TargetMaterial, s_TargetMaterial, m_TargetParse, out p_TargetPacked, out p_TargetValue);
    }

    /// <summary>The materials of the target a grid needs rows for before <see cref="CarryProperties"/>, beside those mapped to.</summary>
    public IEnumerable<uint> PropertyMaterials =>
        m_Same.Concat(Carried.Select(p_C => p_C.Value.Like)).Concat(m_Carried.Count == 0 ? [] : m_Properties.Weapons.Keys);

    /// <summary>The properties the target has none of that something converted has.</summary>
    private IEnumerable<KeyValuePair<uint, (uint Target, uint Like)>> Carried => m_Carried.Select(p_C => KeyValuePair.Create(p_C, m_Properties.Carried[p_C]));

    /// <summary>
    /// Gives a grid of the target rows for the properties the target has none of, with what the source's
    /// grid relates them: to the weapons both have, to the properties both have and to each other.
    /// Returns how many relations the source's grid gave.
    /// </summary>
    public int CarryProperties(DatabasePartitionBase p_TargetGrid)
    {
        foreach (var (s_Target, s_Like) in Carried.Select(p_C => p_C.Value))
            m_Target.AddMaterial(p_TargetGrid, s_Target, s_Like);

        var s_Rows = m_Target.GetMaterials(p_TargetGrid).ToHashSet();
        var s_SourceRows = m_Source.GetMaterials(m_SourceGrid).ToHashSet();
        var s_Others = m_Properties.Weapons.Select(p_W => (Target: p_W.Key, Source: p_W.Value))
            .Concat(m_Properties.Same.Select(p_S => (Target: p_S.Value, Source: p_S.Key)))
            .Concat(Carried.Select(p_C => (p_C.Value.Target, Source: p_C.Key)))
            .Where(p_O => s_Rows.Contains(p_O.Target) && s_SourceRows.Contains(p_O.Source)).ToList();

        var s_Related = 0;
        foreach (var (s_Source, (s_Target, _)) in Carried.Where(p_C => s_SourceRows.Contains(p_C.Key)))
        {
            foreach (var s_Other in s_Others)
            {
                m_Target.SetRelation(p_TargetGrid, s_Other.Target, s_Target, m_Source.GetRelation(m_SourceGrid, s_Other.Source, s_Source));
                m_Target.SetRelation(p_TargetGrid, s_Target, s_Other.Target, m_Source.GetRelation(m_SourceGrid, s_Source, s_Other.Source));
                s_Related += 2;
            }
        }

        return s_Related;
    }

    /// <summary>The target material named by the keyword the material's row assets name most, earlier keywords first among equals.</summary>
    private string? Keyword(uint p_Material)
    {
        if (!m_RowAssets.TryGetValue(p_Material, out var s_Assets))
            return null;

        var s_Best = m_Keywords
            .Select((p_K, p_Order) => (p_K.Material, p_Order, Count: s_Assets.Count(p_A => Names(p_A, p_K.Keyword))))
            .Where(p_K => p_K.Count > 0)
            .OrderByDescending(p_K => p_K.Count).ThenBy(p_K => p_K.p_Order)
            .FirstOrDefault();
        return s_Best.Count > 0 ? s_Best.Material : null;
    }

    /// <summary>
    /// Whether an asset name names the keyword: a word of it (fx_impact_s_concrete) starts with it,
    /// or holds it where the keyword is long enough not to be part of another word (metalsteampipe).
    /// </summary>
    private static bool Names(string p_Asset, string p_Keyword) =>
        p_Asset.Split('_', '-', '.', ' ').Any(p_Word => p_Word.StartsWith(p_Keyword, StringComparison.OrdinalIgnoreCase)
            || p_Keyword.Length >= 6 && p_Word.Contains(p_Keyword, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// By global material, the names of the partitions its grid row's relations and properties
    /// reference: InteractionGrid and MaterialProperties at the row MaterialIndexMap gives it.
    /// </summary>
    internal static Dictionary<uint, List<string>> RowAssets(DatabasePartitionBase p_Grid, Func<GUID, string?> p_Name, IReadOnlyList<string> p_Generic)
    {
        var s_Instances = p_Grid.Instances.GroupBy(p_I => p_I.InstanceId).ToDictionary(p_G => p_G.Key, p_G => p_G.First());
        var s_Primary = p_Grid.PrimaryInstance;
        object? Field(object p_Object, string p_Name) => p_Object.GetType().GetProperty(p_Name)?.GetValue(p_Object);

        var s_Map = (Field(s_Primary, "MaterialIndexMap") as IEnumerable)?.Cast<object>().Select(Convert.ToInt64).ToList() ?? [];
        var s_Grid = (Field(s_Primary, "InteractionGrid") as IEnumerable)?.Cast<object>().ToList() ?? [];
        var s_Properties = (Field(s_Primary, "MaterialProperties") as IEnumerable)?.Cast<object>().ToList() ?? [];

        // Every relation and property entry holds two lists of references into the grid's partition.
        IEnumerable<CtrRefBase> Relations(object? p_Entry) => p_Entry == null
            ? []
            : new[] { "PhysicsMaterialProperties", "PhysicsPropertyProperties" }
                .SelectMany(p_F => (Field(p_Entry, p_F) as IEnumerable)?.OfType<CtrRefBase>() ?? []);

        var s_Rows = new Dictionary<uint, List<string>>();
        for (var s_Material = 0; s_Material < s_Map.Count; ++s_Material)
        {
            var s_Row = (int)s_Map[s_Material];
            if (s_Row >= s_Grid.Count)
                continue;

            var s_Entries = ((Field(s_Grid[s_Row], "Items") as IEnumerable)?.Cast<object>() ?? []).Append(s_Row < s_Properties.Count ? s_Properties[s_Row] : null);
            var s_Names = new List<string>();
            foreach (var s_Ref in s_Entries.SelectMany(Relations))
            {
                if (s_Ref.PartitionGuid != p_Grid.PartitionGuid || !s_Instances.TryGetValue(s_Ref.InstanceId, out var s_Relation))
                    continue;
                foreach (var s_Other in References(s_Relation).Where(p_R => p_R.PartitionGuid != p_Grid.PartitionGuid))
                {
                    if (p_Name(s_Other.PartitionGuid) is { } s_Name && !p_Generic.Any(p_G => s_Name.Contains(p_G, StringComparison.OrdinalIgnoreCase)))
                        s_Names.Add(s_Name[(s_Name.LastIndexOf('/') + 1)..]);
                }
            }

            s_Rows[(uint)s_Material] = s_Names;
        }

        return s_Rows;
    }

    /// <summary>Every reference an instance holds, in its fields, lists and structs.</summary>
    private static IEnumerable<CtrRefBase> References(object p_Value, int p_Depth = 0)
    {
        if (p_Depth > 4)
            yield break;

        foreach (var s_Property in p_Value.GetType().GetProperties().Where(p_P => p_P.GetIndexParameters().Length == 0 && p_P.DeclaringType != typeof(DataContainerBase)))
        {
            var s_Field = s_Property.GetValue(p_Value);
            switch (s_Field)
            {
                case CtrRefBase s_Ref when !s_Ref.IsNull():
                    yield return s_Ref;
                    break;
                case IEnumerable s_List and not string:
                    foreach (var s_Item in s_List)
                    {
                        if (s_Item is CtrRefBase s_ItemRef && !s_ItemRef.IsNull())
                            yield return s_ItemRef;
                        else if (s_Item is EbxSerializable s_Struct)
                            foreach (var s_Inner in References(s_Struct, p_Depth + 1))
                                yield return s_Inner;
                    }
                    break;
                case EbxSerializable s_Struct and not DataContainerBase:
                    foreach (var s_Inner in References(s_Struct, p_Depth + 1))
                        yield return s_Inner;
                    break;
            }
        }
    }
}
