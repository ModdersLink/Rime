using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using RimeLib.Cmd;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using Xunit;
using Bf3 = RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition;
using Bf4 = RimeLib.Serialization.Frostbite2013_2.Ebx.DatabasePartition;

namespace RimeLib.Tests.Cmd;

/// <summary>What <see cref="LevelPortReader"/> makes of two small levels.</summary>
public class LevelPortReaderTest
{
    private const string c_Level = "levels/mp/mp_yard/mp_yard";
    private const string c_Template = "levels/mp_dock/mp_dock";

    private readonly Game m_Source = new(EngineType.Frostbite2013_2);
    private readonly Game m_Target = new(EngineType.Frostbite2_0);

    public LevelPortReaderTest()
    {
        // The source: a level with its content, in it the world of the modes, which links its mode to a layer.
        static fb.Entity.SubWorldReferenceObjectData World(string p_Name, bool p_Win32 = true) => new() { BundleName = p_Name, IsWin32SubLevel = p_Win32 };
        m_Source.Add(c_Level, new fb.GameShared.LevelData { Name = "Levels/MP/MP_Yard/MP_Yard" }, World("Levels/MP/MP_Yard/Content"), World("Levels/MP/MP_Yard/Consoles", false));

        var s_Debris = m_Source.Add("fx/debris_mesh", new fb.Render.RigidMeshAsset { Name = "fx/debris_mesh" });
        var s_Shard = m_Source.Add("weapons/shard_mesh", new fb.Render.RigidMeshAsset { Name = "weapons/shard_mesh" });
        var s_Crate = m_Source.Add("objects/crate_mesh", new fb.Render.RigidMeshAsset { Name = "objects/crate_mesh" });
        var s_CrateModel = new fb.GameShared.StaticModelEntityData();
        s_CrateModel.Mesh.SetValue(s_Crate.PartitionGuid, s_Crate.PrimaryInstance.InstanceId);
        var s_CrateObject = m_Source.Add("objects/crate", new fb.Entity.ObjectBlueprint { Name = "objects/crate" }, s_CrateModel);
        var s_Template = new fb.Emitter.EmitterTemplateData();
        s_Template.Mesh.SetValue(s_Debris.PartitionGuid, s_Debris.PrimaryInstance.InstanceId);
        var s_Emitter = m_Source.Add("fx/blast", new fb.Emitter.EmitterDocument { Name = "fx/blast" }, s_Template);
        var s_Gun = m_Source.Add("weapons/gun", new fb.SoldierShared.SoldierWeaponBlueprint { Name = "weapons/gun" });
        var s_Floor = m_Source.Add("ui/floor_map", new fb.VeniceShared.Minimap2DTextureAsset { Name = "ui/floor_map" });
        var s_Map = m_Source.Add("ui/yard_map", new fb.VeniceShared.Minimap2DTextureAsset { Name = "ui/yard_map" });
        static fb.VeniceShared.Minimap2DEntityData Minimap(DatabasePartitionBase p_Texture, bool p_Patch)
        {
            var s_Minimap = new fb.VeniceShared.Minimap2DEntityData { IsPatch = p_Patch };
            s_Minimap.Minimap2DTextureAsset.SetValue(p_Texture.PartitionGuid, p_Texture.PrimaryInstance.InstanceId);
            return s_Minimap;
        }
        static fb.Entity.ReferenceObjectData Placed(DatabasePartitionBase p_Object)
        {
            var s_Reference = new fb.Entity.ReferenceObjectData();
            s_Reference.Blueprint.SetValue(p_Object.PartitionGuid, p_Object.PrimaryInstance.InstanceId);
            return s_Reference;
        }
        m_Source.Add("levels/mp/mp_yard/content", new fb.Entity.SubWorldData { Name = "Levels/MP/MP_Yard/Content" }, World("Levels/MP/MP_Yard/Infantry"),
            Placed(s_CrateObject), Placed(s_Emitter), Placed(s_Gun), Minimap(s_Floor, true), Minimap(s_Map, false));
        var s_Variations = new fb.Render.MeshVariationDatabase { Name = "levels/mp/mp_yard/content/meshvariationdb_win32" };
        foreach (var s_Mesh in new[] { s_Crate, s_Debris, s_Shard })
        {
            var s_Entry = new fb.Render.MeshVariationDatabaseEntry();
            s_Entry.Mesh.SetValue(s_Mesh.PartitionGuid, s_Mesh.PrimaryInstance.InstanceId);
            s_Variations.Entries.Add(s_Entry);
        }
        m_Source.Add(s_Variations.Name, s_Variations);

        var s_Layer = m_Source.Add("levels/mp/mp_yard/layer_tdm", new fb.Entity.WorldPartData { Name = "Levels/MP/MP_Yard/Layer_TDM" });
        fb.Entity.SubWorldReferenceObjectData[] s_Played = [World("Levels/MP/MP_Yard/TeamDeathmatch0"), World("Levels/MP/MP_Yard/Domination0")];
        var s_Infantry = new fb.Entity.SubWorldData { Name = "Levels/MP/MP_Yard/Infantry" };
        var s_Modes = m_Source.Add("levels/mp/mp_yard/infantry", [s_Infantry, .. s_Played]);
        foreach (var s_Mode in s_Played)
        {
            var s_Link = new fb.Core.LinkConnection();
            s_Link.Source.SetValue(s_Modes.PartitionGuid, s_Mode.InstanceId);
            s_Link.Target.SetValue(s_Layer.PartitionGuid, s_Layer.PrimaryInstance.InstanceId);
            s_Infantry.LinkConnections.Add(s_Link);
        }

        // The template: a level with the game's own assets, and a mode of two prefabs of the game and one of the level.
        var s_Sounds = m_Target.Add("sound/states", new fb.SoundStateSettingsAsset { Name = "sound/states" });
        var s_Animations = m_Target.Add("animations/ant", new fb.AntProjectAsset { Name = "animations/ant" });
        var s_LevelData = new fb.LevelData { Name = "Levels/MP_Dock/MP_Dock" };
        s_LevelData.SoundStates.SetValue(s_Sounds.PartitionGuid, s_Sounds.PrimaryInstance.InstanceId);
        s_LevelData.AntProjectAssets.AddRef(new CtrRefBase(s_Animations.PartitionGuid, s_Animations.PrimaryInstance.InstanceId));
        m_Target.Add(c_Template, s_LevelData);

        static fb.ReferenceObjectData Holds(DatabasePartitionBase p_Prefab)
        {
            var s_Reference = new fb.ReferenceObjectData();
            s_Reference.Blueprint.SetValue(p_Prefab.PartitionGuid, p_Prefab.PrimaryInstance.InstanceId);
            return s_Reference;
        }
        var s_Score = m_Target.Add("gameplay/a_score", new fb.PrefabBlueprint { Name = "gameplay/a_score" });
        var s_Setup = m_Target.Add("gameplay/tdm_setup", new fb.PrefabBlueprint { Name = "gameplay/tdm_setup" }, Holds(s_Score));
        var s_Own = m_Target.Add("levels/mp_dock/spawns", new fb.PrefabBlueprint { Name = "levels/mp_dock/spawns" }, Holds(s_Score), Holds(s_Setup));
        m_Target.Add("levels/mp_dock/teamdeathmatch", new fb.SubWorldData { Name = "Levels/MP_Dock/TeamDeathmatch" }, Holds(s_Score), Holds(s_Setup), Holds(s_Own));

        m_Target.Bundles["win32/" + c_Template] = [c_Template, c_Template + "/meshvariationdb_win32", "Weapons/Rifle/meshvariationdb_win32", "weapons/gun"];
        m_Target.Bundles["win32/levels/mp_dock/mp_dock_UIPlaying"] = [];
        m_Target.Bundles["win32/levels/mp_dock/mp_dock_settings_win32"] = [];
        m_Target.Bundles["win32/levels/mp_pier/mp_pier_uiplaying"] = [];
    }

