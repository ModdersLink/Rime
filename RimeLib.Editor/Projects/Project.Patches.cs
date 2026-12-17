using RimeLib.Editor.Edits;
using RimeLib.Editor.Sessions;
using RimeLib.Modding;
using RimeLib.Serialization;

namespace RimeLib.Editor.Projects;

/// <summary>What to export: groups (narrowed to assets if given), the patch's id and author, and what it requires.</summary>
public sealed record PatchExportRequest(IReadOnlySet<string> Groups, string Id)
{
    /// <summary>Only these partitions (by name); none means every asset of the groups.</summary>
    public IReadOnlySet<string>? Assets { get; init; }

    public string Author { get; init; } = "";

    /// <summary>
    /// Patches this one needs applied before it. Each covers the change group of the same name: what the selection
    /// needs from that group isn't missing.
    /// </summary>
    public IReadOnlyList<PatchRequirement> Requires { get; init; } = [];

    /// <summary>Export what the selection depends on in other groups too, instead of refusing (except what <see cref="Requires"/> covers).</summary>
    public bool PullIn { get; init; }
}

/// <summary>An exported patch, and what the check against the game found.</summary>
public sealed class PatchExportResult
{
    public required RimePatch Patch { get; init; }

    public required ExportPlan Plan { get; init; }

    /// <summary>The patch applied on its own to the game's own (mounted) partitions.</summary>
    public required PatchApplyResult Check { get; init; }

    /// <summary>Partitions the patch changes or removes that aren't mounted, so the check didn't cover them.</summary>
    public required IReadOnlyList<string> NotChecked { get; init; }
}

/// <summary>The selected changes depend on changes in other groups (<see cref="ExportPlan.Missing"/>).</summary>
public sealed class PatchDependencyException(ExportPlan p_Plan)
    : InvalidOperationException($"The selected changes depend on {p_Plan.Missing.Count} change{(p_Plan.Missing.Count == 1 ? "" : "s")} in other groups ({string.Join(", ", p_Plan.MissingGroups)}).")
{
    public ExportPlan Plan { get; } = p_Plan;
}

/// <summary>A patch that doesn't apply on its own to the game: it isn't written.</summary>
public sealed class PatchCheckException(PatchApplyResult p_Check)
    : InvalidOperationException($"The patch doesn't apply cleanly to the game: {p_Check.Problems.Count(p_P => p_P.Kind is PatchProblemKind.Conflict or PatchProblemKind.Error)} conflicts.")
{
    public PatchApplyResult Check { get; } = p_Check;
}

// Phase 6: exporting change groups as .rimepatch files, and opening patches into the project.
public sealed partial class Project
{
    /// <summary>
    /// Saves, then finds what exporting these groups (narrowed to <paramref name="p_Assets"/>) would hold and what it
    /// needs from other groups.
    /// </summary>
    public ExportPlan PlanExport(ProjectGameEntry p_Entry, IReadOnlySet<string> p_Groups, IReadOnlySet<string>? p_Assets = null)
    {
        SaveForExport(p_Entry);
        return PatchExporter.Plan(ExportSource.FromStore(StoreOf(p_Entry)), p_Groups, p_Assets);
    }

