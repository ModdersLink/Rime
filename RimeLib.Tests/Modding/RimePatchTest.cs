extern alias Venice;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Modding;
using Newtonsoft.Json.Linq;
using RimeLib.Serialization;
using Xunit;

namespace RimeLib.Tests.Modding;

/// <summary>
/// Phase 6: the <c>.rimepatch</c> file and <see cref="PatchApplier"/>, on the Frostbite 2.0 test partition of
/// <see cref="ChangeEntryTest"/> (no game install).
/// </summary>
public sealed class RimePatchTest
{
    private const EngineType c_Engine = EngineType.Frostbite2_0;
    private const string c_Name = ChangeEntryTest.c_Name;
    private const string c_Z = "BlueprintTransform.trans.z";
    private static readonly byte[] s_Game = ChangeEntryTest.GameFile(c_Engine);

    private static DatabasePartitionBase Vanilla() => ChangeEntryTest.Read(c_Engine, s_Game);

    private static PatchApplier Applier(string? p_Fingerprint = "sha256:game") => new(c_Engine,
        p_Name => string.Equals(p_Name, c_Name, StringComparison.OrdinalIgnoreCase) ? Vanilla() : null,
        (p_Name, p_Json) =>
        {
            var s_Partition = EngineInterfaceRegistry.Create<IPartitionConverter>(c_Engine).FromJsonStream(new StringReader(p_Json), ChangeEntryTest.Types(c_Engine));
            s_Partition.Name = p_Name;
            return s_Partition;
        },
        ChangeEntryTest.Types(c_Engine), p_Fingerprint);

    private static DataContainerId ObjectId => ChangeEntryTest.Objects(Vanilla())[0].InstanceId;

    /// <summary>A set of the object's z, recorded against <paramref name="p_Old"/> (the game's 3 by default).</summary>
    private static ChangeEntry SetZ(float p_New, float p_Old = 3) =>
        ChangeEntry.Set(ObjectId, c_Z, ChangeValues.Encode(p_Old), ChangeValues.Encode(p_New), null);

    private static RimePatch Patch(string p_Id, int p_Version = 1, string? p_Fingerprint = "sha256:game", params PatchRequirement[] p_Requires) => new()
    {
        Manifest = new RimePatchManifest
        {
            Id = p_Id, Name = p_Id, Version = p_Version, Engine = c_Engine, Fingerprint = p_Fingerprint,
            Groups = [p_Id], Requires = p_Requires.ToList(),
        },
    };

    private static RimePatch WithChanges(RimePatch p_Patch, params ChangeEntry[] p_Entries)
    {
        p_Patch.Changes[c_Name] = new PartitionChanges { Name = c_Name, PartitionGuid = ChangeEntryTest.s_Partition, Entries = p_Entries.ToList() };
        return p_Patch;
    }

    private static object? Z(DatabasePartitionBase p_Partition) =>
        FieldPath.Parse(c_Z).Get(p_Partition.Instances.Single(p_I => p_I.InstanceId.Equals(ObjectId)));

    [Fact]
    public void Written_ThenRead_IsTheSame_AndTheSameBytesEveryTime()
    {
        var s_Patch = WithChanges(new RimePatch
        {
            Manifest = new RimePatchManifest
            {
                Id = "props", Name = "props", Version = 3, Engine = c_Engine, Game = "Venice", Fingerprint = "sha256:game",
                Groups = ["props"], Requires = [new PatchRequirement("base", 2)],
            },
        }, SetZ(4));
        s_Patch.Removed["levels/test/gone"] = ChangeEntryTest.s_Partition;
        s_Patch.Added["levels/test/added"] = Vanilla().ToJsonString(Newtonsoft.Json.Formatting.Indented);

        var s_First = new MemoryStream();
        s_Patch.Write(s_First);
        var s_Second = new MemoryStream();
        s_Patch.Write(s_Second);
        Assert.Equal(s_First.ToArray(), s_Second.ToArray());

        var s_Read = RimePatch.Read(new MemoryStream(s_First.ToArray()));
        Assert.Equal("props", s_Read.Manifest.Id);
        Assert.Equal(3, s_Read.Manifest.Version);
        Assert.Equal(c_Engine, s_Read.Manifest.Engine);
        Assert.Equal("Venice", s_Read.Manifest.Game);
        Assert.Equal("base >= 2", s_Read.Manifest.Requires.Single().ToString());
        Assert.Equal(s_Patch.Changes[c_Name].ToText(), s_Read.Changes[c_Name].ToText());
        Assert.Equal(ChangeEntryTest.s_Partition, s_Read.Removed["levels/test/gone"]);
        Assert.True(s_Read.Added.ContainsKey("levels/test/added"));
    }

