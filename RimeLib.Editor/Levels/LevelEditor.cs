using RimeLib.Modding;
using System.Numerics;
using System.Runtime.CompilerServices;
using RimeLib.Editor.Edits;
using RimeLib.Serialization;

namespace RimeLib.Editor.Levels;

/// <summary>What a level move did: how many transforms it wrote, and why some objects didn't move.</summary>
public sealed record LevelMoveResult(int Written, IReadOnlyList<string> Refused);

/// <summary>
/// Edits a level's placements through the game's undo history (phase 3, step 8), and works out world
/// transforms from the live EBX so every view follows edits, undos and redos.
/// A move writes the outermost link of each moved placement (the reference that puts its prefab into the
/// level), so a prefab instance moves as a whole; inside the prefab it writes the placement's own link,
/// which moves it in every instance of that prefab. Links from Havok physics data are read-only (R18).
/// </summary>
public sealed class LevelEditor
{
    private readonly Func<string, DatabasePartitionBase?> m_Read;
    private readonly Func<string, DatabasePartitionBase?> m_Edit;
    private readonly ConditionalWeakTable<DatabasePartitionBase, Dictionary<DataContainerId, DataContainerBase>> m_Instances = new();
    private Dictionary<(string, DataContainerId), List<LevelPlacement>>? m_Through;

    /// <param name="p_Read">A partition by name, to read (the session's shared object).</param>
    /// <param name="p_Edit">A partition by name, to edit (pinned by the session).</param>
    public LevelEditor(LevelLayout p_Layout, UndoHistory p_History, Func<string, DatabasePartitionBase?> p_Read, Func<string, DatabasePartitionBase?> p_Edit)
    {
        Layout = p_Layout;
        History = p_History;
        m_Read = p_Read;
        m_Edit = p_Edit;
    }

    public LevelLayout Layout { get; }

    public UndoHistory History { get; }

    // ---- Reading ----

    /// <summary>The field path of a link's transform in its instance.</summary>
    public static string PathOf(PlacementSource p_Source) => p_Source switch
    {
        FieldPlacementSource s_Field => s_Field.Field,
        StaticModelGroupSource s_Group => $"MemberDatas[{s_Group.Member}].InstanceTransforms[{s_Group.Index}]",
        _ => throw new NotSupportedException(p_Source.GetType().Name),
    };

    /// <summary>A link's transform as it is now (its value when read for physics links, or when the instance can't be found).</summary>
    public Matrix4x4 LocalOf(PlacementLink p_Link)
    {
        if (!p_Link.IsEditable || Instance(m_Read, p_Link.Source) is not { } s_Instance)
            return p_Link.Local;
        try
        {
            return Ebx.Transform(FieldPath.Parse(PathOf(p_Link.Source)).Get(s_Instance)) ?? p_Link.Local;
        }
        catch (Exception s_Ex) when (s_Ex is InvalidOperationException or ArgumentOutOfRangeException or MissingMemberException)
        {
            return p_Link.Local;
        }
    }

    /// <summary>The world transform of the link's parent: the links above it, then the root.</summary>
    public Matrix4x4 ParentOf(LevelPlacement p_Placement, int p_Link)
    {
        var s_Parent = p_Placement.Root;
        for (var i = 0; i < p_Link; i++)
            s_Parent = LocalOf(p_Placement.Links[i]) * s_Parent;
        return s_Parent;
    }

    /// <summary>The placement's world transform as the EBX says now.</summary>
    public Matrix4x4 WorldOf(LevelPlacement p_Placement) =>
        p_Placement.Links.Count == 0 ? p_Placement.World : LocalOf(p_Placement.Links[^1]) * ParentOf(p_Placement, p_Placement.Links.Count - 1);

    /// <summary>Placements whose transform goes through this link (all of a prefab instance, or every use of an inner link).</summary>
    public IReadOnlyList<LevelPlacement> PlacementsThrough(PlacementSource p_Source) =>
        Through().TryGetValue(Key(p_Source), out var s_List)
            ? s_List.Where(p_P => p_P.Links.Any(p_L => p_L.Source == p_Source)).ToList()
            : [];

    /// <summary>The placements that move with this one (sharing the link a move would write).</summary>
    public IReadOnlyList<LevelPlacement> GroupOf(LevelPlacement p_Placement, bool p_InsidePrefab) =>
        p_Placement.Links.Count == 0 ? [p_Placement] : PlacementsThrough(p_Placement.Target(p_InsidePrefab).Source);

    /// <summary>The placements an edit may have moved.</summary>
    public IReadOnlyList<LevelPlacement> Affected(ObjectChange p_Change)
    {
        if (p_Change.Instance is null)
            return [];
        if (p_Change.Kind is ObjectChangeKind.Instances or ObjectChangeKind.Reset && p_Change.Instance.Partition is { } s_Partition)
            m_Instances.Remove(s_Partition);

        if (!Through().TryGetValue((p_Change.Asset.Name.ToLowerInvariant(), p_Change.Instance.InstanceId), out var s_List))
            return [];

        return s_List.Where(p_P => p_P.Links.Any(p_L =>
                string.Equals(p_L.Source.Partition, p_Change.Asset.Name, StringComparison.OrdinalIgnoreCase)
                && p_L.Source.Instance.Equals(p_Change.Instance.InstanceId)
                && (p_Change.Kind != ObjectChangeKind.Value || p_Change.Path.Length == 0 || FieldPath.Overlaps(p_Change.Path, PathOf(p_L.Source)))))
            .ToList();
    }