    /// <summary>
    /// Exports a patch to <paramref name="p_Path"/>: saves first (an export is made from the saved files), refuses a
    /// selection that depends on other groups unless <see cref="PatchExportRequest.PullIn"/>
    /// (<see cref="PatchDependencyException"/>), and checks the patch applies on its own to the game's own partitions
    /// (<see cref="PatchCheckException"/> if it doesn't; nothing is written). The exported groups' version goes up.
    /// </summary>
    public PatchExportResult ExportPatch(ProjectGameEntry p_Entry, PatchExportRequest p_Request, string p_Path)
    {
        var s_Session = OpenSessionOf(p_Entry);
        if (string.IsNullOrWhiteSpace(p_Request.Id))
            throw new ArgumentException("A patch needs an id.", nameof(p_Request));

        SaveForExport(p_Entry);
        var s_Source = ExportSource.FromStore(StoreOf(p_Entry));
        var s_Plan = PatchExporter.Plan(s_Source, p_Request.Groups, p_Request.Assets);

        // What a required patch holds isn't missing: a requirement names a group exported under its own name (as
        // "make a dependency mod" does).
        var s_Required = p_Request.Requires.Select(p_R => p_R.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var s_Missing = s_Plan.Missing.Where(p_M => !s_Required.Contains(p_M.On.Group)).ToList();
        if (s_Missing.Count < s_Plan.Missing.Count)
            s_Plan = new ExportPlan { Selected = s_Plan.Selected, Missing = s_Missing, Closure = s_Plan.Closure.Where(p_I => !s_Required.Contains(p_I.Group) || s_Plan.Selected.Contains(p_I)).ToList() };
        if (!s_Plan.IsComplete && !p_Request.PullIn)
            throw new PatchDependencyException(s_Plan);
        var s_Items = p_Request.PullIn ? s_Plan.Closure : s_Plan.Selected;
        if (s_Items.Count == 0)
            throw new InvalidOperationException("There is nothing to export: the selected groups have no saved changes.");

        var s_Groups = File.Groups.Where(p_G => s_Items.Any(p_I => p_I.Group == p_G.Name)).ToList();
        var s_Version = s_Groups.Select(p_G => p_G.Version).DefaultIfEmpty(0).Max() + 1;
        var s_Patch = PatchExporter.Build(s_Source, s_Items, new RimePatchManifest
        {
            Id = p_Request.Id.Trim(),
            Name = p_Request.Id.Trim(),
            Version = s_Version,
            Author = p_Request.Author,
            Engine = p_Entry.Game.Engine,
            Game = p_Entry.Game.GameName,
            Fingerprint = p_Entry.Game.Fingerprint ?? p_Entry.CurrentFingerprint,
            Groups = s_Items.Select(p_I => p_I.Group).Distinct().Order(StringComparer.OrdinalIgnoreCase).ToList(),
            Requires = p_Request.Requires.ToList(),
            CopyOutsideChanges = File.Build.CopyOutsideChanges,
        });

        var (s_Check, s_NotChecked) = Check(s_Session, s_Patch);
        if (s_Check.Problems.Any(p_P => p_P.Kind is PatchProblemKind.Conflict))
            throw new PatchCheckException(s_Check);

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(p_Path))!);
        var s_Temp = p_Path + ".tmp";
        s_Patch.Write(s_Temp);
        System.IO.File.Move(s_Temp, p_Path, overwrite: true);

