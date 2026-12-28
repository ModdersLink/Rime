using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Editor.Edits;
using RimeLib.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Modding;
using RimeLib.Serialization;
using Xunit;
using Venice = Rime.Serialization.Venice;
using Bf3 = RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition;
using Bf4 = RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition;
using Warsaw = Rime.Serialization.Warsaw;

namespace RimeLib.Tests.Modding;

/// <summary>
/// Change entries on both engines. Partitions are built in memory (there's no game data in the repo) and stored as
/// a "game file" that every test parses afresh: the editor edits one parse, the entries are applied to another.
/// Frostbite 2.0 stores them as EBX (written and read back, compared byte for byte). Frostbite 2013.2's EBX writer
/// can only write types whose layouts it has read from a game partition, and there is no BF4 data here, so its game
/// file is the partition's JSON, also a real parse that gives instances without a GUID their <c>Index</c> ids, and
/// partitions are compared as JSON.
/// </summary>
public class ChangeEntryTest
{
    internal const string c_Name = "levels/test/part";
    private static readonly AssetKey s_Asset = AssetKey.Partition(c_Name);
    internal static readonly GUID s_Partition = Guid("10000000-0000-0000-0000-000000000000");
    private static readonly GUID s_World = Guid("21000000-0000-0000-0000-000000000000");
    private static readonly GUID s_Object = Guid("22000000-0000-0000-0000-000000000000");
    private static readonly GUID s_Group = Guid("23000000-0000-0000-0000-000000000000");
    private static readonly GUID s_Spare = Guid("24000000-0000-0000-0000-000000000000");
    private static readonly GUID s_Added = Guid("25000000-0000-0000-0000-000000000000");
    private static readonly GUID s_OtherPartition = Guid("30000000-0000-0000-0000-000000000000");
    private static readonly GUID s_OtherBlueprint = Guid("31000000-0000-0000-0000-000000000000");

    public static IEnumerable<object[]> Engines => [[EngineType.Frostbite2_0], [EngineType.Frostbite2013_2]];

    // Test GUIDs differ in their first bytes: GUID(System.Guid) clears a flag bit in the last byte, so ids
    // differing only there would be one id.
    private static GUID Guid(string p_Text) => new(System.Guid.Parse(p_Text));

