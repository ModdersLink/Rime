using Newtonsoft.Json.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Modding;

public enum PatchProblemKind
{
    /// <summary>Applied anyway: made on a different game build.</summary>
    Warning,

    /// <summary>A later patch replaced what an earlier one did (the later one wins).</summary>
    Override,

    /// <summary>Not applied: the game (or an earlier patch) doesn't hold what it expects.</summary>
    Conflict,

    /// <summary>A whole patch that wasn't applied (another engine, a missing requirement).</summary>
    Error,
}

public sealed record PatchProblem(PatchProblemKind Kind, string Patch, string? Partition, string Message)
{
    public override string ToString() => $"{Kind}: {Patch}{(Partition is null ? "" : $", {Partition}")}: {Message}";
}

/// <summary>A partition a patch adds, whole, the patch that added it, and the bundle it goes into (none: the level's main bundle).</summary>
public sealed record AddedPartition(DatabasePartitionBase Partition, string Patch, string? Bundle = null);

/// <summary>A game partition a patch removes, and the patch that removed it.</summary>
public sealed record RemovedPartition(GUID PartitionGuid, string Patch);

/// <summary>The game after applying patches: what a level is generated from, or a project is made from.</summary>
public sealed class PatchApplyResult
{
    /// <summary>Game partitions with at least one entry applied, by name.</summary>
    public Dictionary<string, DatabasePartitionBase> Patched { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Per patched game partition, the entries that applied, in order, each tagged with its patch's id as its group.
    /// An override is the rebased set (<see cref="ChangeEntry.Rebased"/>), so these entries apply to the game's own
    /// partition without a conflict and give <see cref="Patched"/>.
    /// </summary>
    public Dictionary<string, List<ChangeEntry>> Effective { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Partitions the patches add, by name (with any later patch's entries already applied to them).</summary>
    public Dictionary<string, AddedPartition> Added { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Game partitions the patches remove, by name.</summary>
    public Dictionary<string, RemovedPartition> Removed { get; } = new(StringComparer.OrdinalIgnoreCase);

    public List<PatchProblem> Problems { get; } = new();

    /// <summary>The patches applied, in order (those refused with an error are left out).</summary>
    public List<RimePatchManifest> Applied { get; } = new();

    public bool HasErrors => Problems.Any(p_P => p_P.Kind == PatchProblemKind.Error);

    public bool HasConflicts => Problems.Any(p_P => p_P.Kind == PatchProblemKind.Conflict);
}

/// <summary>
/// Applies <c>.rimepatch</c> files to a game's own files, in load order (phase 6): used by the generator, and to open
/// patches in the editor, so both get the same result.
/// </summary>
/// <remarks>
/// <para>For each patch, in order: the engine must match, and each <c>requires</c> must be met by a patch applied
/// before it (by id, at least that version), or the whole patch is refused (an error). A different game build is a
/// warning: everything still applies as long as what the patch names is there (partitions with the same GUIDs,
/// instances, old values); whatever isn't is a conflict.</para>
/// <para><b>Stacking:</b> entries apply on top of what earlier patches made. A set whose check fails because an
/// earlier patch set that field (or a field of the same list element) applies anyway, rebased onto the value it
/// replaces, and is reported as an override: <b>the later patch wins</b>. Any other entry whose check fails is a
/// conflict and changes nothing. Removing a partition an earlier patch changed or added is an override; changing
/// one an earlier patch removed is a conflict.</para>
/// <para>Deterministic: patches apply in the order given, and within a patch partitions apply in name order.</para>
/// </remarks>
public sealed class PatchApplier
{
    private readonly EngineType m_Engine;
    private readonly Func<string, DatabasePartitionBase?> m_ParseGame;
    private readonly Func<string, string, DatabasePartitionBase> m_ReadAdded;
    private readonly IContainerTypeResolver m_Types;
    private readonly string? m_Fingerprint;
    private readonly Func<string, IEnumerable<ChangeEntry>>? m_BaseEntries;
    private readonly string m_BaseName;

    /// <param name="p_ParseGame">A fresh parse of a game partition, without any project changes; null if the game has none.</param>
    /// <param name="p_ReadAdded">Reads an added partition from its name and partition JSON.</param>
    /// <param name="p_Fingerprint">The game's fingerprint (<see cref="GameFingerprint"/>), to compare with each patch's.</param>
    /// <param name="p_BaseEntries">
    /// When <paramref name="p_ParseGame"/> gives partitions with changes already applied (a project's), the entries
    /// that made them: patches override what they set like what an earlier patch set, reported as overriding
    /// <paramref name="p_BaseName"/>.
    /// </param>
    public PatchApplier(EngineType p_Engine, Func<string, DatabasePartitionBase?> p_ParseGame,
        Func<string, string, DatabasePartitionBase> p_ReadAdded, IContainerTypeResolver p_Types, string? p_Fingerprint,
        Func<string, IEnumerable<ChangeEntry>>? p_BaseEntries = null, string p_BaseName = "the project")
    {
        m_BaseEntries = p_BaseEntries;
        m_BaseName = p_BaseName;
        m_Engine = p_Engine;
        m_ParseGame = p_ParseGame;
        m_ReadAdded = p_ReadAdded;
        m_Types = p_Types;
        m_Fingerprint = p_Fingerprint;
    }

    public PatchApplyResult Apply(IEnumerable<RimePatch> p_Patches)
    {
        var s_Result = new PatchApplyResult();
        var s_State = new State();

        foreach (var s_Patch in p_Patches)
        {
            var s_Id = s_Patch.Manifest.Id;
            if (Refusal(s_Patch, s_Result) is { } s_Why)
            {
                s_Result.Problems.Add(new PatchProblem(PatchProblemKind.Error, s_Id, null, s_Why));
                continue;
            }

            if (s_Patch.Manifest.Fingerprint is { } s_Theirs && m_Fingerprint is { } s_Ours && s_Theirs != s_Ours)
                s_Result.Problems.Add(new PatchProblem(PatchProblemKind.Warning, s_Id, null,
                    "made on a different game build: it still applies where the partitions and values it names are the same"));

            foreach (var (s_Name, s_Json) in s_Patch.Added.OrderBy(p_A => p_A.Key, StringComparer.OrdinalIgnoreCase))
                ApplyAdded(s_Result, s_State, s_Id, s_Name, s_Json, s_Patch.AddedBundles.GetValueOrDefault(s_Name));

            foreach (var (s_Name, s_Changes) in s_Patch.Changes.OrderBy(p_C => p_C.Key, StringComparer.OrdinalIgnoreCase))
                ApplyChanges(s_Result, s_State, s_Id, s_Name, s_Changes);

            foreach (var (s_Name, s_Guid) in s_Patch.Removed.OrderBy(p_R => p_R.Key, StringComparer.OrdinalIgnoreCase))
                ApplyRemoved(s_Result, s_State, s_Id, s_Name, s_Guid);

            s_Result.Applied.Add(s_Patch.Manifest);
        }

        return s_Result;
    }

    /// <summary>What earlier patches did, to tell an override (the later patch wins) from a conflict with the game.</summary>
    private sealed class State
    {
        /// <summary>The patch that last set a field: partition, instance, field path.</summary>
        public Dictionary<(string, DataContainerId, string), string> SetBy { get; } = new(new KeyComparer());

        /// <summary>The patch that last changed, added or removed a partition.</summary>
        public Dictionary<string, string> ChangedBy { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Game partitions parsed so far (also those whose entries all conflicted).</summary>
        public Dictionary<string, DatabasePartitionBase?> Game { get; } = new(StringComparer.OrdinalIgnoreCase);
    }

    private sealed class KeyComparer : IEqualityComparer<(string, DataContainerId, string)>
    {
        public bool Equals((string, DataContainerId, string) p_A, (string, DataContainerId, string) p_B) =>
            string.Equals(p_A.Item1, p_B.Item1, StringComparison.OrdinalIgnoreCase) && p_A.Item2.Equals(p_B.Item2) && p_A.Item3 == p_B.Item3;

        public int GetHashCode((string, DataContainerId, string) p_Key) =>
            HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(p_Key.Item1), p_Key.Item2, p_Key.Item3);
    }

    private string? Refusal(RimePatch p_Patch, PatchApplyResult p_Result)
    {
        if (p_Patch.Manifest.Engine != m_Engine)
            return $"made for {p_Patch.Manifest.Engine}, not {m_Engine}";
        // Games of one engine name their types apart; a patch with no game named is checked by engine alone.
        if (p_Patch.Manifest.Game is { } s_Game && (m_Types as IGameTypes)?.Game is { } s_Own && !string.Equals(s_Game, s_Own, StringComparison.OrdinalIgnoreCase))
            return $"made for {s_Game}, not {s_Own}";
        foreach (var s_Requirement in p_Patch.Manifest.Requires)
        {
            var s_Met = p_Result.Applied.LastOrDefault(p_A => string.Equals(p_A.Id, s_Requirement.Id, StringComparison.OrdinalIgnoreCase));
            if (s_Met is null)
                return $"requires {s_Requirement}, which isn't applied before it";
            if (s_Met.Version < s_Requirement.MinVersion)
                return $"requires {s_Requirement}, but version {s_Met.Version} is applied";
        }

        return null;
    }

    private DatabasePartitionBase? Game(State p_State, string p_Name)
    {
        if (p_State.Game.TryGetValue(p_Name, out var s_Partition))
            return s_Partition;

        p_State.Game[p_Name] = s_Partition = m_ParseGame(p_Name);
        if (s_Partition is not null && m_BaseEntries is not null)
        {
            foreach (var s_Entry in m_BaseEntries(p_Name).Where(p_E => p_E.Operation == ChangeOperation.Set))
                p_State.SetBy[(p_Name, s_Entry.Instance, s_Entry.Path)] = m_BaseName;
        }

        return s_Partition;
    }

    private void ApplyAdded(PatchApplyResult p_Result, State p_State, string p_Id, string p_Name, string p_Json, string? p_Bundle)
    {
        if (p_Result.Added.TryGetValue(p_Name, out var s_Earlier))
        {
            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Override, p_Id, p_Name, $"replaces the partition {s_Earlier.Patch} added"));
        }
        else if (!p_Result.Removed.ContainsKey(p_Name) && Game(p_State, p_Name) is not null)
        {
            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Conflict, p_Id, p_Name, "adds a partition the game already has"));
            return;
        }

        DatabasePartitionBase s_Partition;
        try
        {
            s_Partition = m_ReadAdded(p_Name, p_Json);
        }
        catch (Exception s_Error) when (s_Error is FormatException or Newtonsoft.Json.JsonException or InvalidOperationException or ArgumentException)
        {
            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Conflict, p_Id, p_Name, $"the added partition can't be read: {s_Error.Message}"));
            return;
        }

        p_Result.Added[p_Name] = new AddedPartition(s_Partition, p_Id, p_Bundle);
        p_State.ChangedBy[p_Name] = p_Id;
    }

    private void ApplyChanges(PatchApplyResult p_Result, State p_State, string p_Id, string p_Name, PartitionChanges p_Changes)
    {
        var s_Entries = p_Changes.Entries;
        if (p_Result.Removed.TryGetValue(p_Name, out var s_Removed))
        {
            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Conflict, p_Id, p_Name,
                $"changes a partition {s_Removed.Patch} removed ({s_Entries.Count} entries not applied)"));
            return;
        }

        // Entries for an added partition apply to it (an earlier patch added it), and become part of it.
        var s_Added = p_Result.Added.GetValueOrDefault(p_Name);
        var s_Partition = s_Added?.Partition ?? (p_Result.Patched.TryGetValue(p_Name, out var s_Patched) ? s_Patched : Game(p_State, p_Name));
        if (s_Partition is null)
        {
            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Conflict, p_Id, p_Name, $"the game has no such partition ({s_Entries.Count} entries not applied)"));
            return;
        }

        if (s_Partition.PartitionGuid != p_Changes.PartitionGuid)
        {
            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Conflict, p_Id, p_Name,
                $"the partition's GUID is {s_Partition.PartitionGuid}, not {p_Changes.PartitionGuid} ({s_Entries.Count} entries not applied)"));
            return;
        }

        var s_Applied = new List<ChangeEntry>();
        foreach (var s_Entry in s_Entries)
        {
            var s_Tagged = s_Entry.WithGroup(p_Id);
            var s_Result = ChangeApplier.Apply(s_Partition, [s_Tagged], m_Types);
            if (!s_Result.HasConflicts)
            {
                s_Applied.Add(s_Tagged);
                continue;
            }

            if (Override(p_State, p_Name, s_Partition, s_Tagged) is { } s_Rebased)
            {
                s_Applied.Add(s_Rebased.Entry);
                p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Override, p_Id, p_Name, $"{s_Entry.Instance} {s_Entry.Path}: overrides {s_Rebased.Earlier}"));
                continue;
            }

            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Conflict, p_Id, p_Name, s_Result.Conflicts[0].ToString()));
        }

        foreach (var s_Entry in s_Applied.Where(p_E => p_E.Operation == ChangeOperation.Set))
            p_State.SetBy[(p_Name, s_Entry.Instance, s_Entry.Path)] = p_Id;
        if (s_Applied.Count == 0)
            return;

        p_State.ChangedBy[p_Name] = p_Id;
        if (s_Added is not null)
            return;
        p_Result.Patched[p_Name] = s_Partition;
        if (!p_Result.Effective.TryGetValue(p_Name, out var s_Effective))
            p_Result.Effective[p_Name] = s_Effective = new List<ChangeEntry>();
        s_Effective.AddRange(s_Applied);
    }

    /// <summary>
    /// A set that failed because an earlier patch set the same field, or a field of the same list element: rebased
    /// onto what is there now and applied. None if it isn't such a set, or still doesn't apply.
    /// </summary>
    private (ChangeEntry Entry, string Earlier)? Override(State p_State, string p_Name, DatabasePartitionBase p_Partition, ChangeEntry p_Entry)
    {
        if (p_Entry.Operation != ChangeOperation.Set)
            return null;

        var s_Earlier = p_State.SetBy.GetValueOrDefault((p_Name, p_Entry.Instance, p_Entry.Path));
        var s_ElementPath = p_Entry.Element is null ? null : FieldPath.Parse(p_Entry.Path).ElementPath();
        if (s_Earlier is null && s_ElementPath is not null)
        {
            s_Earlier = p_State.SetBy
                .Where(p_S => string.Equals(p_S.Key.Item1, p_Name, StringComparison.OrdinalIgnoreCase)
                              && p_S.Key.Item2.Equals(p_Entry.Instance)
                              && Within(p_S.Key.Item3, s_ElementPath))
                .Select(p_S => p_S.Value)
                .LastOrDefault();
        }

        if (s_Earlier is null)
            return null;

        var s_Owner = p_Partition.Instances.FirstOrDefault(p_I => p_I.InstanceId.Equals(p_Entry.Instance));
        if (s_Owner is null)
            return null;

        ChangeEntry s_Rebased;
        try
        {
            var s_Old = ChangeValues.Encode(FieldPath.Parse(p_Entry.Path).Get(s_Owner));
            JToken? s_Element = s_ElementPath is null ? null : ChangeValues.Encode(FieldPath.Parse(s_ElementPath).Get(s_Owner));
            s_Rebased = p_Entry.Rebased(s_Old, s_Element);
        }
        catch (Exception s_Error) when (s_Error is InvalidOperationException or ArgumentException or MissingMemberException)
        {
            return null;
        }

        return ChangeApplier.Apply(p_Partition, [s_Rebased], m_Types).HasConflicts ? null : (s_Rebased, s_Earlier);
    }

    /// <summary>Whether a field path is the element at <paramref name="p_Element"/> or inside it.</summary>
    private static bool Within(string p_Path, string p_Element) =>
        p_Path == p_Element || p_Path.StartsWith(p_Element + ".", StringComparison.Ordinal) || p_Path.StartsWith(p_Element + "[", StringComparison.Ordinal);

    private void ApplyRemoved(PatchApplyResult p_Result, State p_State, string p_Id, string p_Name, GUID p_Guid)
    {
        if (p_Result.Added.Remove(p_Name, out var s_Added))
        {
            // Removing what an earlier patch added takes it out again; it isn't a game partition to remove.
            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Override, p_Id, p_Name, $"removes the partition {s_Added.Patch} added"));
            p_State.ChangedBy[p_Name] = p_Id;
            return;
        }

        var s_Game = Game(p_State, p_Name);
        if (s_Game is null || p_Result.Removed.ContainsKey(p_Name))
        {
            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Conflict, p_Id, p_Name, "removes a partition the game doesn't have"));
            return;
        }

        if (s_Game.PartitionGuid != p_Guid)
        {
            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Conflict, p_Id, p_Name, $"the partition's GUID is {s_Game.PartitionGuid}, not {p_Guid}"));
            return;
        }

        if (p_State.ChangedBy.TryGetValue(p_Name, out var s_Earlier))
            p_Result.Problems.Add(new PatchProblem(PatchProblemKind.Override, p_Id, p_Name, $"removes the partition {s_Earlier} changed"));
        p_Result.Patched.Remove(p_Name);
        p_Result.Effective.Remove(p_Name);
        p_Result.Removed[p_Name] = new RemovedPartition(p_Guid, p_Id);
        p_State.ChangedBy[p_Name] = p_Id;
    }
}
