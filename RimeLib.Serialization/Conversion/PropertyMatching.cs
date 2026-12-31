using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Conversion;

/// <summary>
/// Finds which physics properties of two games' global material lists are the same. Nothing names them, and each game
/// numbers them anew. The weapons' are told by the projectiles both games have. Lists were edited, never sorted, so what
/// they share is in the same order in both, which settles where a projectile was given another property and what lies
/// between two weapons. The rest, what objects take damage by, is compared by what the weapons do to it.
/// </summary>
public static class PropertyMatching
{
    /// <summary>The field of a projectile or explosion that says what it does damage as.</summary>
    private const string c_Field = "MaterialPair";

    /// <summary>The folders with projectiles and explosions, in whichever part of a game they are.</summary>
    private static readonly string[] s_WeaponFolders = ["weapons/", "gadgets/", "weapondata/"];

    /// <summary>Below this difference (<see cref="Difference"/>) two properties are the same, balanced a little differently.</summary>
    private const double c_Same = 0.35;

    /// <summary>All material grids of a game. A level's has rows only for what is in it.</summary>
    public static IReadOnlyList<DatabasePartitionBase> Grids(GameContent p_Game) => p_Game.Names
        .Where(p_N => p_N.Contains("materialgrid", StringComparison.OrdinalIgnoreCase)).Order(StringComparer.OrdinalIgnoreCase)
        .AsParallel().AsOrdered().Select(p_Game.Read).OfType<DatabasePartitionBase>().Where(p_G => p_G.PrimaryInstance.GetType().Name == "MaterialGridData").ToList();

    /// <param name="p_SourceGrid">The grid of the level that is converted, whose rows are all that need a counterpart.</param>
    public static PropertyRules Between(IMaterialGridRules p_Source, GameContent p_SourceGame, DatabasePartitionBase p_SourceGrid, IMaterialGridRules p_Target, GameContent p_TargetGame,
        IReadOnlyList<DatabasePartitionBase> p_TargetGrids)
    {
        var s_Grids = p_TargetGrids.Select(p_Grid => (Grid: p_Grid, Rows: p_Target.GetMaterials(p_Grid).ToHashSet())).ToList();
        var s_TargetRows = s_Grids.SelectMany(p_G => p_G.Rows).ToHashSet();
        var s_SourceRows = p_Source.GetMaterials(p_SourceGrid).ToHashSet();

        var s_Votes = Votes(p_Source, p_SourceGame, p_Target, p_TargetGame);
        var s_Weapons = Match(s_Votes).Where(p_M => s_TargetRows.Contains(p_M.Key) && s_SourceRows.Contains(p_M.Value)).ToDictionary();

        // What the source's weapons do to a property, and the target's do to one of its own.
        var s_Givers = s_Weapons.OrderBy(p_W => p_W.Key).ToList();
        PropertyRelation? TargetRelation(uint p_Giver, uint p_Taker) => s_Grids.FirstOrDefault(p_G => p_G.Rows.Contains(p_Giver) && p_G.Rows.Contains(p_Taker)) is { Grid: { } s_Grid }
            ? p_Target.GetRelation(s_Grid, p_Giver, p_Taker) : null;
        var s_TargetTakes = s_TargetRows.Order().AsParallel().AsOrdered()
            .Select(p_T => (Property: p_T, Takes: s_Givers.Select(p_G => TargetRelation(p_G.Key, p_T)).ToList())).ToList();

        var s_Same = new Dictionary<uint, uint>();
        var s_Carried = new Dictionary<uint, (uint, uint)>();
        // The packed values of every engine have a byte for each index, and grids map no more than their own list.
        var s_Free = new Queue<uint>(Enumerable.Range(1, (int)s_TargetRows.DefaultIfEmpty().Max()).Select(p_I => (uint)p_I).Except(s_TargetRows));
        // Either may have several for one of the other, so each side is asked for its own.
        var s_InTarget = Match(s_Votes.ToDictionary(p_V => (p_V.Key.Source, p_V.Key.Target), p_V => p_V.Value))
            .Where(p_M => s_SourceRows.Contains(p_M.Key) && s_TargetRows.Contains(p_M.Value)).ToDictionary();
        // What the projectiles tell needs no comparing: a bullet stays that bullet.
        foreach (var (s_Property, s_There) in s_InTarget)
            s_Same[s_Property] = s_There;
        foreach (var s_Property in Unnamed(p_SourceGrid).Where(p_P => s_SourceRows.Contains(p_P) && !s_InTarget.ContainsKey(p_P)).Order())
        {
            var s_Takes = s_Givers.Select(p_G => (PropertyRelation?)p_Source.GetRelation(p_SourceGrid, p_G.Value, s_Property)).ToList();
            if (s_Takes.All(p_T => p_T?.Damage == null))
                continue;

            var s_Nearest = s_TargetTakes.Select(p_T => (p_T.Property, Difference: Difference(s_Takes, p_T.Takes)))
                .OrderBy(p_T => p_T.Difference).ThenBy(p_T => p_T.Property)
                .FirstOrDefault((Property: 0u, Difference: double.MaxValue));
            if (s_Nearest.Difference == double.MaxValue)
                continue;
            if (s_Nearest.Difference < c_Same || !s_Free.TryDequeue(out var s_Index))
                s_Same[s_Property] = s_Nearest.Property;
            else
                s_Carried[s_Property] = (s_Index, s_Nearest.Property);
        }

        return new PropertyRules { Same = s_Same, Carried = s_Carried, Weapons = s_Weapons };
    }