        foreach (var s_Group in s_Groups)
            s_Group.Version = s_Version;
        ProjectJson.Write(FilePath, File);
        GroupsChanged?.Invoke(this, EventArgs.Empty);
        return new PatchExportResult { Patch = s_Patch, Plan = s_Plan, Check = s_Check, NotChecked = s_NotChecked };
    }

    /// <summary>
    /// "Make a dependency mod": moves what the plan's selection needs from other groups into a new group, as one
    /// undoable step, and saves. Export that group, then the selection with <c>requires</c> on it. The partitions
    /// involved must be mounted (their entries are moved in the session).
    /// </summary>
    public ChangeGroup SplitOut(ProjectGameEntry p_Entry, ExportPlan p_Plan, string p_NewGroup)
    {
        var s_Session = OpenSessionOf(p_Entry);
        var s_Group = File.Groups.FirstOrDefault(p_G => string.Equals(p_G.Name, p_NewGroup.Trim(), StringComparison.OrdinalIgnoreCase)) ?? AddGroup(p_NewGroup);
        var s_Log = s_Session.History.Log;

        using (var s_Step = s_Session.History.BeginTransaction($"Move dependencies to {s_Group.Name}"))
        {
            foreach (var s_Partition in p_Plan.Missing.Select(p_M => p_M.On).GroupBy(p_I => p_I.Partition, StringComparer.OrdinalIgnoreCase))
            {
                var s_Key = AssetKey.Partition(s_Partition.Key);
                if (s_Partition.Any(p_I => !p_I.IsEntry))
                {
                    var s_Whole = s_Log.EntriesOf(s_Key);
                    s_Session.History.Execute(new RegroupCommand(s_Key, s_Log.StateOf(s_Key), s_Whole, new HashSet<ChangeEntry>(), s_Group.Name, s_Group.Name));
                    continue;
                }

                // Loads the saved entries if the partition wasn't opened yet; they are what the plan numbered.
                if (s_Session.EditPartition(s_Partition.Key) is null)
                    throw new InvalidOperationException($"Mount {s_Partition.Key} first: its changes can't be moved while it isn't mounted.");
                var s_Entries = s_Log.EntriesOf(s_Key);
                var s_Saved = StoreOf(p_Entry).ReadChanges(s_Partition.Key)?.Entries ?? [];
                if (s_Entries.Count != s_Saved.Count)
                    throw new InvalidOperationException($"{s_Partition.Key} changed since it was saved: export again.");
                var s_Moving = new HashSet<ChangeEntry>(s_Partition.Select(p_I => s_Entries[p_I.Index]), ReferenceEqualityComparer.Instance);
                s_Session.History.Execute(new RegroupCommand(s_Key, AssetChangeState.Game, s_Entries, s_Moving, s_Group.Name));
            }

            s_Step.Commit();
        }

        SaveForExport(p_Entry);
        return s_Group;
    }

    /// <summary>
    /// Opens patches into the project, in load order, as one undoable step: each becomes a change group named after its
    /// id (its version kept), holding its effective entries (<see cref="PatchApplyResult.Effective"/>) and the
    /// partitions it adds and removes. They apply on top of the project's own changes. Every partition the patches
    /// change or remove must be mounted. Returns what applying found (warnings, overrides, conflicts).
    /// </summary>
    public PatchApplyResult OpenPatches(ProjectGameEntry p_Entry, IReadOnlyList<RimePatch> p_Patches)
    {
        var s_Session = OpenSessionOf(p_Entry);
        var s_Log = s_Session.History.Log;

        var s_Named = p_Patches.SelectMany(p_P => p_P.Changes.Keys.Concat(p_P.Removed.Keys)).Distinct(StringComparer.OrdinalIgnoreCase);
        var s_Added = p_Patches.SelectMany(p_P => p_P.Added.Keys).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var s_Unmounted = s_Named.Where(p_N => !s_Added.Contains(p_N) && !s_Session.IsAdded(p_N) && !IsMounted(s_Session, p_N))
            .Order(StringComparer.OrdinalIgnoreCase).ToList();
        if (s_Unmounted.Count > 0)
            throw new InvalidOperationException($"Mount the level first: {s_Unmounted.Count} partition{(s_Unmounted.Count == 1 ? "" : "s")} the patches change aren't mounted ({string.Join(", ", s_Unmounted.Take(5))}{(s_Unmounted.Count > 5 ? ", …" : "")}).");

        // The partitions as the project has them now (the game's plus the project's entries), so patches stack on them.
        var s_Applier = new PatchApplier(p_Entry.Game.Engine, p_Name => Current(s_Session, p_Name), (p_Name, p_Json) => ReadAdded(s_Session, p_Name, p_Json),
            s_Session.Types, p_Entry.CurrentFingerprint,
            p_Name => s_Log.EntriesOf(AssetKey.Partition(p_Name)).Where(p_E => !s_Log.IsFixed(p_E)));
        var s_Result = s_Applier.Apply(p_Patches);

        foreach (var s_Manifest in s_Result.Applied)
        {
            var s_Group = File.Groups.FirstOrDefault(p_G => string.Equals(p_G.Name, s_Manifest.Id, StringComparison.OrdinalIgnoreCase))
                          ?? AddGroup(s_Manifest.Id);
            s_Group.Version = System.Math.Max(s_Group.Version, s_Manifest.Version);
        }

        using (var s_Step = s_Session.History.BeginTransaction($"Open {p_Patches.Count} patch{(p_Patches.Count == 1 ? "" : "es")}"))
        {
            foreach (var (s_Name, s_Entries) in s_Result.Effective.OrderBy(p_E => p_E.Key, StringComparer.OrdinalIgnoreCase))
            {
                var s_Key = AssetKey.Partition(s_Name);
                var s_Live = s_Session.EditPartition(s_Name) ?? throw new InvalidOperationException($"{s_Name} isn't mounted.");
                var s_Before = s_Log.EntriesOf(s_Key);
                var s_After = s_Before.Concat(s_Entries).ToList();
                s_Session.History.Execute(new ResetPartitionCommand($"Open patches into {s_Name}", s_Key, s_Live, () => s_Session.ParseGamePartition(s_Name),
                    s_Session.Types, s_Before, s_After, s_Log.IsFixed));
            }

            foreach (var (s_Name, s_Removed) in s_Result.Removed.OrderBy(p_R => p_R.Key, StringComparer.OrdinalIgnoreCase))
            {
                if (s_Session.TryGetPartition(s_Name) is not null)
                    s_Session.History.Execute(new RemovePartitionCommand(s_Session, s_Name, s_Removed.Patch));
            }

            foreach (var (s_Name, s_Add) in s_Result.Added.OrderBy(p_A => p_A.Key, StringComparer.OrdinalIgnoreCase))
            {
                if (s_Session.IsAdded(s_Name))
                {
                    s_Result.Problems.Add(new PatchProblem(PatchProblemKind.Override, s_Add.Patch, s_Name, "replaces the partition the project added"));
                    s_Session.History.Execute(new RemovePartitionCommand(s_Session, s_Name));
                }

                s_Session.History.Execute(new AddPartitionCommand(s_Session, s_Add.Partition, s_Add.Patch));
                if (s_Add.Bundle != s_Session.AddedBundleOf(s_Name))
                    s_Session.History.Execute(new PlaceInBundleCommand(s_Session, s_Name, s_Add.Bundle));
            }

            s_Step.Commit();
        }

        ProjectJson.Write(FilePath, File);
        GroupsChanged?.Invoke(this, EventArgs.Empty);
        return s_Result;
    }

    /// <summary>Exports are made from the saved files: the game's changes and the project file are saved first.</summary>
    private void SaveForExport(ProjectGameEntry p_Entry)
    {
        SaveChanges(p_Entry);
        ProjectJson.Write(FilePath, File);
    }

    private static GameSession OpenSessionOf(ProjectGameEntry p_Entry) =>
        p_Entry.Session is { IsClosed: false } s_Session ? s_Session : throw new InvalidOperationException($"{p_Entry.Game.Name} isn't open.");

    private static ChangeStore StoreOf(ProjectGameEntry p_Entry) =>
        OpenSessionOf(p_Entry).Store ?? throw new InvalidOperationException($"{p_Entry.Game.Name} has no project files attached.");

    private static bool IsMounted(GameSession p_Session, string p_Name) => p_Session.Mounter.TryGetPartition(p_Name, out _);

    /// <summary>A copy of a partition as the project has it now: the game's own plus the project's entries in effect.</summary>
    private static DatabasePartitionBase? Current(GameSession p_Session, string p_Name)
    {
        if (p_Session.IsRemoved(p_Name) || p_Session.IsAdded(p_Name) || !IsMounted(p_Session, p_Name))
            return null;
        p_Session.TryGetPartition(p_Name); // loads its saved entries into the log, if it wasn't opened yet
        var s_Partition = p_Session.ParseGamePartition(p_Name);
        var s_Log = p_Session.History.Log;
        ChangeApplier.Apply(s_Partition, s_Log.EntriesOf(AssetKey.Partition(p_Name)).Where(p_E => !s_Log.IsFixed(p_E)), p_Session.Types);
        return s_Partition;
    }

    private static DatabasePartitionBase ReadAdded(GameSession p_Session, string p_Name, string p_Json)
    {
        var s_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(p_Session.Engine);
        var s_Partition = s_Converter.FromJsonStream(new StringReader(p_Json), p_Session.Types);
        s_Partition.Name = p_Name;
        return s_Partition;
    }

    /// <summary>The patch applied on its own to the game's own partitions; those that aren't mounted are left out and listed.</summary>
    private static (PatchApplyResult Check, IReadOnlyList<string> NotChecked) Check(GameSession p_Session, RimePatch p_Patch)
    {
        var s_Checked = new RimePatch { Manifest = p_Patch.Manifest };
        var s_NotChecked = new List<string>();
        foreach (var (s_Name, s_Changes) in p_Patch.Changes)
        {
            if (p_Patch.Added.ContainsKey(s_Name) || IsMounted(p_Session, s_Name))
                s_Checked.Changes[s_Name] = s_Changes;
            else
                s_NotChecked.Add(s_Name);
        }

        foreach (var (s_Name, s_Guid) in p_Patch.Removed)
        {
            if (IsMounted(p_Session, s_Name))
                s_Checked.Removed[s_Name] = s_Guid;
            else
                s_NotChecked.Add(s_Name);
        }

        foreach (var (s_Name, s_Json) in p_Patch.Added)
            s_Checked.Added[s_Name] = s_Json;

        var s_Applier = new PatchApplier(p_Session.Engine, p_Name => IsMounted(p_Session, p_Name) ? p_Session.ParseGamePartition(p_Name) : null,
            (p_Name, p_Json) => ReadAdded(p_Session, p_Name, p_Json), p_Session.Types, null);
        return (s_Applier.Apply([s_Checked]), s_NotChecked.Order(StringComparer.OrdinalIgnoreCase).ToList());
    }
}
