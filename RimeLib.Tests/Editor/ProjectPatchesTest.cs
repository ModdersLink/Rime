using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Editor.Edits;
using RimeLib.Editor.Projects;
using RimeLib.Editor.Sessions;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Modding;
using RimeLib.Serialization;
using RimeLib.Tests.Modding;
using Xunit;

namespace RimeLib.Tests.Editor;

/// <summary>
/// Phase 6: change groups exported as <c>.rimepatch</c> files, and patches opened into a project. Sessions run on
/// the in-memory mounter of <see cref="ProjectChangesTest"/> (no game install).
/// </summary>
public sealed class ProjectPatchesTest : IDisposable
{
    private const EngineType c_Engine = EngineType.Frostbite2_0;
    private const string c_Name = ChangeEntryTest.c_Name;
    private const string c_Transforms = "MemberDatas[0].InstanceTransforms";
    private static readonly AssetKey s_Asset = AssetKey.Partition(c_Name);
    private readonly string m_Root = Path.Combine(Path.GetTempPath(), "rime-patches-" + Guid.NewGuid().ToString("N"));

    public ProjectPatchesTest() => Directory.CreateDirectory(m_Root);

    public void Dispose() => Directory.Delete(m_Root, true);

    private (Project Project, GameSession Session, ProjectGameEntry Entry) Open(string p_Name)
    {
        var s_Project = Project.Create(m_Root, p_Name);
        var s_Mounter = ProjectChangesTest.InMemoryMounter.Create(new Dictionary<string, byte[]> { [c_Name] = ChangeEntryTest.GameFile(c_Engine) });
        var s_Session = new GameSession(new GameSessionOptions(m_Root, c_Engine), s_Mounter, ChangeEntryTest.Types(c_Engine));
        s_Session.AttachStore(new ChangeStore(s_Project.Folder, "bf3"));
        var s_Entry = new ProjectGameEntry(new ProjectGame { Alias = "bf3", Name = "BF3", Engine = c_Engine, Fingerprint = "sha256:game" }, new ProjectGameUser())
        {
            Session = s_Session,
            CurrentFingerprint = "sha256:game",
        };
        return (s_Project, s_Session, s_Entry);
    }

    private static void InGroup(Project p_Project, GameSession p_Session, string p_Group, Action p_Edit)
    {
        if (p_Project.File.Groups.All(p_G => p_G.Name != p_Group))
            p_Project.AddGroup(p_Group);
        p_Session.History.Log.ActiveGroup = p_Group;
        p_Edit();
    }

    private string PatchPath(string p_Name) => Path.Combine(m_Root, "out", p_Name + RimePatch.Extension);

    private static HashSet<string> Groups(params string[] p_Names) => new(p_Names);

    [Fact]
    public void AGroup_Exports_AndOpensIntoAnotherProject_AsTheSameChanges()
    {
        var (s_Project, s_Session, s_Entry) = Open("Source");
        var s_Partition = s_Session.EditPartition(c_Name)!;
        var s_New = ChangeEntryTest.Read(c_Engine, ChangeEntryTest.GameFile(c_Engine));
        s_New.Name = "levels/test/added";
        s_New.PartitionGuid = new GUID(Guid.Parse("40000000-0000-0000-0000-000000000000"));
        InGroup(s_Project, s_Session, "Props", () =>
        {
            s_Session.History.Execute(new SetValueCommand(s_Asset, ChangeEntryTest.Objects(s_Partition)[0], "Excluded", true));
            s_Session.History.Execute(new AddPartitionCommand(s_Session, s_New));
        });
        InGroup(s_Project, s_Session, "Other", () =>
            s_Session.History.Execute(new SetValueCommand(s_Asset, ChangeEntryTest.Group(s_Partition), $"{c_Transforms}[1].trans.z", 9f)));

        var s_Result = s_Project.ExportPatch(s_Entry, new PatchExportRequest(Groups("Props"), "props") { Author = "me" }, PatchPath("props"));
        Assert.Empty(s_Result.NotChecked);
        Assert.Equal(1, s_Project.File.Groups.Single(p_G => p_G.Name == "Props").Version);
        Assert.Equal(0, s_Project.File.Groups.Single(p_G => p_G.Name == "Other").Version);

        var s_Patch = RimePatch.Read(PatchPath("props"));
        Assert.Equal(1, s_Patch.Manifest.Version);
        Assert.Equal("sha256:game", s_Patch.Manifest.Fingerprint);
        Assert.Single(s_Patch.Changes[c_Name].Entries);
        Assert.True(s_Patch.Added.ContainsKey("levels/test/added"));

        var (s_Target, s_TargetSession, s_TargetEntry) = Open("Target");
        var s_Opened = s_Target.OpenPatches(s_TargetEntry, [s_Patch]);
        Assert.Empty(s_Opened.Problems);
        var s_Log = s_TargetSession.History.Log;
        Assert.Equal(1, s_Target.File.Groups.Single(p_G => p_G.Name == "props").Version);
        Assert.Equal(true, FieldPath.Parse("Excluded").Get(ChangeEntryTest.Objects(s_TargetSession.TryGetPartition(c_Name)!)[0]));
        Assert.All(s_Log.EntriesOf(s_Asset), p_E => Assert.Equal("props", p_E.Group));
        Assert.Equal("props", s_Log.GroupOf(AssetKey.Partition("levels/test/added")));

        // One step: undoing it takes the whole patch back out.
        s_TargetSession.History.Undo();
        Assert.Empty(s_Log.EntriesOf(s_Asset));
        Assert.Null(s_TargetSession.TryGetPartition("levels/test/added"));
    }

