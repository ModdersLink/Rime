using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using RimeLib.Content.Mounting;
using RimeLib.Editor.Edits;
using RimeLib.Editor.Projects;
using RimeLib.Editor.Sessions;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Modding;
using RimeLib.Serialization;
using RimeLib.Tests.Modding;
using RimeLib.Texture;
using RimeLib.Texture.Images;
using Xunit;

namespace RimeLib.Tests.Editor;

/// <summary>
/// Phase 5: a game's changes saved in a project and opened again. Sessions run on an in-memory mounter holding one
/// Frostbite 2.0 partition (EBX built by <see cref="ChangeEntryTest.GameFile"/>), so the real parse, apply and
/// write paths run without a game install.
/// </summary>
public sealed class ProjectChangesTest : IDisposable
{
    private const EngineType c_Engine = EngineType.Frostbite2_0;
    private const string c_Name = ChangeEntryTest.c_Name;
    private const string c_Transforms = "MemberDatas[0].InstanceTransforms";
    private static readonly AssetKey s_Asset = AssetKey.Partition(c_Name);
    private readonly string m_Root = Path.Combine(Path.GetTempPath(), "rime-project-" + Guid.NewGuid().ToString("N"));
    private readonly Project m_Project;

    public ProjectChangesTest()
    {
        Directory.CreateDirectory(m_Root);
        m_Project = Project.Create(m_Root, "Mod");
    }

    public void Dispose() => Directory.Delete(m_Root, true);

    /// <summary>A session on a game holding the one partition, with the project's saved changes attached.</summary>
    private (GameSession Session, ProjectGameEntry Entry) Open(byte[]? p_GameFile = null)
    {
        var s_Mounter = InMemoryMounter.Create(new Dictionary<string, byte[]> { [c_Name] = p_GameFile ?? ChangeEntryTest.GameFile(c_Engine) });
        var s_Session = new GameSession(new GameSessionOptions(m_Root, c_Engine), s_Mounter, ChangeEntryTest.Types(c_Engine));
        s_Session.AttachStore(new ChangeStore(m_Project.Folder, "bf3"));
        var s_Entry = new ProjectGameEntry(new ProjectGame { Alias = "bf3", Name = "BF3", Engine = c_Engine }, new ProjectGameUser()) { Session = s_Session };
        return (s_Session, s_Entry);
    }

    private string ChangesFile => ChangeStore.PathOf(Path.Combine(m_Project.Folder, "changes", "bf3"), c_Name, ChangeStore.ChangesExtension);

    /// <summary>Edits the partition: a set, a set inside a list element, and an insert into the same list.</summary>
    private static DatabasePartitionBase Edit(GameSession p_Session)
    {
        var s_Partition = p_Session.EditPartition(c_Name)!;
        var s_Object = ChangeEntryTest.Objects(s_Partition)[0];
        var s_Group = ChangeEntryTest.Group(s_Partition);
        p_Session.History.Execute(new SetValueCommand(s_Asset, s_Object, "Excluded", true));
        p_Session.History.Execute(new ArrayInsertCommand(s_Asset, s_Group, c_Transforms, 0,
            ValueCloner.Clone(FieldPath.Parse($"{c_Transforms}[2]").Get(s_Group))));
        p_Session.History.Execute(new SetValueCommand(s_Asset, s_Group, $"{c_Transforms}[0].trans.z", 4f));
        return s_Partition;
    }

    [Fact]
    public void Saved_ThenOpened_AppliesTheChangesWhenThePartitionIsFirstParsed()
    {
        var (s_Session, s_Entry) = Open();
        var s_Edited = Edit(s_Session);
        Assert.True(s_Session.History.Tracker.HasUnsaved);

        m_Project.SaveChanges(s_Entry);

        Assert.True(File.Exists(ChangesFile));
        Assert.False(s_Session.History.Tracker.HasUnsaved);

        var (s_Reopened, _) = Open();
        Assert.Empty(s_Reopened.History.Log.KnownAssets);          // lazily: nothing read yet
        var s_Applied = s_Reopened.TryGetPartition(c_Name)!;
        Assert.Equal(3, s_Reopened.History.Log.EntriesOf(s_Asset).Count);
        Assert.Empty(s_Reopened.History.Log.ConflictsOf(s_Asset));
        Assert.True(s_Reopened.IsPinned(c_Name));
        Assert.False(s_Reopened.History.Tracker.HasUnsaved);
        Assert.Equal(ChangeEntryTest.Write(c_Engine, s_Edited), ChangeEntryTest.Write(c_Engine, s_Applied));
    }

