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

    /// <summary>Instances not every game has, by the more general one that takes their place where there is none of the name.</summary>
    private static readonly Dictionary<string, string> s_General = new()
    {
        ["explosion_vehicles_scope"] = "explosion_scope",
        ["ambientspots"] = "ambients",
    };

    /// <summary>What names an instance, by the types that have it.</summary>
    private static readonly string[] s_NameFields = ["Name", "BusName", "NameHash"];

    /// <summary>
    /// By partition and instance of the source, the target's. An instance is matched by its type and name, then by its id;
    /// one the target has none of is left out, and so is one whose name several in the target have.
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

        foreach (var s_Instance in p_Source.Instances)
        {
            var (s_Type, s_Id) = (s_Instance.GetType().Name, Id(p_Source, s_Instance));
            GUID? s_Found = null;
            if (ReferenceEquals(s_Instance, p_Source.PrimaryInstance))
                s_Found = Id(p_Target, p_Target.PrimaryInstance);
            else if (NameOf(s_Instance) is { } s_Name)
            {
                var s_Named = s_ByName[(s_Type, s_Name)].ToList();
                if (s_Named.Count == 0 && s_General.TryGetValue(s_Name, out var s_NewName))
                    s_Named = s_ByName[(s_Type, s_NewName)].ToList();
                if (s_Named.Count == 1)
                    s_Found = s_Named[0];
            }

            if (s_Found == null && s_Ids.Contains((s_Type, s_Id)))
                s_Found = s_Id;
            if (s_Found is { } s_Target)
                p_Result[(p_Source.PartitionGuid, s_Id)] = (p_Target.PartitionGuid, s_Target);
        }
    }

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