    /// <summary>
    /// A world part with a placed object, a static model group (one member, three transforms) and a spare object.
    /// On Frostbite 2013.2 only the world part has a GUID, as in shipped partitions; the rest are indexed.
    /// </summary>
    internal static byte[] GameFile(EngineType p_Engine)
    {
        DatabasePartitionBase s_Built;
        if (p_Engine == EngineType.Frostbite2_0)
        {
            var s_World3 = new Venice.WorldPartData { InstanceId = new DataContainerId.Guid(s_World) };
            var s_Object3 = new Venice.ReferenceObjectData { InstanceId = new DataContainerId.Guid(s_Object) };
            var s_Group3 = new Venice.StaticModelGroupEntityData { InstanceId = new DataContainerId.Guid(s_Group) };
            var s_Spare3 = new Venice.ReferenceObjectData { InstanceId = new DataContainerId.Guid(s_Spare) };
            s_Object3.BlueprintTransform.trans = new Venice.Vec3 { x = 1, y = 0.1f, z = 3 };
            s_Object3.Blueprint = new CtrRef<Venice.Blueprint>(s_OtherPartition, s_OtherBlueprint);
            var s_Member = new Venice.StaticModelGroupMemberData { InstanceCount = 3 };
            for (var i = 0; i < 3; i++)
                s_Member.InstanceTransforms.Add(new Venice.LinearTransform { trans = new Venice.Vec3 { x = i, y = 0, z = 0 } });
            s_Member.InstanceObjectVariation.AddRange([5u, 6u, 7u]);
            s_Group3.MemberDatas.Add(s_Member);
            s_World3.Objects.AddRef(new CtrRefBase(s_Partition, s_Object3.InstanceId));
            s_World3.Objects.AddRef(new CtrRefBase(s_Partition, s_Group3.InstanceId));

            var s_Bf3 = new Bf3 { Name = c_Name, PartitionGuid = s_Partition, PrimaryInstanceGuid = s_World };
            foreach (var s_Instance in new Venice.DataContainer[] { s_World3, s_Object3, s_Group3, s_Spare3 })
                s_Bf3.InstanceMap.Add(s_Instance.InstanceId, s_Instance);
            s_Built = s_Bf3;
        }
        else
        {
            var s_World4 = new Warsaw.WorldPartData { InstanceId = new DataContainerId.Guid(s_World) };
            var s_Object4 = new Warsaw.ReferenceObjectData { InstanceId = new DataContainerId.Index(1) };
            var s_Group4 = new Warsaw.StaticModelGroupEntityData { InstanceId = new DataContainerId.Index(2) };
            var s_Spare4 = new Warsaw.ReferenceObjectData { InstanceId = new DataContainerId.Index(3) };
            s_Object4.BlueprintTransform.trans = new Warsaw.Vec3 { x = 1, y = 0.1f, z = 3 };
            s_Object4.Blueprint = new CtrRef<Warsaw.Blueprint>(s_OtherPartition, s_OtherBlueprint);
            var s_Member = new Warsaw.StaticModelGroupMemberData { InstanceCount = 3 };
            for (var i = 0; i < 3; i++)
                s_Member.InstanceTransforms.Add(new Warsaw.LinearTransform { trans = new Warsaw.Vec3 { x = i, y = 0, z = 0 } });
            s_Member.InstanceObjectVariation.AddRange([5u, 6u, 7u]);
            s_Group4.MemberDatas.Add(s_Member);
            s_World4.Objects.AddRef(new CtrRefBase(s_Partition, s_Object4.InstanceId));
            s_World4.Objects.AddRef(new CtrRefBase(s_Partition, s_Group4.InstanceId));

            var s_Bf4 = new Bf4 { Name = c_Name, PartitionGuid = s_Partition, PrimaryInstanceGuid = s_World };
            foreach (var s_Instance in new DataContainerBase[] { s_World4, s_Object4, s_Group4, s_Spare4 })
                s_Bf4.InstanceMap.Add(s_Instance.InstanceId, s_Instance);
            s_Built = s_Bf4;
        }

        return Write(p_Engine, s_Built);
    }