    /// <summary>Saving again without changes rewrites nothing (the files keep their bytes and times).</summary>
    [Fact]
    public void SavingWithoutChanges_WritesNothing()
    {
        var (s_Session, s_Entry) = Open();
        Edit(s_Session);
        m_Project.SaveChanges(s_Entry);
        var s_Text = File.ReadAllText(ChangesFile);
        var s_Time = File.GetLastWriteTimeUtc(ChangesFile);

        var (s_Reopened, s_ReEntry) = Open();
        s_Reopened.TryGetPartition(c_Name);
        System.Threading.Thread.Sleep(20);
        m_Project.SaveChanges(s_ReEntry);

        Assert.Equal(s_Text, File.ReadAllText(ChangesFile));
        Assert.Equal(s_Time, File.GetLastWriteTimeUtc(ChangesFile));
        Assert.DoesNotContain("\r", s_Text);
        Assert.EndsWith("\n", s_Text);
    }

    /// <summary>Entries that no longer apply on open are kept (saved back unchanged) and listed as conflicts.</summary>
    [Fact]
    public void ADifferentGame_ListsConflicts_AndKeepsThemInTheFile()
    {
        var (s_Session, s_Entry) = Open();
        Edit(s_Session);
        m_Project.SaveChanges(s_Entry);
        var s_Text = File.ReadAllText(ChangesFile);

        // The "game" now has the object already excluded: the Excluded entry's old value doesn't match.
        var s_Changed = ChangeEntryTest.Read(c_Engine, ChangeEntryTest.GameFile(c_Engine));
        FieldPath.Parse("Excluded").Set(ChangeEntryTest.Objects(s_Changed)[0], true);
        var (s_Reopened, s_ReEntry) = Open(ChangeEntryTest.Write(c_Engine, s_Changed));
        s_Reopened.TryGetPartition(c_Name);

        var s_Conflict = Assert.Single(s_Reopened.History.Log.ConflictsOf(s_Asset));
        Assert.Equal("Excluded", s_Conflict.Path);

        // A later edit of the same field doesn't merge into the conflicting entry.
        var s_Object = ChangeEntryTest.Objects(s_Reopened.EditPartition(c_Name)!)[0];
        s_Reopened.History.Execute(new SetValueCommand(s_Asset, s_Object, "Excluded", false));
        s_Reopened.History.Undo();
        m_Project.SaveChanges(s_ReEntry);
        Assert.Equal(s_Text, File.ReadAllText(ChangesFile));
    }

    /// <summary>Reverting an entry rebuilds the partition from the game plus the rest, in place; undo brings it back.</summary>
    [Fact]
    public void Revert_IsExact_InPlace_AndUndoable()
    {
        var (s_Session, _) = Open();
        var s_Partition = Edit(s_Session);
        var s_Object = ChangeEntryTest.Objects(s_Partition)[0];
        var s_Edited = ChangeEntryTest.Write(c_Engine, s_Partition);

        s_Session.History.Execute(s_Session.CreateRevert(c_Name, p_E => p_E.Path == "Excluded", "Revert Excluded"));

        Assert.False((bool)FieldPath.Parse("Excluded").Get(s_Object)!);
        Assert.Same(s_Object, ChangeEntryTest.Objects(s_Partition)[0]);
        Assert.Equal(2, s_Session.History.Log.EntriesOf(s_Asset).Count);

        s_Session.History.Undo();
        Assert.Equal(s_Edited, ChangeEntryTest.Write(c_Engine, s_Partition));
        Assert.Equal(3, s_Session.History.Log.EntriesOf(s_Asset).Count);

        // Reverting everything gives the game's own partition and no entries.
        s_Session.History.Execute(s_Session.CreateRevert(c_Name, _ => true, "Revert all"));
        Assert.Equal(ChangeEntryTest.Write(c_Engine, s_Session.ParseGamePartition(c_Name)), ChangeEntryTest.Write(c_Engine, s_Partition));
        Assert.False(s_Session.History.Log.IsPatched(s_Asset));
    }

    /// <summary>A revert that would leave a dependent entry unappliable is refused, naming it.</summary>
    [Fact]
    public void Revert_OfAnEntryOthersDependOn_IsRefused()
    {
        var (s_Session, _) = Open();
        Edit(s_Session);

        var s_Blocked = Assert.Throws<RevertBlockedException>(() =>
            s_Session.CreateRevert(c_Name, p_E => p_E.Operation == ChangeOperation.Insert, "Revert insert"));
        Assert.Contains(s_Blocked.Dependents, p_C => p_C.Entry.Path == $"{c_Transforms}[0].trans.z");

        s_Session.History.Execute(s_Session.CreateRevert(c_Name,
            p_E => s_Blocked.Dependents.Any(p_D => p_D.Entry == p_E) || p_E.Operation == ChangeOperation.Insert, "Revert insert and dependents"));
        Assert.Single(s_Session.History.Log.EntriesOf(s_Asset));
    }