    private LevelPort Read(string p_Mode = "TeamDeathmatch", string? p_Setup = null) =>
        new LevelPortReader(m_Source.Mounter, m_Source.Reader, m_Target.Mounter, m_Target.Reader).Read(c_Level, c_Template, p_Mode, p_Setup, TextWriter.Null);

    [Fact]
    public void ReadsTheLevelsBundlesAndMode()
    {
        var s_Port = Read();
        Assert.Equal("Levels/MP_Yard/MP_Yard", s_Port.Target);
        Assert.Equal(["Content", "Infantry"], s_Port.Bundles.Select(p_B => p_B.Name));
        var s_Mode = Assert.Single(s_Port.Modes);
        Assert.Equal(("TeamDeathmatch", "infantry", "layer_tdm", "TeamDeathmatch0"), (s_Mode.Name, s_Mode.Source, s_Mode.Layer, s_Mode.Mode));
        Assert.Equal(["levels/mp/mp_yard/teamdeathmatch0", "levels/mp/mp_yard/domination0", "levels/mp/mp_yard/layer_tdm"], s_Port.Bundles[1].Skip);
        // Its content loads the world of the modes, which is a bundle of the level's own here.
        Assert.Equal(["levels/mp/mp_yard/infantry"], s_Port.Bundles[0].Skip);
        Assert.Equal("ui/yard_map", s_Port.Minimap);
    }