    /// <summary>The partition as its game file: EBX for Frostbite 2.0, JSON for Frostbite 2013.2 (see the class summary).</summary>
    internal static byte[] Write(EngineType p_Engine, DatabasePartitionBase p_Partition)
    {
        if (p_Engine == EngineType.Frostbite2013_2)
            return System.Text.Encoding.UTF8.GetBytes(p_Partition.ToJsonString(Newtonsoft.Json.Formatting.Indented));
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream, Endianness.LittleEndian, false))
            EngineInterfaceRegistry.Create<IPartitionGenerator>(p_Engine).Generate(p_Partition, s_Writer);
        return s_Stream.ToArray();
    }

    internal static IContainerTypeResolver Types(EngineType p_Engine) =>
        EngineInterfaceRegistry.Create<IContainerTypeResolverFactory>(p_Engine).Create([]);

    internal static DatabasePartitionBase Read(EngineType p_Engine, byte[] p_Bytes)
    {
        var s_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(p_Engine);
        if (p_Engine == EngineType.Frostbite2013_2)
        {
            var s_Partition = s_Converter.FromJsonStream(new StringReader(System.Text.Encoding.UTF8.GetString(p_Bytes)), Types(p_Engine));
            s_Partition.Name = c_Name;
            return s_Partition;
        }
        return s_Converter.FromPartitionObject(c_Name, new BytesVariant(p_Bytes), Types(p_Engine));
    }

    // The instances by role. On Frostbite 2013.2 the indexed ones are found by type and order, as the reader numbered them.
    internal static DataContainerBase World(DatabasePartitionBase p_Partition) => p_Partition.PrimaryInstance;

    internal static DataContainerBase[] Objects(DatabasePartitionBase p_Partition) =>
        p_Partition.Instances.Where(p_I => p_I.GetType().Name == "ReferenceObjectData").OrderBy(p_I => p_I.InstanceId.ToString()).ToArray();

    internal static DataContainerBase Group(DatabasePartitionBase p_Partition) =>
        p_Partition.Instances.Single(p_I => p_I.GetType().Name == "StaticModelGroupEntityData");

    /// <summary>
    /// One of each edit the editor makes, through the undo history: sets (with a merged drag), a set inside a list
    /// element, list insert, remove and move, an added and a removed instance; plus an edit undone and one redone.
    /// </summary>
    private static UndoHistory Edit(EngineType p_Engine, DatabasePartitionBase p_Partition)
    {
        var s_History = new UndoHistory();
        var s_Object = Objects(p_Partition)[0];
        var s_Group = Group(p_Partition);
        const string c_Transforms = "MemberDatas[0].InstanceTransforms";
        const string c_Variations = "MemberDatas[0].InstanceObjectVariation";

        // A drag: three sets of one field that merge into one step and one entry.
        var s_Drag = new object();
        foreach (var s_Y in new[] { 5f, 6f, 42.25f })
            s_History.Execute(new SetValueCommand(s_Asset, s_Object, "BlueprintTransform.trans.y", s_Y) { MergeKey = s_Drag });
        s_History.Seal();
        s_History.Execute(new SetValueCommand(s_Asset, s_Object, "Excluded", true));
        s_History.Execute(new SetValueCommand(s_Asset, s_Group, $"{c_Transforms}[1].trans.y", 7.5f));

        var s_Copy = ValueCloner.Clone(FieldPath.Parse($"{c_Transforms}[2]").Get(s_Group));
        s_History.Execute(new ArrayInsertCommand(s_Asset, s_Group, c_Transforms, 0, s_Copy));
        s_History.Execute(new ArrayRemoveCommand(s_Asset, s_Group, c_Variations, 1));
        s_History.Execute(new ArrayMoveCommand(s_Asset, s_Group, c_Variations, 0, 1));

        // A new object, placed in the world part, and the spare object removed.
        var s_New = (DataContainerBase)Activator.CreateInstance(s_Object.GetType())!;
        s_New.InstanceId = new DataContainerId.Guid(s_Added);
        FieldPath.Parse("BlueprintTransform.trans.x").Set(s_New, 99f);
        s_History.Execute(new AddInstanceCommand(s_Asset, p_Partition, s_New));
        var s_RefType = FieldSlot.ElementType(FieldPath.Parse("Objects").Get(World(p_Partition))!.GetType());
        s_History.Execute(new ArrayInsertCommand(s_Asset, World(p_Partition), "Objects", 2,
            Activator.CreateInstance(s_RefType, s_Partition, s_New.InstanceId)));
        s_History.Execute(new RemoveInstanceCommand(s_Asset, p_Partition, Objects(p_Partition).Single(p_O => p_O.InstanceId.ToString() == SpareId(p_Engine))));

        // Undone and gone; undone and redone.
        s_History.Execute(new SetValueCommand(s_Asset, s_Object, "CastSunShadowEnable", false));
        s_History.Undo();
        s_History.Execute(new SetValueCommand(s_Asset, s_Group, $"{c_Transforms}[0].trans.z", 3f));
        s_History.Undo();
        s_History.Redo();
        return s_History;
    }

    private static string SpareId(EngineType p_Engine) => p_Engine == EngineType.Frostbite2_0 ? s_Spare.ToString() : "3";

    /// <summary>Record → save as text → read → apply to a fresh parse gives the same partition, byte for byte.</summary>
    [Theory, MemberData(nameof(Engines))]
    public void Recorded_Saved_Applied_GivesTheEditedPartition(EngineType p_Engine)
    {
        var s_Game = GameFile(p_Engine);
        var s_Edited = Read(p_Engine, s_Game);
        var s_History = Edit(p_Engine, s_Edited);

        var s_Changes = new PartitionChanges { Name = c_Name, PartitionGuid = s_Partition, Entries = s_History.Log.EntriesOf(s_Asset).ToList() };
        var s_Text = s_Changes.ToText();
        var s_Loaded = PartitionChanges.FromText(s_Text);
        Assert.Equal(s_Text, s_Loaded.ToText());

        var s_Fresh = Read(p_Engine, s_Game);
        var s_Result = ChangeApplier.Apply(s_Fresh, s_Loaded.Entries, Types(p_Engine));

        Assert.Empty(s_Result.Conflicts);
        Assert.Equal(Write(p_Engine, s_Edited), Write(p_Engine, s_Fresh));
    }

    /// <summary>
    /// The drag is one entry; the undone edit has none; the redone one is back. Ten entries in all: the merged
    /// set, Excluded, the set in an element, insert, remove, move, add, insert into Objects, remove instance, redone set.
    /// </summary>
    [Theory, MemberData(nameof(Engines))]
    public void Entries_FollowUndoRedoAndMerging(EngineType p_Engine)
    {
        var s_History = Edit(p_Engine, Read(p_Engine, GameFile(p_Engine)));
        var s_Entries = s_History.Log.EntriesOf(s_Asset);

        Assert.Equal(10, s_Entries.Count);
        var s_Drag = s_Entries.Single(p_E => p_E.Path == "BlueprintTransform.trans.y");
        Assert.Equal(0.1, s_Drag.Old!.ToObject<double>());
        Assert.Equal(42.25, s_Drag.New!.ToObject<double>());
        Assert.DoesNotContain(s_Entries, p_E => p_E.Path == "CastSunShadowEnable");
        Assert.Contains(s_Entries, p_E => p_E.Path == "MemberDatas[0].InstanceTransforms[0].trans.z");
        Assert.All(s_Entries, p_E => Assert.Equal("Default", p_E.Group));
        Assert.True(s_History.Log.IsPatched(s_Asset));
    }

    /// <summary>R3: on Frostbite 2013.2, instances without a GUID are named by their index in the game file.</summary>
    [Fact]
    public void IndexedInstances_AreNamedByTheirIndexInTheGameFile()
    {
        var s_History = Edit(EngineType.Frostbite2013_2, Read(EngineType.Frostbite2013_2, GameFile(EngineType.Frostbite2013_2)));
        var s_Json = s_History.Log.EntriesOf(s_Asset).Select(p_E => p_E.ToJson()).ToList();

        Assert.Contains(s_Json, p_J => (string)p_J["op"]! == "set" && p_J["instance"]!.Type == Newtonsoft.Json.Linq.JTokenType.Integer);
        Assert.Equal(s_Added.ToString(), (string)s_Json.Single(p_J => (string)p_J["op"]! == "addInstance")["instance"]!);
    }

    /// <summary>
    /// When the game file isn't what the entries were recorded against, only the entries whose checks fail are left
    /// out: a changed old value, a list shifted under an element set and an insert, and an instance id taken.
    /// </summary>
    [Theory, MemberData(nameof(Engines))]
    public void ChangedGameFile_ReportsConflicts_AndAppliesTheRest(EngineType p_Engine)
    {
        var s_Game = GameFile(p_Engine);
        var s_Entries = Edit(p_Engine, Read(p_Engine, s_Game)).Log.EntriesOf(s_Asset);

        var s_Other = Read(p_Engine, s_Game);
        var s_Object = Objects(s_Other)[0];
        var s_Group = Group(s_Other);
        FieldPath.Parse("Excluded").Set(s_Object, true);
        var s_Transforms = (IList)FieldPath.Parse("MemberDatas[0].InstanceTransforms").Get(s_Group)!;
        var s_Extra = ValueCloner.Clone(s_Transforms[0])!;
        FieldPath.Parse("trans.x").Set(s_Extra, -1f);
        s_Transforms.Insert(0, s_Extra);
        var s_Taken = (DataContainerBase)Activator.CreateInstance(s_Object.GetType())!;
        s_Taken.InstanceId = new DataContainerId.Guid(s_Added);
        s_Other.AddInstance(s_Taken);

        var s_Result = ChangeApplier.Apply(s_Other, s_Entries, Types(p_Engine));

        var s_Conflicting = s_Result.Conflicts.Select(p_C => $"{p_C.Entry.Operation} {p_C.Entry.Path}").ToList();
        Assert.Contains("Set Excluded", s_Conflicting);
        Assert.Contains("Set MemberDatas[0].InstanceTransforms[1].trans.y", s_Conflicting);
        Assert.Contains("Insert MemberDatas[0].InstanceTransforms", s_Conflicting);
        Assert.Contains("AddInstance ", s_Conflicting);
        Assert.Contains(s_Result.Applied, p_E => p_E.Path == "BlueprintTransform.trans.y");
        Assert.Contains(s_Result.Applied, p_E => p_E.Path == "MemberDatas[0].InstanceObjectVariation");
        Assert.Equal(42.25f, (float)FieldPath.Parse("BlueprintTransform.trans.y").Get(s_Object)!);
        Assert.Equal(s_Entries.Count, s_Result.Applied.Count + s_Result.Conflicts.Count);
    }

    /// <summary>No changes: the fresh parse writes the game file back byte for byte (EBX on 2.0, JSON on 2013.2).</summary>
    [Theory, MemberData(nameof(Engines))]
    public void NoChanges_RebuildIsByteIdentical(EngineType p_Engine)
    {
        var s_Game = GameFile(p_Engine);
        var s_Fresh = Read(p_Engine, s_Game);

        var s_Result = ChangeApplier.Apply(s_Fresh, [], Types(p_Engine));

        Assert.Empty(s_Result.Applied);
        Assert.Equal(s_Game, Write(p_Engine, s_Fresh));
    }

    /// <summary>Floats compare exactly whether encoded from memory or read back from text (0.1f is 0.10000000149… as a double).</summary>
    [Fact]
    public void Values_CompareTheSame_FromMemoryAndFromText()
    {
        var s_Encoded = ChangeValues.Encode(new Venice.Vec3 { x = 0.1f, y = 1, z = -2.5f });
        var s_Read = ChangeValues.Parse(s_Encoded.ToString());

        Assert.True(ChangeValues.Same(s_Encoded, s_Read));
        Assert.Equal(0.1f, ((Venice.Vec3)ChangeValues.Decode(s_Read, typeof(Venice.Vec3))!).x);
    }

    /// <summary>A neighbour that is a null reference and one that doesn't exist (a list end) stay distinct in the file.</summary>
    [Fact]
    public void NullNeighbour_IsNotAMissingNeighbour()
    {
        var s_Entry = ChangeEntry.Insert(new DataContainerId.Index(1), "Objects", 1, ChangeValues.Encode(null), ChangeValues.Encode(null), null);

        var s_Read = ChangeEntry.FromJson((Newtonsoft.Json.Linq.JObject)ChangeValues.Parse(s_Entry.ToJson().ToString()));

        Assert.NotNull(s_Read.Before);
        Assert.Equal(Newtonsoft.Json.Linq.JTokenType.Null, s_Read.Before!.Type);
        Assert.Null(s_Read.After);
    }

    /// <summary>Written bytes, readable like a mounted partition.</summary>
    internal sealed class BytesVariant(byte[] p_Data) : IObjectVariant
    {
        public bool Cas => false;
        public RimeReader GetReader() => new(new MemoryStream(p_Data, false));
        public long GetSize() => p_Data.Length;
        public Sha1? GetSha1() => null;
        public string GetContainedSuperbundle() => "";
        public string? GetContainedBundle() => null;
    }
}
