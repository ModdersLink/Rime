using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Conversion;

/// <summary>
/// Finds the instances both games have their own of, such as the buses of the sound system, by comparing the partitions
/// that hold them. Games keep those under the same short name but not always in the same folder or with the same ids.
/// </summary>
public static class SharedInstances
{
    /// <summary>
    /// The short names of the partitions whose instances the engine or game logic compares against its own: the buses of the
    /// one master patch sounds play on, the mix groups, scopes and parameters of the one mixer and audio system that is
    /// loaded, and what includes a sub-world by game mode.
    /// </summary>
    private static readonly HashSet<string> s_Partitions =
        ["audiosystem", "mixersystem", "master", "areatype_mixer", "ambienttype_mixer", "gamesound", "levellayerinclusion"];

    /// <summary>What names an instance, by the types that have it.</summary>
    private static readonly string[] s_NameFields = ["Name", "BusName", "NameHash"];

    /// <summary>
    /// By partition and instance of the source, the target's. An instance is matched by its type and name, then by its id.
    /// A mix group the target has none of is matched by the closest group above it that it has, a scope by the one named most
    /// alike; anything else is left out, and so is one whose name several in the target have.
    /// </summary>
    public static IReadOnlyDictionary<(GUID Partition, GUID Instance), (GUID Partition, GUID Instance)> Between(GameContent p_Source, GameContent p_Target)
    {
        var s_Result = new Dictionary<(GUID, GUID), (GUID, GUID)>();
        var s_Sources = Find(p_Source);
        var s_Targets = Find(p_Target);
        foreach (var s_Source in s_Sources.SelectMany(p_S => p_S))
        {
            var s_Type = s_Source.PrimaryInstance.GetType().Name;
            if (s_Targets[ShortName(s_Source.Name)].Where(p_T => p_T.PrimaryInstance.GetType().Name == s_Type)
                    .MaxBy(p_T => SharedFolders(p_T.Name, s_Source.Name)) is { } s_Target)
                Match(s_Source, s_Target, s_Result);
        }

        return s_Result;
    }

    private static void Match(DatabasePartitionBase p_Source, DatabasePartitionBase p_Target, Dictionary<(GUID, GUID), (GUID, GUID)> p_Result)
    {
        var s_Ids = p_Target.Instances.Select(p_I => (Type: p_I.GetType().Name, Id: Id(p_Target, p_I))).ToHashSet();
        var s_ByName = p_Target.Instances.Where(p_I => NameOf(p_I) != null).ToLookup(p_I => (p_I.GetType().Name, NameOf(p_I)!), p_I => Id(p_Target, p_I));

        var s_Groups = p_Source.Instances.Where(p_I => p_I.GetType().Name == "MixGroup").ToLookup(p_I => Index(p_I, "GroupIndex"));
        var s_Scopes = p_Target.Instances.Where(p_I => p_I.GetType().Name == "SoundScopeData").Select(p_I => (Words: Words(NameOf(p_I)), Id: Id(p_Target, p_I))).ToList();

        GUID? Same(DataContainerBase p_Instance)
        {
            var (s_Type, s_Id) = (p_Instance.GetType().Name, Id(p_Source, p_Instance));
            if (ReferenceEquals(p_Instance, p_Source.PrimaryInstance))
                return Id(p_Target, p_Target.PrimaryInstance);
            if (NameOf(p_Instance) is { } s_Name && s_ByName[(s_Type, s_Name)].ToList() is [var s_Named])
                return s_Named;
            return s_Ids.Contains((s_Type, s_Id)) ? s_Id : null;
        }

        GUID? Above(DataContainerBase p_Group)
        {
            var s_Seen = new HashSet<DataContainerBase>(ReferenceEqualityComparer.Instance);
            for (var s_Group = p_Group; s_Group != null && s_Seen.Add(s_Group); s_Group = s_Groups[Index(s_Group, "ParentGroupIndex")].FirstOrDefault())
            {
                if (Same(s_Group) is { } s_Found)
                    return s_Found;
            }
            return null;
        }

        foreach (var s_Instance in p_Source.Instances)
        {
            var s_Found = s_Instance.GetType().Name switch
            {
                "MixGroup" => Above(s_Instance),
                "SoundScopeData" => Same(s_Instance) ?? Alike(Words(NameOf(s_Instance)), s_Scopes),
                _ => Same(s_Instance),
            };
            if (s_Found is { } s_Target)
                p_Result[(p_Source.PartitionGuid, Id(p_Source, s_Instance))] = (p_Target.PartitionGuid, s_Target);
        }
    }

    /// <summary>
    /// The scope named most like one: a more general one, whose words it has all of, or else one of the same kind, which is
    /// what a name starts with (the big fires for the medium ones). Null when there is neither.
    /// </summary>
    private static GUID? Alike(IReadOnlyList<string> p_Words, IReadOnlyList<(IReadOnlyList<string> Words, GUID Id)> p_Scopes) => p_Scopes
        .Where(p_S => p_S.Words.Count > 0 && p_Words.Count > 0 && (p_S.Words.All(p_Words.Contains) || p_S.Words[0] == p_Words[0]))
        .OrderByDescending(p_S => p_S.Words.All(p_Words.Contains)).ThenByDescending(p_S => p_S.Words.Count(p_Words.Contains))
        .ThenBy(p_S => p_S.Words.Count).ThenBy(p_S => string.Join(' ', p_S.Words), StringComparer.Ordinal)
        .Select(p_S => (GUID?)p_S.Id).FirstOrDefault();

    /// <summary>The words of a scope's name, singular, without the one all have.</summary>
    private static IReadOnlyList<string> Words(string? p_Name) => (p_Name ?? "").Split([' ', '_', ','], StringSplitOptions.RemoveEmptyEntries)
        .Select(p_W => p_W.ToLowerInvariant().TrimEnd('s')).Where(p_W => p_W.Length > 1 && p_W != "scope" && !p_W.All(char.IsDigit)).Distinct().ToList();

    private static long Index(DataContainerBase p_Group, string p_Field) => Convert.ToInt64(p_Group.GetType().GetProperty(p_Field)?.GetValue(p_Group) ?? -1);

    private static GUID Id(DatabasePartitionBase p_Partition, DataContainerBase p_Instance) => PartitionConversion.InstanceGuid(p_Partition.PartitionGuid, p_Instance.InstanceId);

    private static string? NameOf(DataContainerBase p_Instance) => s_NameFields
        .Select(p_F => p_Instance.GetType().GetProperty(p_F)?.GetValue(p_Instance)?.ToString()?.ToLowerInvariant())
        .FirstOrDefault(p_N => !string.IsNullOrEmpty(p_N));

    private static ILookup<string, DatabasePartitionBase> Find(GameContent p_Game) => p_Game.Names
        .Where(p_N => s_Partitions.Contains(ShortName(p_N)))
        .Order(StringComparer.OrdinalIgnoreCase).Select(p_Game.Read).OfType<DatabasePartitionBase>()
        .ToLookup(p_P => ShortName(p_P.Name));

    private static string ShortName(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..].ToLowerInvariant();

    /// <summary>How many folders two names share.</summary>
    private static int SharedFolders(string p_One, string p_Other) =>
        p_One.ToLowerInvariant().Split('/').Intersect(p_Other.ToLowerInvariant().Split('/')).Count();
}