    [Fact]
    public void MoveToGroup_IsAStep_AndSaved()
    {
        var (s_Session, s_Entry) = Open();
        Edit(s_Session);
        var s_Log = s_Session.History.Log;
        var s_Entries = s_Log.EntriesOf(s_Asset);
        s_Session.History.Execute(new RegroupCommand(s_Asset, AssetChangeState.Game, s_Entries,
            new HashSet<ChangeEntry>(s_Entries.Where(p_E => p_E.Path == "Excluded"), ReferenceEqualityComparer.Instance), "Objects"));

        Assert.Equal("Objects", s_Log.EntriesOf(s_Asset).Single(p_E => p_E.Path == "Excluded").Group);
        m_Project.SaveChanges(s_Entry);
        Assert.Contains("\"group\": \"Objects\"", File.ReadAllText(ChangesFile));

        s_Session.History.Undo();
        Assert.All(s_Log.EntriesOf(s_Asset), p_E => Assert.Equal("Default", p_E.Group));
        Assert.True(s_Session.History.Tracker.HasUnsaved);
    }

    /// <summary>An added partition is saved whole; a removed game partition as a mark; both come back on open.</summary>
    [Fact]
    public void AddedAndRemovedPartitions_AreSaved_AndOpenedAgain()
    {
        var (s_Session, s_Entry) = Open();
        var s_New = ChangeEntryTest.Read(c_Engine, ChangeEntryTest.GameFile(c_Engine));
        s_New.Name = "levels/test/added";
        s_New.PartitionGuid = new GUID(Guid.Parse("40000000-0000-0000-0000-000000000000"));
        s_Session.History.Execute(new AddPartitionCommand(s_Session, s_New));
        s_Session.History.Execute(new RemovePartitionCommand(s_Session, c_Name));

        Assert.Null(s_Session.TryGetPartition(c_Name));
        Assert.Same(s_New, s_Session.TryGetPartition("levels/test/added"));
        m_Project.SaveChanges(s_Entry);

        var (s_Reopened, _) = Open();
        Assert.True(s_Reopened.IsRemoved(c_Name));
        Assert.Null(s_Reopened.TryGetPartition(c_Name));
        var s_Added = s_Reopened.TryGetPartition("levels/test/added")!;
        Assert.Equal(s_New.ToJsonString(), s_Added.ToJsonString());
        Assert.Equal(AssetChangeState.Added, s_Reopened.History.Log.StateOf(AssetKey.Partition("levels/test/added")));

        // Undoing both and saving leaves no files behind.
        s_Session.History.Undo();
        s_Session.History.Undo();
        Assert.NotNull(s_Session.TryGetPartition(c_Name));
        m_Project.SaveChanges(s_Entry);
        Assert.False(Directory.Exists(Path.Combine(m_Project.Folder, "assets", "bf3")) && Directory.EnumerateFiles(Path.Combine(m_Project.Folder, "assets", "bf3"), "*", SearchOption.AllDirectories).Any());
        Assert.False(Directory.Exists(Path.Combine(m_Project.Folder, "changes", "bf3")) && Directory.EnumerateFiles(Path.Combine(m_Project.Folder, "changes", "bf3"), "*", SearchOption.AllDirectories).Any());
    }

    /// <summary>Added and removed partitions belong to the group they were added or removed in, and move as a whole.</summary>
    [Fact]
    public void AddedAndRemovedPartitions_BelongToAGroup()
    {
        var (s_Session, s_Entry) = Open();
        var s_Log = s_Session.History.Log;
        var s_New = ChangeEntryTest.Read(c_Engine, ChangeEntryTest.GameFile(c_Engine));
        s_New.Name = "levels/test/added";
        s_New.PartitionGuid = new GUID(Guid.Parse("40000000-0000-0000-0000-000000000000"));
        var s_AddedKey = AssetKey.Partition(s_New.Name);

        s_Log.ActiveGroup = "Props";
        s_Session.History.Execute(new AddPartitionCommand(s_Session, s_New));
        s_Log.ActiveGroup = "Cleanup";
        s_Session.History.Execute(new RemovePartitionCommand(s_Session, c_Name));
        Assert.Equal("Props", s_Log.GroupOf(s_AddedKey));
        Assert.Equal("Cleanup", s_Log.GroupOf(s_Asset));

        // Moving the added partition is a step; undoing it moves it back.
        s_Session.History.Execute(new RegroupCommand(s_AddedKey, AssetChangeState.Added, [], new HashSet<ChangeEntry>(), "Cleanup", "Cleanup"));
        Assert.Equal("Cleanup", s_Log.GroupOf(s_AddedKey));
        s_Session.History.Undo();
        Assert.Equal("Props", s_Log.GroupOf(s_AddedKey));
        Assert.Equal(AssetChangeState.Added, s_Log.StateOf(s_AddedKey));

        m_Project.SaveChanges(s_Entry);
        var (s_Reopened, _) = Open();
        Assert.Equal("Props", s_Reopened.History.Log.GroupOf(s_AddedKey));
        Assert.Equal("Cleanup", s_Reopened.History.Log.GroupOf(s_Asset));
        Assert.Null(s_Reopened.History.Log.GroupOf(AssetKey.Partition("levels/test/other")));
    }