    /// <summary>
    /// The target's property each of the source's is, from how often a projectile of both games has them: the longest
    /// chain in the same order in both lists, what most projectiles say where that has none, and the properties between two
    /// links of the chain that are equally far apart in both. By the target's, the source's; with the two swapped, the other way round.
    /// </summary>
    public static IReadOnlyDictionary<uint, uint> Match(IReadOnlyDictionary<(uint Target, uint Source), int> p_Votes)
    {
        var s_Pairs = p_Votes.OrderBy(p_V => p_V.Key.Target).ThenBy(p_V => p_V.Key.Source).ToList();
        // By its links first and by votes among as long ones: a new property for most rifles is still only one link.
        var s_Best = new ((int Links, int Votes) Weight, int Before)[s_Pairs.Count];
        for (var i = 0; i < s_Pairs.Count; ++i)
        {
            s_Best[i] = ((1, s_Pairs[i].Value), -1);
            for (var j = 0; j < i; ++j)
            {
                var s_Longer = (s_Best[j].Weight.Links + 1, s_Best[j].Weight.Votes + s_Pairs[i].Value);
                if (s_Pairs[j].Key.Target < s_Pairs[i].Key.Target && s_Pairs[j].Key.Source < s_Pairs[i].Key.Source && s_Longer.CompareTo(s_Best[i].Weight) > 0)
                    s_Best[i] = (s_Longer, j);
            }
        }

        var s_Chain = new List<(uint Target, uint Source)>();
        for (var i = s_Best.Length == 0 ? -1 : Enumerable.Range(0, s_Best.Length).MaxBy(p_I => s_Best[p_I].Weight); i >= 0; i = s_Best[i].Before)
            s_Chain.Insert(0, s_Pairs[i].Key);

        var s_Result = s_Chain.ToDictionary(p_C => p_C.Target, p_C => p_C.Source);
        foreach (var s_Other in s_Pairs.GroupBy(p_P => p_P.Key.Target))
            s_Result.TryAdd(s_Other.Key, s_Other.MaxBy(p_P => p_P.Value).Key.Source);
        foreach (var (s_From, s_To) in s_Chain.Zip(s_Chain.Skip(1)).Where(p_L => p_L.Second.Target - p_L.First.Target == p_L.Second.Source - p_L.First.Source))
            for (var i = 1u; i < s_To.Target - s_From.Target; ++i)
                s_Result.TryAdd(s_From.Target + i, s_From.Source + i);
        return s_Result;
    }

    /// <summary>How often a projectile of both games, by its partition's short name and its type, has a property of the target and one of the source.</summary>
    private static Dictionary<(uint Target, uint Source), int> Votes(IMaterialGridRules p_Source, GameContent p_SourceGame, IMaterialGridRules p_Target, GameContent p_TargetGame)
    {
        var s_Sources = Weapons(p_SourceGame);
        var s_Targets = Weapons(p_TargetGame);
        var s_Shared = s_Sources.Select(p_S => p_S.Key).Where(s_Targets.Contains).ToHashSet();
        var s_InSource = Properties(p_Source, p_SourceGame, s_Sources, s_Shared);
        var s_InTarget = Properties(p_Target, p_TargetGame, s_Targets, s_Shared);

        return s_InTarget.SelectMany(p_T => s_InSource[p_T.Key].SelectMany(p_S => p_S.Distinct()).Distinct()
                .SelectMany(p_S => p_T.SelectMany(p_P => p_P.Distinct()).Distinct().Select(p_P => (p_P, p_S))))
            .GroupBy(p_V => p_V).ToDictionary(p_G => p_G.Key, p_G => p_G.Count());
    }