    [Fact]
    public void Reading_RefusesFilesItDoesntKnow()
    {
        var s_Stream = new MemoryStream();
        WithChanges(Patch("props"), SetZ(4)).Write(s_Stream);
        using (var s_Zip = new System.IO.Compression.ZipArchive(s_Stream, System.IO.Compression.ZipArchiveMode.Update, true))
            using (var s_Writer = new StreamWriter(s_Zip.CreateEntry("scripts/run.lua").Open()))
                s_Writer.Write("--");

        s_Stream.Position = 0;
        Assert.Throws<InvalidDataException>(() => RimePatch.Read(s_Stream));
    }

    [Fact]
    public void OnePatch_Applies_AndItsEffectiveEntriesGiveTheSamePartition()
    {
        var s_Result = Applier().Apply([WithChanges(Patch("props"), SetZ(4))]);

        Assert.Empty(s_Result.Problems);
        Assert.Equal(4f, Z(s_Result.Patched[c_Name]));
        Assert.All(s_Result.Effective[c_Name], p_E => Assert.Equal("props", p_E.Group));

        var s_Replayed = Vanilla();
        Assert.False(ChangeApplier.Apply(s_Replayed, s_Result.Effective[c_Name], ChangeEntryTest.Types(c_Engine)).HasConflicts);
        Assert.Equal(s_Result.Patched[c_Name].ToJsonString(), s_Replayed.ToJsonString());
    }

    /// <summary>Two patches set the same field: the later one wins, is reported, and its effective entry is rebased.</summary>
    [Fact]
    public void StackedPatches_TheLaterWins_AndTheResultReplaysWithoutConflicts()
    {
        var s_Result = Applier().Apply([WithChanges(Patch("a"), SetZ(4)), WithChanges(Patch("b"), SetZ(7))]);

        Assert.Equal(7f, Z(s_Result.Patched[c_Name]));
        var s_Override = Assert.Single(s_Result.Problems);
        Assert.Equal(PatchProblemKind.Override, s_Override.Kind);
        Assert.Equal("b", s_Override.Patch);
        Assert.Contains("overrides a", s_Override.Message);

        var s_Replayed = Vanilla();
        Assert.False(ChangeApplier.Apply(s_Replayed, s_Result.Effective[c_Name], ChangeEntryTest.Types(c_Engine)).HasConflicts);
        Assert.Equal(7f, Z(s_Replayed));
    }

    /// <summary>A set whose old value matches neither the game nor an earlier patch is a conflict, not an override.</summary>
    [Fact]
    public void AnEntryThatMatchesNothing_IsAConflict()
    {
        var s_Result = Applier().Apply([WithChanges(Patch("a"), SetZ(4, p_Old: 9))]);

        Assert.Equal(PatchProblemKind.Conflict, Assert.Single(s_Result.Problems).Kind);
        Assert.False(s_Result.Patched.ContainsKey(c_Name));
        Assert.False(s_Result.Effective.ContainsKey(c_Name));
    }