    // ---- Moving ----

    /// <summary>
    /// Writes moved placements back as one undo step. Each move gives a placement's world transform before
    /// and after; placements sharing the written link move together (by the first one's change).
    /// </summary>
    public LevelMoveResult Move(IReadOnlyList<(LevelPlacement Placement, Matrix4x4 Before, Matrix4x4 After)> p_Moves, bool p_InsidePrefab)
    {
        var s_Refused = new List<string>();
        var s_Commands = new List<IUndoableCommand>();
        var s_Done = new HashSet<PlacementSource>();

        foreach (var (s_Placement, s_Before, s_After) in p_Moves)
        {
            if (s_Placement.Links.Count == 0)
            {
                s_Refused.Add($"{s_Placement.Mesh}: has no transform of its own to edit.");
                continue;
            }

            var s_LinkIndex = p_InsidePrefab ? s_Placement.Links.Count - 1 : 0;
            var s_Link = s_Placement.Links[s_LinkIndex];
            if (!s_Done.Add(s_Link.Source))
                continue;
            if (!s_Link.IsEditable)
            {
                s_Refused.Add($"{s_Placement.Mesh}: its transform comes from physics data, which can't be edited yet.");
                continue;
            }

            if (!Matrix4x4.Invert(s_Before, out var s_BeforeInverse))
            {
                s_Refused.Add($"{s_Placement.Mesh}: its transform can't be inverted (zero scale).");
                continue;
            }

            var s_Parent = ParentOf(s_Placement, s_LinkIndex);
            if (!Matrix4x4.Invert(s_Parent, out var s_ParentInverse))
            {
                s_Refused.Add($"{s_Placement.Mesh}: its parent's transform can't be inverted.");
                continue;
            }

            // World = Inner × Local × Parent. Moving the world by D (= Before⁻¹ × After) for every
            // placement through the link means Local' = Local × Parent × D × Parent⁻¹.
            var s_Delta = s_BeforeInverse * s_After;
            var s_NewLocal = LocalOf(s_Link) * s_Parent * s_Delta * s_ParentInverse;

            if (Instance(m_Edit, s_Link.Source) is not { } s_Instance)
            {
                s_Refused.Add($"{s_Placement.Mesh}: {s_Link.Source.Partition} isn't mounted.");
                continue;
            }

            try
            {
                var s_Path = PathOf(s_Link.Source);
                var s_Value = Ebx.WithTransform(FieldPath.Parse(s_Path).Get(s_Instance), s_NewLocal);
                s_Commands.Add(new SetValueCommand(AssetKey.Partition(s_Link.Source.Partition), s_Instance, s_Path, s_Value,
                    $"Move {Short(s_Placement.Mesh)}"));
            }
            catch (Exception s_Ex) when (s_Ex is InvalidOperationException or ArgumentException or MissingMemberException)
            {
                s_Refused.Add($"{s_Placement.Mesh}: {s_Ex.Message}");
            }
        }

        if (s_Commands.Count == 1)
        {
            History.Execute(s_Commands[0]);
        }
        else if (s_Commands.Count > 1)
        {
            using var s_Transaction = History.BeginTransaction($"Move {s_Commands.Count} objects");
            foreach (var s_Command in s_Commands)
                History.Execute(s_Command);
            s_Transaction.Commit();
        }

        return new LevelMoveResult(s_Commands.Count, s_Refused);
    }

    private static string Short(string p_Name) => p_Name[(p_Name.LastIndexOf('/') + 1)..];

    private DataContainerBase? Instance(Func<string, DatabasePartitionBase?> p_Get, PlacementSource p_Source)
    {
        if (p_Get(p_Source.Partition) is not { } s_Partition)
            return null;
        var s_Map = m_Instances.GetValue(s_Partition, p_P =>
        {
            var s_Map = new Dictionary<DataContainerId, DataContainerBase>();
            foreach (var s_Instance in p_P.Instances)
                s_Map.TryAdd(s_Instance.InstanceId, s_Instance);
            return s_Map;
        });
        return s_Map.GetValueOrDefault(p_Source.Instance);
    }

    private static (string, DataContainerId) Key(PlacementSource p_Source) => (p_Source.Partition.ToLowerInvariant(), p_Source.Instance);

    private Dictionary<(string, DataContainerId), List<LevelPlacement>> Through()
    {
        if (m_Through is not null)
            return m_Through;

        var s_Through = new Dictionary<(string, DataContainerId), List<LevelPlacement>>();
        foreach (var s_Placement in Layout.Placements)
        {
            foreach (var s_Key in s_Placement.Links.Select(p_L => Key(p_L.Source)).Distinct())
            {
                if (!s_Through.TryGetValue(s_Key, out var s_List))
                    s_Through[s_Key] = s_List = new List<LevelPlacement>();
                s_List.Add(s_Placement);
            }
        }

        return m_Through = s_Through;
    }
}