    /// <summary>The prefab that holds the most of the others, of the game's: the level's own holds more.</summary>
    [Fact]
    public void SetsTheModeUpByTheGamesLargestPrefab() => Assert.Equal("gameplay/tdm_setup", Read().Modes[0].Setup);

    [Fact]
    public void SetsTheModeUpByThePrefabGiven()
    {
        Assert.Equal("gameplay/a_score", Read(p_Setup: "Gameplay/A_Score").Modes[0].Setup);
        Assert.Contains("no 'gameplay/none'", Assert.Throws<InvalidDataException>(() => Read(p_Setup: "gameplay/none")).Message);
    }

    /// <summary>A step printed is the command that runs it.</summary>
    [Fact]
    public void PrintsEachStepAsItIsTyped()
    {
        var s_Port = Read();
        s_Port.Terrain = new() { Name = "Terrain/Terrain", Template = "levels/mp_dock/terrain", Scatter = 1, Shaders = { ["a__*__2d__*"] = "b", ["c"] = "d" } };
        s_Port.LoadingPicture = new() { Bundle = "uiloadingmp", RemoveResources = ["ui/a"], RemoveChunks = [new GUID(Guid.NewGuid())], Convert = "ui/b", Move = true };
        s_Port.LoadingMusic = new() { Bundle = "loading_music", RemovePartitions = ["sound/a"], Convert = "sound/b", Configuration = ("sound/c", "sound/d") };
        foreach (var s_Step in s_Port.Steps("D:/a folder/"))
        {
            var s_Line = CommandUtils.Format(s_Step);
            var s_Typed = CommandUtils.ParseArguments(s_Line).ToArray();
            Assert.Equal(CommandUtils.GetCommandName(s_Step.GetType()), s_Typed[0]);
            var s_Again = (Command)Activator.CreateInstance(s_Step.GetType())!;
            CommandUtils.PopulateCommandArguments(s_Again, s_Typed);
            // A name left out and an empty one are the same to every command.
            Assert.Equal(Value(s_Step), Value(s_Again));
            static string Value(Command p_Command) => string.Join("|", CommandUtils.GetCommandArguments(p_Command.GetType()).Select(p_A => p_A.Item1.GetValue(p_Command)?.ToString()?.TrimEnd('/')));
        }
    }

    [Fact]
    public void TakesFromTheTemplateWhatItNames()
    {
        var s_Port = Read();
        Assert.Equal(("sound/states", "animations/ant", null), (s_Port.SoundStates, s_Port.Animations, s_Port.VoiceOverSystem));
        Assert.Equal(["weapons/"], s_Port.WeaponShaders);
        Assert.Equal(["settings_win32", "uiplaying"], s_Port.Clone);
    }

    /// <summary>The weapon is the game's, and the main bundle holds the target's own first; the pictures of the map are built anew.</summary>
    [Fact]
    public void LeavesOutWhatIsTheGames()
    {
        var s_Port = Read();
        Assert.Equal(["ui/floor_map", "ui/yard_map", "weapons/gun"], s_Port.Skip);
        Assert.Equal(["weapons/gun"], s_Port.TargetRoots);
    }

    /// <summary>An emitter throws one mesh and nothing but the variations name another; the crate is placed.</summary>
    [Fact]
    public void FindsTheMeshesEffectsThrow()
    {
        var s_Port = Read();
        Assert.Equal(["fx/debris_mesh", "weapons/shard_mesh"], s_Port.Thrown);
        Assert.Equal(["fx/debris_mesh"], s_Port.Roots);
    }

    [Fact]
    public void RefusesAModeTheLevelDoesNotHave() =>
        Assert.Contains("has no Conquest", Assert.Throws<InvalidDataException>(() => Read("Conquest")).Message);