    /// <summary>Another game build (the Russian copy, say) is a warning; a partition with another GUID is a conflict.</summary>
    [Fact]
    public void AnotherBuild_IsAWarning_ButAnotherPartitionGuidIsAConflict()
    {
        var s_Result = Applier("sha256:russian").Apply([WithChanges(Patch("a"), SetZ(4))]);
        Assert.Equal(PatchProblemKind.Warning, Assert.Single(s_Result.Problems).Kind);
        Assert.Equal(4f, Z(s_Result.Patched[c_Name]));

        var s_Other = Patch("b");
        s_Other.Changes[c_Name] = new PartitionChanges { Name = c_Name, PartitionGuid = new GUID(Guid.NewGuid()), Entries = [SetZ(4)] };
        var s_Moved = Applier().Apply([s_Other]);
        Assert.Contains("GUID", Assert.Single(s_Moved.Problems).Message);
        Assert.Empty(s_Moved.Patched);
    }

    [Fact]
    public void AManifestWithoutAGame_ReadsAsNoneStated()
    {
        var s_Json = Patch("old").Manifest.ToJson();
        s_Json.Remove("game");

        Assert.Null(RimePatchManifest.FromJson(s_Json).Game);
    }

    private static RimePatch ForGame(string p_Id, string? p_Game) => new()
    {
        Manifest = new RimePatchManifest { Id = p_Id, Name = p_Id, Engine = c_Engine, Game = p_Game, Groups = [p_Id] },
    };

    [Fact]
    public void APatchForAnotherGameOfTheEngine_IsRefused()
    {
        var s_Venice = RimeLib.Serialization.Types.GameTypes.FromAssembly(typeof(Venice::fb.RigidMeshAsset).Assembly);
        var s_Applier = new PatchApplier(c_Engine, _ => null, (_, _) => throw new InvalidOperationException(), s_Venice, null);

        var s_Result = s_Applier.Apply([ForGame("other", "Warsaw"), ForGame("own", "Venice"), ForGame("unstated", null)]);

        Assert.Contains(s_Result.Problems, p_P => p_P.Kind == PatchProblemKind.Error && p_P.Message.Contains("made for Warsaw, not Venice"));
        Assert.Equal(["own", "unstated"], s_Result.Applied.Select(p_A => p_A.Id));
    }

    [Fact]
    public void TheGeneratorsGame_IsTheOneNamed_ElseThePatchesStated()
    {
        Assert.Equal("Venice", LevelGenerator.GameOf(null, [ForGame("a", null), ForGame("b", "Venice")]));
        Assert.Equal("Venice", LevelGenerator.GameOf("Venice", [ForGame("a", "venice")]));
        Assert.Null(LevelGenerator.GameOf(null, [ForGame("a", null)]));
        Assert.Throws<ArgumentException>(() => LevelGenerator.GameOf("Venice", [ForGame("a", "Warsaw")]));
        Assert.Throws<ArgumentException>(() => LevelGenerator.GameOf(null, [ForGame("a", "Venice"), ForGame("b", "Havana")]));
    }

    [Fact]
    public void Requires_MustBeAppliedBefore_AtThatVersion()
    {
        var s_Needs = WithChanges(Patch("b", 1, "sha256:game", new PatchRequirement("a", 2)), SetZ(7));

        var s_Alone = Applier().Apply([s_Needs]);
        Assert.True(s_Alone.HasErrors);
        Assert.Empty(s_Alone.Patched);

        var s_Old = Applier().Apply([WithChanges(Patch("a", 1), SetZ(4)), s_Needs]);
        Assert.Contains(s_Old.Problems, p_P => p_P.Kind == PatchProblemKind.Error && p_P.Message.Contains("version 1"));

        var s_Met = Applier().Apply([WithChanges(Patch("a", 2), SetZ(4)), s_Needs]);
        Assert.False(s_Met.HasErrors);
        Assert.Equal(["a", "b"], s_Met.Applied.Select(p_A => p_A.Id));
    }