    [Fact]
    public void Fingerprint_FollowsTheLayoutFiles()
    {
        var s_Game = Path.Combine(m_Root, "game");
        Assert.Null(GameFingerprint.Compute(s_Game));
        Directory.CreateDirectory(Path.Combine(s_Game, "Data"));
        Directory.CreateDirectory(Path.Combine(s_Game, "Update", "Patch", "Data"));
        File.WriteAllBytes(Path.Combine(s_Game, "Data", "layout.toc"), [1, 2, 3]);
        File.WriteAllBytes(Path.Combine(s_Game, "Data", "cas_01.cas"), [9]);

        var s_First = GameFingerprint.Compute(s_Game);
        File.WriteAllBytes(Path.Combine(s_Game, "Data", "cas_01.cas"), [8]);
        Assert.Equal(s_First, GameFingerprint.Compute(s_Game));
        File.WriteAllBytes(Path.Combine(s_Game, "Update", "Patch", "Data", "layout.toc"), [4]);
        Assert.NotEqual(s_First, GameFingerprint.Compute(s_Game));
        Assert.StartsWith("sha256:", s_First);
    }

    /// <summary>Generation defaults decided 2026-12-14: non-CAS, changes outside the level refused.</summary>
    [Fact]
    public void NewProjects_HaveTheBuildDefaults_AndADefaultGroup()
    {
        Assert.False(m_Project.File.Build.Cas);
        Assert.False(m_Project.File.Build.CopyOutsideChanges);
        Assert.Equal("Default", m_Project.ActiveGroup);
        Assert.True(File.Exists(Path.Combine(m_Project.Folder, ".gitattributes")));

        m_Project.AddGroup("Objects");
        m_Project.SetActiveGroup("Objects");
        var s_Reopened = Project.Open(m_Project.FilePath);
        Assert.Equal(["Default", "Objects"], s_Reopened.File.Groups.Select(p_G => p_G.Name));
        Assert.Equal("Objects", s_Reopened.ActiveGroup);
        Assert.False(s_Reopened.File.Build.CopyOutsideChanges);
    }

    [Theory]
    [InlineData("Warsaw", true)]
    [InlineData("Jupiter", false)]
    public void ASessionsCodecs_KnowTheFormatsOfItsGame(string p_Game, bool p_HasSharedExponent)
    {
        var s_Session = new GameSession(new GameSessionOptions(m_Root, EngineType.Frostbite2013_2), InMemoryMounter.Create([]),
            GameTypes.In(Assembly.Load($"RimeLib.Serialization.{p_Game}")));
        Assert.Equal(p_HasSharedExponent, s_Session.GetEngineInterface<ITextureCodec>()!.Formats.Contains(TexturePixelFormat.R9G9B9E5F));
    }

    /// <summary>A mounter over partitions held in memory: only what a session needs to parse them.</summary>
    public class InMemoryMounter : DispatchProxy
    {
        private Dictionary<string, byte[]> m_Partitions = new(StringComparer.OrdinalIgnoreCase);

        public static IEngineMounter Create(Dictionary<string, byte[]> p_Partitions)
        {
            var s_Mounter = Create<IEngineMounter, InMemoryMounter>();
            ((InMemoryMounter)(object)s_Mounter).m_Partitions = new Dictionary<string, byte[]>(p_Partitions, StringComparer.OrdinalIgnoreCase);
            return s_Mounter;
        }

        protected override object? Invoke(MethodInfo? p_Method, object?[]? p_Args)
        {
            switch (p_Method!.Name)
            {
                case "add_Mounted" or "remove_Mounted":
                    return null;
                case "GetEngineType":
                    return c_Engine;
                case "TryGetPartition" when p_Args![0] is string s_Name:
                    var s_Found = m_Partitions.TryGetValue(s_Name, out var s_Bytes);
                    p_Args[1] = s_Found ? new Mounted(new ChangeEntryTest.BytesVariant(s_Bytes!)) : null;
                    return s_Found;
            }

            if (p_Method.ReturnType.IsGenericType && p_Method.ReturnType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                return Array.CreateInstance(p_Method.ReturnType.GetGenericArguments()[0], 0);
            throw new NotSupportedException($"The in-memory mounter has no {p_Method.Name}.");
        }

        private sealed class Mounted(IObjectVariant p_Variant) : IMountedObject
        {
            public IEnumerable<IObjectVariant> Variants => [p_Variant];
            public IObjectVariant FirstVariant => p_Variant;
            public string OriginalName => "";
        }
    }
}
