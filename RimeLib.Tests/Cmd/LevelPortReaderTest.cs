using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using RimeLib.Serialization.Conversion;
using RimeLib.Cmd;
using RimeLib.Cmd.Commands.BundleBuilding;
using RimeLib.Cmd.Commands.SbBuilding;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Content.Building;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Utils;
using Xunit;
using Bf3 = RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition;
using Bf4 = RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition;
using Venice = Rime.Serialization.Venice;
using Warsaw = Rime.Serialization.Warsaw;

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
        AssemblyUtils.LoadSupportAssembly(AssemblyType.Serialization, EngineType.Frostbite2013_2);

        // The source: a level with its content, in it the world of the modes, which links its mode to a layer.
        static Warsaw.SubWorldReferenceObjectData World(string p_Name, bool p_Win32 = true) => new() { BundleName = p_Name, IsWin32SubLevel = p_Win32 };
        m_Source.Add(c_Level, new Warsaw.LevelData { Name = "Levels/MP/MP_Yard/MP_Yard" }, World("Levels/MP/MP_Yard/Content"), World("Levels/MP/MP_Yard/Consoles", false));

        var s_Debris = m_Source.Add("fx/debris_mesh", new Warsaw.RigidMeshAsset { Name = "fx/debris_mesh" });
        var s_Shard = m_Source.Add("weapons/shard_mesh", new Warsaw.RigidMeshAsset { Name = "weapons/shard_mesh" });
        var s_Crate = m_Source.Add("objects/crate_mesh", new Warsaw.RigidMeshAsset { Name = "objects/crate_mesh" });
        var s_CrateModel = new Warsaw.StaticModelEntityData();
        s_CrateModel.Mesh.SetValue(s_Crate.PartitionGuid, s_Crate.PrimaryInstance.InstanceId);
        var s_CrateObject = m_Source.Add("objects/crate", new Warsaw.ObjectBlueprint { Name = "objects/crate" }, s_CrateModel);
        var s_Template = new Warsaw.EmitterTemplateData();
        s_Template.Mesh.SetValue(s_Debris.PartitionGuid, s_Debris.PrimaryInstance.InstanceId);
        var s_Emitter = m_Source.Add("fx/blast", new Warsaw.EmitterDocument { Name = "fx/blast" }, s_Template);
        var s_Gun = m_Source.Add("weapons/gun", new Warsaw.SoldierWeaponBlueprint { Name = "weapons/gun" });
        var s_Floor = m_Source.Add("ui/floor_map", new Warsaw.Minimap2DTextureAsset { Name = "ui/floor_map" });
        var s_Map = m_Source.Add("ui/yard_map", new Warsaw.Minimap2DTextureAsset { Name = "ui/yard_map" });
        static Warsaw.Minimap2DEntityData Minimap(DatabasePartitionBase p_Texture, bool p_Patch)
        {
            var s_Minimap = new Warsaw.Minimap2DEntityData { IsPatch = p_Patch };
            s_Minimap.Minimap2DTextureAsset.SetValue(p_Texture.PartitionGuid, p_Texture.PrimaryInstance.InstanceId);
            return s_Minimap;
        }
        static Warsaw.ReferenceObjectData Placed(DatabasePartitionBase p_Object)
        {
            var s_Reference = new Warsaw.ReferenceObjectData();
            s_Reference.Blueprint.SetValue(p_Object.PartitionGuid, p_Object.PrimaryInstance.InstanceId);
            return s_Reference;
        }
        m_Source.Add("levels/mp/mp_yard/content", new Warsaw.SubWorldData { Name = "Levels/MP/MP_Yard/Content" }, World("Levels/MP/MP_Yard/Infantry"),
            Placed(s_CrateObject), Placed(s_Emitter), Placed(s_Gun), Minimap(s_Floor, true), Minimap(s_Map, false));
        var s_Variations = new Warsaw.MeshVariationDatabase { Name = "levels/mp/mp_yard/content/meshvariationdb_win32" };
        foreach (var s_Mesh in new[] { s_Crate, s_Debris, s_Shard })
        {
            var s_Entry = new Warsaw.MeshVariationDatabaseEntry();
            s_Entry.Mesh.SetValue(s_Mesh.PartitionGuid, s_Mesh.PrimaryInstance.InstanceId);
            s_Variations.Entries.Add(s_Entry);
        }
        m_Source.Add(s_Variations.Name, s_Variations);

        var s_Layer = m_Source.Add("levels/mp/mp_yard/layer_tdm", new Warsaw.WorldPartData { Name = "Levels/MP/MP_Yard/Layer_TDM" });
        Warsaw.SubWorldReferenceObjectData[] s_Played = [World("Levels/MP/MP_Yard/TeamDeathmatch0"), World("Levels/MP/MP_Yard/Domination0")];
        var s_Infantry = new Warsaw.SubWorldData { Name = "Levels/MP/MP_Yard/Infantry" };
        var s_Modes = m_Source.Add("levels/mp/mp_yard/infantry", [s_Infantry, .. s_Played]);
        foreach (var s_Mode in s_Played)
        {
            var s_Link = new Warsaw.LinkConnection();
            s_Link.Source.SetValue(s_Modes.PartitionGuid, s_Mode.InstanceId);
            s_Link.Target.SetValue(s_Layer.PartitionGuid, s_Layer.PrimaryInstance.InstanceId);
            s_Infantry.LinkConnections.Add(s_Link);
        }

        // The template: a level with the game's own assets, and a mode of two prefabs of the game and one of the level.
        var s_Sounds = m_Target.Add("sound/states", new Venice.SoundStateSettingsAsset { Name = "sound/states" });
        var s_Animations = m_Target.Add("animations/ant", new Venice.AntProjectAsset { Name = "animations/ant" });
        var s_LevelData = new Venice.LevelData { Name = "Levels/MP_Dock/MP_Dock" };
        s_LevelData.SoundStates.SetValue(s_Sounds.PartitionGuid, s_Sounds.PrimaryInstance.InstanceId);
        s_LevelData.AntProjectAssets.AddRef(new CtrRefBase(s_Animations.PartitionGuid, s_Animations.PrimaryInstance.InstanceId));
        Venice.SubWorldInclusionSetting s_Setting = new() { EnabledOptions = ["TeamDeathMatch0"] };
        Venice.SubWorldInclusionSettings s_Included = new();
        Venice.SubWorldReferenceObjectData s_Deathmatch = new() { BundleName = "Levels/MP_Dock/TeamDeathmatch", AutoLoad = true, IsWin32SubLevel = true };
        var s_Dock = m_Target.Add(c_Template, s_LevelData, s_Deathmatch, s_Included, s_Setting);
        s_Included.Settings.AddRef(new CtrRefBase(s_Dock.PartitionGuid, s_Setting.InstanceId));
        s_Deathmatch.InclusionSettings.SetValue(s_Dock.PartitionGuid, s_Included.InstanceId);

        static Venice.ReferenceObjectData Holds(DatabasePartitionBase p_Prefab)
        {
            var s_Reference = new Venice.ReferenceObjectData();
            s_Reference.Blueprint.SetValue(p_Prefab.PartitionGuid, p_Prefab.PrimaryInstance.InstanceId);
            return s_Reference;
        }
        var s_Score = m_Target.Add("gameplay/a_score", new Venice.PrefabBlueprint { Name = "gameplay/a_score" });
        var s_Setup = m_Target.Add("gameplay/tdm_setup", new Venice.PrefabBlueprint { Name = "gameplay/tdm_setup" }, Holds(s_Score));
        var s_Own = m_Target.Add("levels/mp_dock/spawns", new Venice.PrefabBlueprint { Name = "levels/mp_dock/spawns" }, Holds(s_Score), Holds(s_Setup));
        m_Target.Add("levels/mp_dock/teamdeathmatch", new Venice.SubWorldData { Name = "Levels/MP_Dock/TeamDeathmatch" }, Holds(s_Score), Holds(s_Setup), Holds(s_Own));

        m_Target.Bundles["win32/" + c_Template] = [c_Template, c_Template + "/meshvariationdb_win32", "Weapons/Rifle/meshvariationdb_win32", "weapons/gun"];
        m_Target.Bundles["win32/levels/mp_dock/mp_dock_UIPlaying"] = [];
        m_Target.Bundles["win32/levels/mp_dock/mp_dock_settings_win32"] = [];
        m_Target.Bundles["win32/levels/mp_pier/mp_pier_uiplaying"] = [];
    }

    private LevelPort Read(string p_Mode = "TeamDeathmatch", string? p_Setup = null) =>
        new LevelPortReader(m_Source.Mounter, m_Source.Reader, m_Target.Mounter, m_Target.Reader).Read(c_Level, c_Template, p_Mode, p_Setup, TextWriter.Null);

    [Theory]
    [InlineData("levels/mp/mp_yard/mp_yard", "Levels/MP/MP_Yard/Content", "levels/mp/mp_yard/")]
    [InlineData("xp0/levels/mp_007/xp0_caspian", "XP0/Levels/MP_007/Content", "xp0/levels/mp_007/")]
    [InlineData("havana/levels/mp/mp_bank", "Havana/Levels/MP/MP_Bank/Content", "havana/levels/mp/mp_bank/")]
    public void KnowsWhereALevelHasItsOwnContent(string p_Level, string p_World, string p_Folder) => Assert.Equal(p_Folder, LevelPort.LevelFolder(p_Level, [p_World]));

    /// <summary>A level in a folder of another name, as most of Battlefield 4's from its expansions are.</summary>
    [Fact]
    public void ReadsALevelInAFolderOfAnotherName()
    {
        const string c_Lake = "xp0/levels/mp_007/xp0_lake";
        m_Source.Add(c_Lake, new Warsaw.LevelData { Name = "XP0/Levels/MP_007/XP0_Lake" }, new Warsaw.SubWorldReferenceObjectData { BundleName = "XP0/Levels/MP_007/Modes", IsWin32SubLevel = true });
        var s_Layer = m_Source.Add("xp0/levels/mp_007/layer_tdm", new Warsaw.WorldPartData { Name = "XP0/Levels/MP_007/Layer_TDM" });
        Warsaw.SubWorldReferenceObjectData s_Played = new() { BundleName = "XP0/Levels/MP_007/TeamDeathmatch0", IsWin32SubLevel = true };
        Warsaw.SubWorldData s_World = new() { Name = "XP0/Levels/MP_007/Modes" };
        var s_Modes = m_Source.Add("xp0/levels/mp_007/modes", s_World, s_Played);
        var s_Link = new Warsaw.LinkConnection();
        s_Link.Source.SetValue(s_Modes.PartitionGuid, s_Played.InstanceId);
        s_Link.Target.SetValue(s_Layer.PartitionGuid, s_Layer.PrimaryInstance.InstanceId);
        s_World.LinkConnections.Add(s_Link);

        var s_Port = new LevelPortReader(m_Source.Mounter, m_Source.Reader, m_Target.Mounter, m_Target.Reader).Read(c_Lake, c_Template, "TeamDeathmatch", null, TextWriter.Null);
        Assert.Equal(("xp0/levels/mp_007/", "Levels/XP0_Lake/XP0_Lake"), (s_Port.SourceFolder, s_Port.Target));
        Assert.Equal(["Modes"], s_Port.Bundles.Select(p_B => p_B.Name));
        Assert.Equal(("modes", "layer_tdm"), (s_Port.Modes.Single().Source, s_Port.Modes.Single().Layers.Single()));
        Assert.StartsWith("xp0/levels/mp_007/=Levels/XP0_Lake/,", Moves(s_Port));
    }

    /// <summary>Both games can have a level of one name.</summary>
    [Fact]
    public void NamesALevelTheTargetHasByItsGame()
    {
        m_Target.Add("levels/mp_yard/mp_yard", new Venice.LevelData { Name = "Levels/MP_Yard/MP_Yard" });
        var s_Port = Read();
        Assert.Matches("^Levels/MP_Yard_[^/]+/MP_Yard_[^/]+$", s_Port.Target);
        // The first that fits is taken: the level's own name before its folder's.
        Assert.StartsWith($"{c_Level}={s_Port.Target},levels/mp/mp_yard/={s_Port.Target[..(s_Port.Target.LastIndexOf('/') + 1)]},", Moves(s_Port));
    }

    private static string Moves(LevelPort p_Port) => p_Port.Steps("out").OfType<ReferenceConvertedPartitionCommand>().First().MoveNames!;

    /// <summary>A list of a game's teams stays with the teams, but not what has a team among other objects.</summary>
    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void LeavesOutAListOfTeams(bool p_More, bool p_Left)
    {
        var s_Id = new GUID(Guid.NewGuid());
        List<DataContainerBase> s_Instances = [new Warsaw.LogicPrefabBlueprint { InstanceId = new DataContainerId.Guid(s_Id) }, new Warsaw.TeamEntityData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())) }];
        if (p_More)
            s_Instances.Add(new Warsaw.StaticModelEntityData { InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid())) });
        var s_Partition = new RimeLib.Serialization.Frostbite2013_2.EbxTypeLibrary().CreatePartition("gameplay/teams/teams", new GUID(Guid.NewGuid()), s_Id, s_Instances);
        Assert.Equal(p_Left, new RimeLib.Serialization.Frostbite2013_2.LevelReader().IsGames(s_Partition, "levels/mp/mp_yard/"));
    }

    /// <summary>The light of another level is not the level's, but what an effect brings along for a level is.</summary>
    [Theory]
    [InlineData("levels/mp/mp_dock/lighting/ve_dock", "levels/mp/mp_yard/", true)]
    [InlineData("levels/mp/mp_yard/lighting/ve_yard", "levels/mp/mp_yard/", false)]
    [InlineData("fx/levels/mp_yard/ve_dust", "levels/mp/mp_yard/", false)]
    [InlineData("havana/levels/mp/mp_dock/ve_dock", "havana/levels/mp/mp_bank/", true)]
    [InlineData("havana/fx/levels/mp_bank/ve_dust", "havana/levels/mp/mp_bank/", false)]
    public void LeavesOutTheLightOfAnotherLevel(string p_Name, string p_Folder, bool p_Left)
    {
        var s_Id = new GUID(Guid.NewGuid());
        var s_Partition = new RimeLib.Serialization.Frostbite2013_2.EbxTypeLibrary().CreatePartition(p_Name, new GUID(Guid.NewGuid()), s_Id,
            [new Warsaw.VisualEnvironmentBlueprint { InstanceId = new DataContainerId.Guid(s_Id) }]);
        Assert.Equal(p_Left, new RimeLib.Serialization.Frostbite2013_2.LevelReader().IsGames(s_Partition, p_Folder));
    }

    [Theory]
    [InlineData("Levels/MP/MP_Yard/MP_Yard", "Levels/MP_Dock/MP_Dock", "Levels/MP_Yard/MP_Yard")]
    [InlineData("Havana/Levels/MP/MP_Bank", "Levels/MP_Dock/MP_Dock", "Levels/MP_Bank/MP_Bank")]
    [InlineData("Havana/Levels/MP/MP_Bank", "Levels/MP/MP_Yard/MP_Yard", "Levels/MP/MP_Bank/MP_Bank")]
    public void PutsTheLevelWhereTheTargetHasItsOwn(string p_Source, string p_Template, string p_Target) => Assert.Equal(p_Target, LevelPort.TargetName(p_Source, p_Template, _ => false, "Game"));

    [Fact]
    public void ReadsTheLevelsBundlesAndMode()
    {
        var s_Port = Read();
        Assert.Equal("Levels/MP_Yard/MP_Yard", s_Port.Target);
        Assert.Equal(["Content", "Infantry"], s_Port.Bundles.Select(p_B => p_B.Name));
        var s_Mode = Assert.Single(s_Port.Modes);
        Assert.Equal(("TeamDeathmatch", "infantry", "layer_tdm", "TeamDeathmatch0"), (s_Mode.Name, s_Mode.Source, s_Mode.Layers.Single(), s_Mode.Mode));
        Assert.Equal(["levels/mp/mp_yard/teamdeathmatch0", "levels/mp/mp_yard/domination0", "levels/mp/mp_yard/layer_tdm"], s_Port.Bundles[1].Skip);
        // Its content loads the world of the modes, which is a bundle of the level's own here.
        Assert.Equal(["levels/mp/mp_yard/infantry"], s_Port.Bundles[0].Skip);
        Assert.Equal("ui/yard_map", s_Port.Minimap);
    }

    /// <summary>The prefab that holds the most of the others, of the game's: the level's own holds more.</summary>
    [Fact]
    public void SetsTheModeUpByTheGamesLargestPrefab() => Assert.Equal("gameplay/tdm_setup", Read().Modes[0].Setups.Single());

    [Fact]
    public void SetsTheModeUpByThePrefabGiven()
    {
        Assert.Equal("gameplay/a_score", Read(p_Setup: "Gameplay/A_Score").Modes[0].Setups.Single());
        Assert.Contains("no 'gameplay/none'", Assert.Throws<InvalidDataException>(() => Read(p_Setup: "gameplay/none")).Message);
    }

    /// <summary>The grid holds only the damage properties something converted has, so what a bundle or mode converts after it would take none.</summary>
    [Fact]
    public void BuildsTheMaterialGridAfterAllThatIsConverted()
    {
        var s_Steps = Read().Steps("out").ToList();
        var s_Grid = Assert.Single(s_Steps.OfType<BuildMaterialGridCommand>());
        Assert.True(s_Steps.FindLastIndex(p_S => p_S is ConvertBundleCommand or ReferenceConvertedPartitionCommand or BuildGameModeCommand) < s_Steps.IndexOf(s_Grid));
        // What the grid brings along still gets its variations and shaders.
        Assert.True(s_Steps.IndexOf(s_Grid) < s_Steps.FindLastIndex(p_S => p_S is AddVariationEntriesCommand));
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

    /// <summary>
    /// A level beside its folder, with no sub-world of the mode's name: the arena is loaded in that mode only and links its
    /// objects from a setup in it, the screens are loaded in two and link one as well. What its content loads in every mode comes along.
    /// </summary>
    [Fact]
    public void FindsAModeByTheWorldLoadedInIt()
    {
        const string c_Vault = "havana/levels/mp/mp_vault";
        DatabasePartitionBase Linked(string p_Name)
        {
            var s_Setup = new Warsaw.ReferenceObjectData();
            var s_Spawn = new Warsaw.AlternateSpawnEntityData();
            var s_Layer = m_Source.Add($"{c_Vault}/{p_Name.ToLowerInvariant()}/layer", new Warsaw.WorldPartData { Name = $"{c_Vault}/{p_Name}/layer" }, s_Setup, s_Spawn);
            var s_World = new Warsaw.SubWorldData { Name = $"Havana/Levels/MP/MP_Vault/{p_Name}" };
            var s_Link = new Warsaw.LinkConnection();
            s_Link.Source.SetValue(s_Layer.PartitionGuid, s_Setup.InstanceId);
            s_Link.Target.SetValue(s_Layer.PartitionGuid, s_Spawn.InstanceId);
            s_World.LinkConnections.Add(s_Link);
            return m_Source.Add($"{c_Vault}/{p_Name.ToLowerInvariant()}", s_World);
        }
        Linked("Screens");
        Linked("Arena");

        Warsaw.SubWorldInclusionSetting s_Two = new() { EnabledOptions = ["TeamDeathMatch0", "Heist0"] }, s_One = new() { EnabledOptions = ["TeamDeathMatch0"] };
        Warsaw.SubWorldInclusionSettings s_InTwo = new(), s_InOne = new();
        static Warsaw.SubWorldReferenceObjectData World(string p_Name) => new() { BundleName = "Havana/Levels/MP/MP_Vault/" + p_Name, IsWin32SubLevel = true };
        var (s_Screens, s_Arena) = (World("Screens"), World("Arena"));
        m_Source.Add(c_Vault, new Warsaw.LevelData { Name = "Havana/Levels/MP/MP_Vault" }, World("Content"));
        var s_Content = m_Source.Add(c_Vault + "/content", new Warsaw.SubWorldData { Name = "Havana/Levels/MP/MP_Vault/Content" }, s_Screens, s_Arena, World("Street"), s_InTwo, s_InOne, s_Two, s_One);
        m_Source.Add(c_Vault + "/street", new Warsaw.SubWorldData { Name = "Havana/Levels/MP/MP_Vault/Street" });
        s_InTwo.Settings.AddRef(new CtrRefBase(s_Content.PartitionGuid, s_Two.InstanceId));
        s_InOne.Settings.AddRef(new CtrRefBase(s_Content.PartitionGuid, s_One.InstanceId));
        s_Screens.InclusionSettings.SetValue(s_Content.PartitionGuid, s_InTwo.InstanceId);
        s_Arena.InclusionSettings.SetValue(s_Content.PartitionGuid, s_InOne.InstanceId);

        var s_Port = new LevelPortReader(m_Source.Mounter, m_Source.Reader, m_Target.Mounter, m_Target.Reader).Read(c_Vault, c_Template, "TeamDeathmatch", null, TextWriter.Null);
        Assert.Equal("Levels/MP_Vault/MP_Vault", s_Port.Target);
        var s_Mode = Assert.Single(s_Port.Modes);
        Assert.Equal(("arena", "Arena", "arena/layer"), (s_Mode.Source, s_Mode.Mode, s_Mode.Layers.Single()));
        Assert.Equal(["Arena", "Content", "Screens", "Street"], s_Port.Bundles.Select(p_B => p_B.Name).Order());
    }

    [Fact]
    public void RefusesAModeTheLevelDoesNotHave() =>
        Assert.Contains("has no Conquest", Assert.Throws<InvalidDataException>(() => Read("Conquest")).Message);

    /// <summary>
    /// A mode of two flags: the template has one, one level three, another two but in parts, and the last just two. The flags are
    /// in a layer of the mode's own, where the target game's take the place of the source's.
    /// </summary>
    [Fact]
    public void BuildsAModeOfFlagsFromALevelWithAsMany()
    {
        var s_Flag = m_Source.Add("gameplay/bf4_flag", new Warsaw.PrefabBlueprint { Name = "gameplay/bf4_flag" });
        Warsaw.ReferenceObjectData[] s_Flags = [new(), new()];
        foreach (var s_Placed in s_Flags)
            s_Placed.Blueprint.SetValue(s_Flag.PartitionGuid, s_Flag.PrimaryInstance.InstanceId);
        var s_Spawns = m_Source.Add("levels/mp/mp_yard/layer_spawns", new Warsaw.WorldPartData { Name = "Levels/MP/MP_Yard/Layer_Spawns" });
        var s_Layer = m_Source.Add("levels/mp/mp_yard/capture0/layer_flags", [new Warsaw.WorldPartData { Name = "Levels/MP/MP_Yard/Capture0/Layer_Flags" }, .. s_Flags]);
        var s_Capture = new Warsaw.SubWorldData { Name = "Levels/MP/MP_Yard/Capture0" };
        foreach (var s_Placed in s_Flags)
        {
            var s_Link = new Warsaw.LinkConnection { SourceFieldId = 7 };
            s_Link.Source.SetValue(s_Layer.PartitionGuid, s_Placed.InstanceId);
            s_Link.Target.SetValue(s_Layer.PartitionGuid, s_Layer.PrimaryInstance.InstanceId);
            s_Capture.LinkConnections.Add(s_Link);
        }
        m_Source.Add("levels/mp/mp_yard/capture0", s_Capture);
        var s_Ground = new Warsaw.SubWorldData { Name = "Levels/MP/MP_Yard/Ground" };
        var s_Played = new Warsaw.SubWorldReferenceObjectData { BundleName = "Levels/MP/MP_Yard/Capture0", IsWin32SubLevel = true };
        var s_World = m_Source.Add("levels/mp/mp_yard/ground", s_Ground, s_Played);
        var s_Common = new Warsaw.LinkConnection();
        s_Common.Source.SetValue(s_World.PartitionGuid, s_Played.InstanceId);
        s_Common.Target.SetValue(s_Spawns.PartitionGuid, s_Spawns.PrimaryInstance.InstanceId);
        s_Ground.LinkConnections.Add(s_Common);
        m_Source.Extend(c_Level, new Warsaw.SubWorldReferenceObjectData { BundleName = "Levels/MP/MP_Yard/Ground", IsWin32SubLevel = true });

        AddCapture("dock", 1);
        AddCapture("reef", 3);
        AddCapture("cape", 2, "Levels/MP_Cape/Capture_Teams");
        AddCapture("pier", 2);

        var s_Port = Read("Capture");
        var s_Mode = Assert.Single(s_Port.Modes);
        Assert.Equal(("levels/mp_pier/mp_pier", "Levels/MP_Pier/Capture"), (s_Mode.TemplateLevel, s_Mode.Template));
        Assert.Equal(["gameplay/flag"], s_Mode.Setups);
        Assert.Equal(["layer_spawns", "capture0/layer_flags"], s_Mode.Layers);
        Assert.Equal(["gameplay/bf4_flag"], s_Mode.Skip);
        // The level loads it, in every mode.
        var s_Bundle = s_Port.Bundles.Single(p_B => p_B.Name == "Ground");
        Assert.Null(s_Bundle.Mode);
        Assert.Contains("levels/mp/mp_yard/layer_spawns", s_Bundle.Skip);

        Assert.Equal("levels/mp_reef/mp_reef", Read("Capture", "Levels/MP_Reef/Capture").Modes[0].TemplateLevel);
    }

    /// <summary>The spawn menu's camera is where the source has its own, not at a spawn, where it places that itself.</summary>
    [Theory]
    [InlineData(true, 40)]
    [InlineData(false, 7)]
    public void PlacesTheSpawnMenusCamera(bool p_Reports, float p_X)
    {
        static int Hash(string p_Name) => (int)RimeLib.Frostbite.Utils.HashQuick(p_Name);
        const string c_Zero = "LinearTransform ((1,0,0),(0,1,0),(0,0,1),(0,0,0))";
        static Warsaw.LinearTransform At(float p_At) => new() { right = new() { x = 1 }, up = new() { y = 1 }, forward = new() { z = 1 }, trans = new() { x = p_At } };

        Warsaw.CameraEntityData s_Camera = new() { Transform = At(40) }, s_Watching = new() { Transform = At(90) };
        var s_Spawn = new Warsaw.AlternateSpawnEntityData { Transform = At(7) };
        var s_Layer = m_Source.Add("levels/mp/mp_yard/brawl/layer", new Warsaw.WorldPartData { Name = "Levels/MP/MP_Yard/Brawl/Layer" }, s_Watching, s_Camera, s_Spawn);
        var s_Rules = m_Source.Add("gameplay/bf4_brawl", new Warsaw.PrefabBlueprint { Name = "gameplay/bf4_brawl" });
        var s_Brawl = new Warsaw.SubWorldData { Name = "Levels/MP/MP_Yard/Brawl" };
        var s_Played = new Warsaw.ReferenceObjectData();
        s_Played.Blueprint.SetValue(s_Rules.PartitionGuid, s_Rules.PrimaryInstance.InstanceId);
        var s_Mode = m_Source.Add("levels/mp/mp_yard/brawl", s_Brawl, s_Played);
        var s_Watched = new Warsaw.LinkConnection { SourceFieldId = 3 };
        s_Watched.Source.SetValue(s_Mode.PartitionGuid, s_Played.InstanceId);
        s_Watched.Target.SetValue(s_Layer.PartitionGuid, s_Watching.InstanceId);
        s_Brawl.LinkConnections.Add(s_Watched);
        if (p_Reports)
        {
            var s_Report = new Warsaw.EventConnection { SourceEvent = new() { Id = 1 }, TargetEvent = new() { Id = 2 } };
            s_Report.Source.SetValue(s_Layer.PartitionGuid, s_Camera.InstanceId);
            s_Report.Target.SetValue(s_Mode.PartitionGuid, s_Played.InstanceId);
            s_Brawl.EventConnections.Add(s_Report);
        }
        var s_World = new Warsaw.SubWorldData { Name = "Levels/MP/MP_Yard/Fights" };
        var s_Loaded = new Warsaw.SubWorldReferenceObjectData { BundleName = "Levels/MP/MP_Yard/Brawl" };
        var s_Fights = m_Source.Add("levels/mp/mp_yard/fights", s_World, s_Loaded);
        var s_Spawns = new Warsaw.LinkConnection { SourceFieldId = 9 };
        s_Spawns.Source.SetValue(s_Fights.PartitionGuid, s_Loaded.InstanceId);
        s_Spawns.Target.SetValue(s_Layer.PartitionGuid, s_Spawn.InstanceId);
        s_World.LinkConnections.Add(s_Spawns);

        // The template's setup has its camera itself, and the mode says where it goes.
        CtrRef<Venice.DataContainer> To(GUID p_Partition, DataContainerBase p_Object) => new(p_Partition, p_Object.InstanceId);
        var s_Menu = new Venice.CameraEntityData();
        var s_Takes = new Venice.InterfaceDescriptorData();
        s_Takes.Fields.Add(new Venice.DataField { Id = 6, Value = c_Zero });
        var s_Setup = new Venice.PrefabBlueprint { Name = "gameplay/brawl_setup" };
        var s_SetupPartition = m_Target.Add("gameplay/brawl_setup", s_Setup, s_Takes, s_Menu);
        s_Setup.Descriptor.SetValue(s_SetupPartition.PartitionGuid, s_Takes.InstanceId);
        s_Setup.PropertyConnections.Add(new Venice.PropertyConnection { Source = To(s_SetupPartition.PartitionGuid, s_Takes), Target = To(s_SetupPartition.PartitionGuid, s_Menu), SourceFieldId = 6, TargetFieldId = Hash("Transform") });

        var s_Gives = new Venice.InterfaceDescriptorData();
        s_Gives.Fields.Add(new Venice.DataField { Id = 5, Value = c_Zero });
        var s_Holds = new Venice.ReferenceObjectData { BlueprintTransform = new() { right = new() { x = 1 }, up = new() { y = 1 }, forward = new() { z = 1 }, trans = new() } };
        s_Holds.Blueprint.SetValue(s_SetupPartition.PartitionGuid, s_Setup.InstanceId);
        var s_Part = new Venice.WorldPartReferenceObjectData();
        var s_Like = new Venice.SubWorldData { Name = "Levels/MP_Dock/Brawl" };
        var s_Template = m_Target.Add("levels/mp_dock/brawl", s_Like, s_Gives, s_Holds, s_Part);
        s_Like.Descriptor.SetValue(s_Template.PartitionGuid, s_Gives.InstanceId);
        s_Like.Objects.AddRef(new CtrRefBase(s_Template.PartitionGuid, s_Part.InstanceId));
        s_Like.Objects.AddRef(new CtrRefBase(s_Template.PartitionGuid, s_Holds.InstanceId));
        s_Like.PropertyConnections.Add(new Venice.PropertyConnection { Source = To(s_Template.PartitionGuid, s_Gives), Target = To(s_Template.PartitionGuid, s_Holds), SourceFieldId = 5, TargetFieldId = 6 });
        s_Like.LinkConnections.Add(new Venice.LinkConnection { Source = To(s_Template.PartitionGuid, s_Holds), Target = To(s_Template.PartitionGuid, s_Part), SourceFieldId = 9 });

        var s_Converted = RimeLib.Serialization.Conversion.PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0).Convert(s_Layer);
        var s_Built = EngineInterfaceRegistry.Create<ILevelComposer>(EngineType.Frostbite2_0).BuildGameMode("Levels/MP_Yard/Brawl", m_Target.Mounter, s_Template, m_Source.Mounter, s_Fights,
            "Levels/MP/MP_Yard/Brawl", [s_Converted], new Dictionary<int, int>(), TextWriter.Null);
        Assert.EndsWith($"({p_X},0,0))", s_Built.Instances.OfType<Venice.InterfaceDescriptorData>().Single().Fields.Single().Value);
    }

    /// <summary>Gives a level of the target game a mode of flags, and another sub-world loaded in it.</summary>
    private void AddCapture(string p_Level, int p_Flags, string? p_Other = null)
    {
        var s_Level = $"levels/mp_{p_Level}/mp_{p_Level}";
        if (!m_Target.Has(s_Level))
            m_Target.Add(s_Level, new Venice.LevelData { Name = s_Level });
        if (!m_Target.Has("gameplay/flag"))
            m_Target.Add("gameplay/flag", new Venice.PrefabBlueprint { Name = "gameplay/flag" });
        var s_Prefab = m_Target["gameplay/flag"];

        var s_Flags = Enumerable.Range(0, p_Flags).Select(_ => new Venice.ReferenceObjectData()).ToArray();
        foreach (var s_Flag in s_Flags)
            s_Flag.Blueprint.SetValue(s_Prefab.PartitionGuid, s_Prefab.PrimaryInstance.InstanceId);
        var s_Name = $"Levels/MP_{char.ToUpperInvariant(p_Level[0])}{p_Level[1..]}/Capture";
        var s_Layer = m_Target.Add(s_Name.ToLowerInvariant() + "/layer", [new Venice.WorldPartData { Name = s_Name + "/Layer" }, .. s_Flags]);
        var s_World = new Venice.SubWorldData { Name = s_Name };
        var s_Part = new Venice.WorldPartReferenceObjectData();
        s_Part.Blueprint.SetValue(s_Layer.PartitionGuid, s_Layer.PrimaryInstance.InstanceId);
        foreach (var s_Flag in s_Flags)
        {
            var s_Link = new Venice.LinkConnection { SourceFieldId = 7 };
            s_Link.Source.SetValue(s_Layer.PartitionGuid, s_Flag.InstanceId);
            s_World.LinkConnections.Add(s_Link);
        }
        m_Target.Add(s_Name.ToLowerInvariant(), s_World, s_Part);
        if (p_Other != null)
            m_Target.Add(p_Other.ToLowerInvariant(), new Venice.SubWorldData { Name = p_Other });

        foreach (var s_Bundle in new[] { s_Name, p_Other }.OfType<string>())
        {
            var s_Setting = new Venice.SubWorldInclusionSetting { EnabledOptions = ["Capture0"] };
            var s_Included = new Venice.SubWorldInclusionSettings();
            var s_Reference = new Venice.SubWorldReferenceObjectData { BundleName = s_Bundle, AutoLoad = true, IsWin32SubLevel = true };
            var s_Partition = m_Target.Extend(s_Level, s_Setting, s_Included, s_Reference);
            s_Included.Settings.AddRef(new CtrRefBase(s_Partition.PartitionGuid, s_Setting.InstanceId));
            s_Reference.InclusionSettings.SetValue(s_Partition.PartitionGuid, s_Included.InstanceId);
        }
    }

    /// <summary>A mode the source has and the template does not.</summary>
    [Fact]
    public void RefusesAModeTheTemplateDoesNotHave() =>
        Assert.Contains("No level has a Domination", Assert.Throws<InvalidDataException>(() => Read("Domination")).Message);

    /// <summary>A mounted game of nothing but the partitions added.</summary>
    private sealed class Game(EngineType p_Engine)
    {
        private readonly Dictionary<string, (IMountedObject Object, DatabasePartitionBase Partition)> m_Partitions = new(StringComparer.OrdinalIgnoreCase);

        public Dictionary<string, string[]> Bundles { get; } = new(StringComparer.OrdinalIgnoreCase);

        public bool Has(string p_Name) => m_Partitions.ContainsKey(p_Name);

        public DatabasePartitionBase this[string p_Name] => m_Partitions[p_Name].Partition;

        /// <summary>Adds instances to a partition there already is.</summary>
        public DatabasePartitionBase Extend(string p_Name, params DataContainerBase[] p_Instances)
        {
            var s_Partition = this[p_Name];
            foreach (var s_Instance in p_Instances)
            {
                var s_Id = new GUID(Guid.Parse($"00000000-0000-0000-0002-{16 * (s_Partition.Instances.Count() + 1):x12}"));
                s_Instance.InstanceId = new DataContainerId.Guid(s_Id);
                if (s_Partition is Bf3 s_Own)
                    s_Own.InstanceMap.Add(new DataContainerId.Guid(s_Id), s_Instance);
                else
                    ((Bf4)s_Partition).InstanceMap.Add(s_Instance.InstanceId, s_Instance);
            }
            return s_Partition;
        }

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
                    s_Own.InstanceMap.Add(new DataContainerId.Guid(At(i)), p_Instances[i]);
                else
                    ((Bf4)s_Partition).InstanceMap.Add(p_Instances[i].InstanceId, p_Instances[i]);
            }

            // Written when it is read, as tests go on filling partitions in.
            var s_Variant = Stub.Of<IObjectVariant>((p_Method, p_Args) => p_Method.Invoke(
                new BundlePartitionVariant(new MemoryObject(EngineInterfaceRegistry.Create<IPartitionGenerator>(p_Engine).ToBytes(s_Partition)), ""), p_Args));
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