    /// <summary>A mode the source has and the template does not.</summary>
    [Fact]
    public void RefusesAModeTheTemplateDoesNotHave() =>
        Assert.Contains($"'{c_Template}' has no Domination", Assert.Throws<InvalidDataException>(() => Read("Domination")).Message);

    /// <summary>A mounted game of nothing but the partitions added.</summary>
    private sealed class Game(EngineType p_Engine)
    {
        private readonly Dictionary<string, (IMountedObject Object, DatabasePartitionBase Partition)> m_Partitions = new(StringComparer.OrdinalIgnoreCase);

        public Dictionary<string, string[]> Bundles { get; } = new(StringComparer.OrdinalIgnoreCase);

        public DatabasePartitionBase Add(string p_Name, params DataContainerBase[] p_Instances)
        {
            var s_Guid = new GUID(Guid.Parse($"{(int)p_Engine:x8}-0000-0000-0001-{16 * (m_Partitions.Count + 1):x12}"));
            GUID At(int p_Index) => new(Guid.Parse($"00000000-0000-0000-0002-{16 * (p_Index + 1):x12}"));
            DatabasePartitionBase s_Partition = p_Engine == EngineType.Frostbite2_0
                ? new Bf3 { Name = p_Name, PartitionGuid = s_Guid, PrimaryInstanceGuid = At(0) }
                : new Bf4 { Name = p_Name, PartitionGuid = s_Guid, PrimaryInstanceGuid = At(0) };
            for (var i = 0; i < p_Instances.Length; ++i)
            {
                p_Instances[i].InstanceId = new DataContainerId.Guid(At(i));
                if (s_Partition is Bf3 s_Own)
                    s_Own.InstanceMap.Add(At(i), (fb.DataContainer)p_Instances[i]);
                else
                    ((Bf4)s_Partition).InstanceMap.Add(p_Instances[i].InstanceId, p_Instances[i]);
            }

            var s_Variant = Stub.Of<IObjectVariant>((_, _) => null);
            m_Partitions.Add(p_Name, (Stub.Of<IMountedObject>((p_Method, _) => p_Method.Name == "get_FirstVariant" ? s_Variant : null), s_Partition));
            return s_Partition;
        }

        public IPartitionConverter Reader => Stub.Of<IPartitionConverter>((_, p_Args) => m_Partitions[(string)p_Args[0]!].Partition);

        public IEngineMounter Mounter => Stub.Of<IEngineMounter>((p_Method, p_Args) =>
        {
            switch (p_Method.Name)
            {
                case nameof(IEngineMounter.GetEngineType):
                    return p_Engine;
                case nameof(IEngineMounter.GetAvailableBundles):
                    return Bundles.Keys.ToList();
                case nameof(IEngineMounter.GetPartitionsInBundle):
                    return Bundles[(string)p_Args[0]!];
                case nameof(IEngineMounter.GetPartitions):
                    return m_Partitions.ToDictionary(p_P => p_P.Key, p_P => p_P.Value.Object);
                case nameof(IEngineMounter.TryGetPartition):
                    var s_Found = m_Partitions.TryGetValue((string)p_Args[0]!, out var s_Partition);
                    p_Args[1] = s_Partition.Object;
                    return s_Found;
                case nameof(IEngineMounter.TryGetPartitionByGuid):
                    var s_Named = m_Partitions.FirstOrDefault(p_P => p_P.Value.Partition.PartitionGuid.Equals(p_Args[0]));
                    (p_Args[1], p_Args[2]) = (s_Named.Key, s_Named.Value.Object);
                    return s_Named.Key != null;
                default:
                    return null;
            }
        });
    }

    /// <summary>An interface answered by one function; what that returns null for is the type's default.</summary>
    [SuppressMessage("Performance", "CA1852", Justification = "DispatchProxy derives from it.")]
    public class Stub : DispatchProxy
    {
        private Func<MethodInfo, object?[], object?> m_Answer = null!;

        public static T Of<T>(Func<MethodInfo, object?[], object?> p_Answer) where T : class
        {
            var s_Stub = Create<T, Stub>();
            ((Stub)(object)s_Stub).m_Answer = p_Answer;
            return s_Stub;
        }

        protected override object? Invoke(MethodInfo? p_Method, object?[]? p_Args) =>
            m_Answer(p_Method!, p_Args ?? []) ?? (p_Method!.ReturnType is { IsValueType: true } s_Type && s_Type != typeof(void) ? Activator.CreateInstance(s_Type) : null);
    }
}