    /// <summary>
    /// Group B sets a field inside an element group A inserted: exporting B alone is refused; it can pull A's entry in,
    /// or A's entry can be split out into a dependency mod that B requires.
    /// </summary>
    [Fact]
    public void ADependentGroup_IsRefused_PulledIn_OrSplitOut()
    {
        var (s_Project, s_Session, s_Entry) = Open("Source");
        var s_Group = ChangeEntryTest.Group(s_Session.EditPartition(c_Name)!);
        InGroup(s_Project, s_Session, "A", () => s_Session.History.Execute(new ArrayInsertCommand(s_Asset, s_Group, c_Transforms, 0,
            ValueCloner.Clone(FieldPath.Parse($"{c_Transforms}[2]").Get(s_Group)))));
        InGroup(s_Project, s_Session, "B", () => s_Session.History.Execute(new SetValueCommand(s_Asset, s_Group, $"{c_Transforms}[0].trans.z", 4f)));

        var s_Refused = Assert.Throws<PatchDependencyException>(() =>
            s_Project.ExportPatch(s_Entry, new PatchExportRequest(Groups("B"), "b"), PatchPath("b")));
        Assert.Equal(["A"], s_Refused.Plan.MissingGroups);
        Assert.False(File.Exists(PatchPath("b")));

        var s_Pulled = s_Project.ExportPatch(s_Entry, new PatchExportRequest(Groups("B"), "b") { PullIn = true }, PatchPath("b"));
        Assert.Equal(2, s_Pulled.Patch.Changes[c_Name].Entries.Count);

        // Split: A's entry moves into its own group (one undoable step), exported first; B requires it.
        var s_Base = s_Project.SplitOut(s_Entry, s_Refused.Plan, "b-base");
        Assert.Equal(["b-base", "B"], s_Session.History.Log.EntriesOf(s_Asset).Select(p_E => p_E.Group));
        var s_BaseResult = s_Project.ExportPatch(s_Entry, new PatchExportRequest(Groups("b-base"), "b-base"), PatchPath("b-base"));
        var s_Only = s_Project.ExportPatch(s_Entry,
            new PatchExportRequest(Groups("B"), "b") { Requires = [new PatchRequirement("b-base", s_BaseResult.Patch.Manifest.Version)] }, PatchPath("b"));
        Assert.Single(s_Only.Patch.Changes[c_Name].Entries);

        var (s_Target, s_TargetSession, s_TargetEntry) = Open("Target");
        var s_Alone = s_Target.OpenPatches(s_TargetEntry, [RimePatch.Read(PatchPath("b"))]);
        Assert.True(s_Alone.HasErrors);
        var s_Both = s_Target.OpenPatches(s_TargetEntry, [RimePatch.Read(PatchPath("b-base")), RimePatch.Read(PatchPath("b"))]);
        Assert.Empty(s_Both.Problems);
        Assert.Equal(s_Session.TryGetPartition(c_Name)!.ToJsonString(), s_TargetSession.TryGetPartition(c_Name)!.ToJsonString());
    }

    /// <summary>An added partition's bundle is a step, saved with it, exported in the patch and opened again.</summary>
    [Fact]
    public void ThePatchOfTheProject_HoldsEveryGroup_WithoutBumpingVersions()
    {
        var (s_Project, s_Session, s_Entry) = Open("Source");
        var s_Partition = s_Session.EditPartition(c_Name)!;
        s_Project.File.Build.CopyOutsideChanges = true;
        InGroup(s_Project, s_Session, "Props", () =>
            s_Session.History.Execute(new SetValueCommand(s_Asset, ChangeEntryTest.Objects(s_Partition)[0], "Excluded", true)));
        InGroup(s_Project, s_Session, "Other", () =>
            s_Session.History.Execute(new SetValueCommand(s_Asset, ChangeEntryTest.Group(s_Partition), $"{c_Transforms}[1].trans.z", 9f)));

        var s_Patch = s_Project.PatchOfProject(s_Entry);

        Assert.Equal(["Other", "Props"], s_Patch.Manifest.Groups);
        Assert.Equal(2, s_Patch.Changes[c_Name].Entries.Count);
        Assert.Equal(1, s_Patch.Manifest.Version);
        Assert.True(s_Patch.Manifest.CopyOutsideChanges);
        Assert.All(s_Project.File.Groups, p_G => Assert.Equal(0, p_G.Version));
        Assert.False(s_Project.HasUnsavedChanges);
    }