    [Fact]
    public void Removing_WhatAnEarlierPatchChanged_Overrides_ButChangingWhatOneRemoved_Conflicts()
    {
        var s_Remove = Patch("cleanup");
        s_Remove.Removed[c_Name] = ChangeEntryTest.s_Partition;

        var s_Removed = Applier().Apply([WithChanges(Patch("a"), SetZ(4)), s_Remove]);
        Assert.Equal(PatchProblemKind.Override, Assert.Single(s_Removed.Problems).Kind);
        Assert.Empty(s_Removed.Patched);
        Assert.Equal("cleanup", s_Removed.Removed[c_Name].Patch);

        var s_Changed = Applier().Apply([s_Remove, WithChanges(Patch("a"), SetZ(4))]);
        Assert.Equal(PatchProblemKind.Conflict, Assert.Single(s_Changed.Problems).Kind);
        Assert.True(s_Changed.Removed.ContainsKey(c_Name));
    }

    /// <summary>A reference to an instance or partition another group added is a dependency on that group.</summary>
    [Fact]
    public void Export_FindsReferencesToWhatOtherGroupsAdded()
    {
        var s_Instance = new DataContainerId.Guid(new GUID(Guid.Parse("50000000-0000-0000-0000-000000000000")));
        var s_AddedGuid = new GUID(Guid.Parse("40000000-0000-0000-0000-000000000000"));
        JToken Reference(GUID p_Partition, DataContainerId p_Id) =>
            ChangeValues.Encode(new CtrRefBase(p_Partition, p_Id));

        var s_Source = new ExportSource();
        s_Source.Changes[c_Name] = new PartitionChanges
        {
            Name = c_Name, PartitionGuid = ChangeEntryTest.s_Partition,
            Entries =
            [
                ChangeEntry.AddInstance(s_Instance, new JObject { ["$type"] = "ReferenceObjectData" }).WithGroup("A"),
                ChangeEntry.Set(ObjectId, "Blueprint", JValue.CreateNull(), Reference(ChangeEntryTest.s_Partition, s_Instance), null).WithGroup("B"),
                ChangeEntry.Set(ObjectId, "BlueprintTransform.trans.x", ChangeValues.Encode(1f), ChangeValues.Encode(2f), null).WithGroup("C"),
            ],
        };
        var s_AddedJson = new JObject { ["PartitionGuid"] = s_AddedGuid.ToString(), ["Instances"] = new JArray() }.ToString();
        s_Source.Added["levels/test/added"] = (s_AddedJson, s_AddedGuid, "A", null);
        var s_Pointer = new JObject { ["PartitionGuid"] = Guid.NewGuid().ToString(), ["Ref"] = Reference(s_AddedGuid, s_Instance) }.ToString();
        s_Source.Added["levels/test/pointer"] = (s_Pointer, new GUID(Guid.NewGuid()), "D", null);

        var s_B = PatchExporter.Plan(s_Source, new HashSet<string> { "B" });
        var s_Needs = Assert.Single(s_B.Missing);
        Assert.Equal("A", s_Needs.On.Group);
        Assert.Contains("which it adds", s_Needs.Why);
        Assert.Equal(2, s_B.Closure.Count);

        Assert.True(PatchExporter.Plan(s_Source, new HashSet<string> { "C" }).IsComplete);
        Assert.Equal(ExportItemKind.Added, Assert.Single(PatchExporter.Plan(s_Source, new HashSet<string> { "D" }).Missing).On.Kind);

        var s_Patch = PatchExporter.Build(s_Source, s_B.Closure, Patch("b").Manifest);
        Assert.Equal(["A", "B"], s_Patch.Changes[c_Name].Entries.Select(p_E => p_E.Group));
    }

    [Fact]
    public void AddedPartitions_AreRead_AndAddingOneTheGameHas_Conflicts()
    {
        var s_Json = Vanilla().ToJsonString(Newtonsoft.Json.Formatting.Indented);
        var s_Adds = Patch("props");
        s_Adds.Added["levels/test/added"] = s_Json;
        s_Adds.Added[c_Name] = s_Json;

        var s_Result = Applier().Apply([s_Adds]);
        Assert.Equal("levels/test/added", s_Result.Added["levels/test/added"].Partition.Name);
        Assert.Equal("props", s_Result.Added["levels/test/added"].Patch);
        Assert.Contains("already has", Assert.Single(s_Result.Problems).Message);
    }
}