    private static ILookup<string, string> Weapons(GameContent p_Game) => p_Game.Names
        .Where(p_N => s_WeaponFolders.Any(p_F => p_N.Contains(p_F, StringComparison.OrdinalIgnoreCase)))
        .ToLookup(p_N => p_N[(p_N.LastIndexOf('/') + 1)..].ToLowerInvariant());

    private static ILookup<(string Name, string Type), IReadOnlyList<uint>> Properties(IMaterialGridRules p_Rules, GameContent p_Game, ILookup<string, string> p_Weapons, IReadOnlySet<string> p_Names)
    {
        // A pair is an instance of the one container of them in some engines.
        var s_Held = new ConcurrentDictionary<GUID, Lazy<Dictionary<DataContainerId, DataContainerBase>?>>();
        DataContainerBase? Resolve(CtrRefBase p_Ref) => s_Held.GetOrAdd(p_Ref.PartitionGuid, p_Guid => new(() => p_Game.ReadById(p_Guid)?.Instances
            .GroupBy(p_I => p_I.InstanceId).ToDictionary(p_G => p_G.Key, p_G => p_G.First()))).Value?.GetValueOrDefault(p_Ref.InstanceId);

        IEnumerable<((string, string), uint)> Of(string p_ShortName, DatabasePartitionBase p_Partition)
        {
            foreach (var s_Instance in p_Partition.Instances)
                if (s_Instance.GetType().GetProperty(c_Field)?.GetValue(s_Instance) is { } s_Pair
                    && p_Rules.TryGetPackedMaterial(s_Pair, Resolve, out var s_Packed) && p_Rules.TryUnpack(s_Packed, p_Game.Read, out _, out var s_Property))
                    yield return ((p_ShortName, s_Instance.GetType().Name), s_Property);
        }

        return p_Names.Order(StringComparer.Ordinal).SelectMany(p_N => p_Weapons[p_N].Select(p_Full => (Short: p_N, Full: p_Full)))
            .AsParallel().AsOrdered()
            .SelectMany(p_N => p_Game.Read(p_N.Full) is { } s_Partition ? Of(p_N.Short, s_Partition).ToList() : [])
            .GroupBy(p_P => p_P.Item1, p_P => p_P.Item2)
            .ToLookup(p_G => p_G.Key, p_G => (IReadOnlyList<uint>)p_G.ToList());
    }

    /// <summary>The global materials of a grid whose rows relate damage only, and so are properties and no surfaces.</summary>
    private static IEnumerable<uint> Unnamed(DatabasePartitionBase p_Grid) =>
        MaterialMapping.RowAssets(p_Grid, _ => "", []).Where(p_R => p_R.Value.Count == 0).Select(p_R => p_R.Key);

    /// <summary>How differently the same weapons damage two properties, from 0 (alike) on; none where nothing can be compared.</summary>
    private static double Difference(IReadOnlyList<PropertyRelation?> p_One, IReadOnlyList<PropertyRelation?> p_Other)
    {
        var s_Compared = p_One.Zip(p_Other).Where(p_P => p_P.First != null && p_P.Second != null).ToList();
        return s_Compared.Count == 0 ? double.MaxValue : s_Compared.Average(p_P => Difference(p_P.First!.Value.Damage, p_P.Second!.Value.Damage));
    }

    private static double Difference(DamageRelation? p_One, DamageRelation? p_Other)
    {
        if (p_One is not { } s_One || p_Other is not { } s_Other)
            return p_One == null && p_Other == null ? 0 : 3;

        static double Part(float p_A, float p_B) => p_A == p_B ? 0 : System.Math.Min(1, System.Math.Abs(p_A - p_B) / System.Math.Max(System.Math.Abs(p_A), System.Math.Abs(p_B)));
        return Part(s_One.CollisionMultiplier, s_Other.CollisionMultiplier) + Part(s_One.CollisionThreshold, s_Other.CollisionThreshold)
            + Part(s_One.ProtectionMultiplier, s_Other.ProtectionMultiplier) + Part(s_One.PenetrationMultiplier, s_Other.PenetrationMultiplier)
            + Part(s_One.ProtectionThreshold, s_Other.ProtectionThreshold) + Part(s_One.ExplosionCoverModifier, s_Other.ExplosionCoverModifier);
    }
}