    [Fact]
    public void AnAddedPartitionsBundle_IsSaved_Exported_AndOpened()
    {
        var (s_Project, s_Session, s_Entry) = Open("Source");
        var s_New = ChangeEntryTest.Read(c_Engine, ChangeEntryTest.GameFile(c_Engine));
        s_New.Name = "levels/test/added";
        s_New.PartitionGuid = new GUID(Guid.Parse("40000000-0000-0000-0000-000000000000"));
        s_Session.History.Execute(new AddPartitionCommand(s_Session, s_New));
        Assert.Null(s_Session.AddedBundleOf(s_New.Name));

        s_Session.History.Execute(new PlaceInBundleCommand(s_Session, s_New.Name, "levels/test/rush"));
        Assert.Equal("levels/test/rush", s_Session.AddedBundleOf(s_New.Name));
        s_Session.History.Undo();
        Assert.Null(s_Session.AddedBundleOf(s_New.Name));
        s_Session.History.Redo();

        var s_Patch = s_Project.ExportPatch(s_Entry, new PatchExportRequest(Groups("Default"), "rush"), PatchPath("rush")).Patch;
        Assert.Equal("levels/test/rush", s_Patch.AddedBundles[s_New.Name]);
        Assert.Equal("levels/test/rush", RimePatch.Read(PatchPath("rush")).AddedBundles[s_New.Name]);

        var (s_Target, s_TargetSession, s_TargetEntry) = Open("Target");
        s_Target.OpenPatches(s_TargetEntry, [RimePatch.Read(PatchPath("rush"))]);
        Assert.Equal("levels/test/rush", s_TargetSession.AddedBundleOf(s_New.Name));
        s_Target.SaveChanges(s_TargetEntry);
        Assert.Equal("levels/test/rush", new ChangeStore(s_Target.Folder, "bf3").AddedBundle(s_New.Name));
    }

    /// <summary>An entry that no longer applies (kept as a conflict) makes the check refuse the export.</summary>
    [Fact]
    public void APatchThatDoesntApply_IsntWritten()
    {
        var (s_Project, s_Session, s_Entry) = Open("Source");
        var s_Object = ChangeEntryTest.Objects(ChangeEntryTest.Read(c_Engine, ChangeEntryTest.GameFile(c_Engine)))[0];
        var s_Store = s_Session.Store!;
        s_Store.WriteChanges(new PartitionChanges
        {
            Name = c_Name, PartitionGuid = ChangeEntryTest.s_Partition,
            Entries = [ChangeEntry.Set(s_Object.InstanceId, "BlueprintTransform.trans.z", ChangeValues.Encode(99f), ChangeValues.Encode(4f), null).WithGroup("Default")],
        });

        var s_Refused = Assert.Throws<PatchCheckException>(() =>
            s_Project.ExportPatch(s_Entry, new PatchExportRequest(Groups("Default"), "default"), PatchPath("default")));
        Assert.Contains(s_Refused.Check.Problems, p_P => p_P.Kind == PatchProblemKind.Conflict);
        Assert.False(File.Exists(PatchPath("default")));
        Assert.Equal(0, s_Project.File.Groups[0].Version);
    }

    /// <summary>Patches stack on the project's own changes: a patch setting a field the project set wins, reported.</summary>
    [Fact]
    public void OpenedPatches_StackOnTheProjectsChanges()
    {
        var (s_Project, s_Session, s_Entry) = Open("Source");
        var s_Group = ChangeEntryTest.Group(s_Session.EditPartition(c_Name)!);
        InGroup(s_Project, s_Session, "Default", () => s_Session.History.Execute(new SetValueCommand(s_Asset, s_Group, $"{c_Transforms}[1].trans.z", 4f)));
        s_Project.ExportPatch(s_Entry, new PatchExportRequest(Groups("Default"), "four"), PatchPath("four"));

        var (s_Target, s_TargetSession, s_TargetEntry) = Open("Target");
        var s_TargetGroup = ChangeEntryTest.Group(s_TargetSession.EditPartition(c_Name)!);
        s_TargetSession.History.Execute(new SetValueCommand(s_Asset, s_TargetGroup, $"{c_Transforms}[1].trans.z", 7f));

        var s_Result = s_Target.OpenPatches(s_TargetEntry, [RimePatch.Read(PatchPath("four"))]);
        Assert.Equal(PatchProblemKind.Override, Assert.Single(s_Result.Problems).Kind);
        Assert.Equal(4f, FieldPath.Parse($"{c_Transforms}[1].trans.z").Get(s_TargetGroup));
        Assert.Equal(["Default", "four"], s_TargetSession.History.Log.EntriesOf(s_Asset).Select(p_E => p_E.Group));
        Assert.Empty(s_TargetSession.History.Log.ConflictsOf(s_Asset));
    }
}
