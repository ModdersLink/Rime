using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Commands.Base;
using RimeLib.Cmd.Commands.BundleBuilding;
using RimeLib.Cmd.Commands.SbBuilding;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using BuildBundleContent = RimeLib.Cmd.Commands.BundleBuilding.BuildCommand;
using BuildSuperbundle = RimeLib.Cmd.Commands.SbBuilding.BuildCommand;
using RemoveBundleChunk = RimeLib.Cmd.Commands.BundleBuilding.RemoveChunkCommand;

namespace RimeLib.Cmd
{
    /// <summary>
    /// A level of a Frostbite 2013.2 game to build for a Frostbite 2 game, with a level of that game as the template for
    /// what the source has no counterpart of. <see cref="LevelPortReader"/> fills it in from the games, and
    /// <see cref="Steps"/> are the commands that build it.
    /// </summary>
    internal sealed class LevelPort
    {
        /// <summary>The level to convert, e.g. levels/mp/mp_prison/mp_prison.</summary>
        public string Source { get; set; } = "";

        /// <summary>The folder of the source's own content, as <see cref="LevelFolder"/> finds it.</summary>
        public string SourceFolder { get; set; } = "";

        /// <summary>The level to build, cased as its assets are to be named, e.g. Levels/MP_Prison/MP_Prison.</summary>
        public string Target { get; set; } = "";

        /// <summary>The template level, e.g. levels/mp_subway/mp_subway.</summary>
        public string Template { get; set; } = "";

        /// <summary>The ids mount_game gave the game to convert from and the one to build for.</summary>
        public int SourceGame { get; set; } = 1;
        public int TargetGame { get; set; } = 2;

        /// <summary>The engine of the game the superbundle is for.</summary>
        public EngineType TargetEngine { get; set; } = EngineType.Frostbite2_0;

        /// <summary>The flags to raise by metres (build_game_mode).</summary>
        public string? Raise { get; set; }

        /// <summary>What of the source's the target game has its own of, left out of every conversion (leave_out).</summary>
        public List<string> Skip { get; set; } = new();

        /// <summary>More partitions to convert into the main bundle.</summary>
        public List<string> Roots { get; set; } = new();

        /// <summary>Partitions of the target game the main bundle holds first.</summary>
        public List<string> TargetRoots { get; set; } = new();

        /// <summary>The instance of the template level that is its animated skeleton database.</summary>
        public string? SkeletonDatabase { get; set; }

        public TerrainPort? Terrain { get; set; }
        public List<BundlePort> Bundles { get; set; } = new();
        public List<ModePort> Modes { get; set; } = new();
        public LoadingPort? LoadingMusic { get; set; }
        public LoadingPort? LoadingPicture { get; set; }

        /// <summary>The template's bundles to take as they are, by how their names end.</summary>
        public List<string> Clone { get; set; } = new();

        /// <summary>The target game's assets the template level names: its sound states, voice-over system and animations.</summary>
        public string? SoundStates { get; set; }
        public string? VoiceOverSystem { get; set; }
        public string? Animations { get; set; }

        /// <summary>The folders of the shader variations the template level holds for the game's weapons.</summary>
        public List<string> WeaponShaders { get; set; } = new();

        /// <summary>The source's picture of the level from above.</summary>
        public string? Minimap { get; set; }

        /// <summary>The source's meshes its effects throw (throw_meshes).</summary>
        public List<string> Thrown { get; set; } = new();

        /// <summary>How many entries to list per kind of loss.</summary>
        public int Top { get; set; } = 5;

        public sealed class TerrainPort
        {
            /// <summary>The terrain, from the target's folder, e.g. MP_Prison_Terrain_8k/MP_Prison_Terrain_8k; the source's has the same name.</summary>
            public string Name { get; set; } = "";

            /// <summary>The target game's terrain it draws like.</summary>
            public string Template { get; set; } = "";

            /// <summary>The instancing method its scattered meshes draw with (scatter_meshes); null to scatter none.</summary>
            public int? Scatter { get; set; }

            /// <summary>Its shaders and the target game's to draw them like (add_converted_shaders).</summary>
            public Dictionary<string, string> Shaders { get; set; } = new();

            /// <summary>The level's water, which this game draws with the terrain (add_template_visual_terrain); null for none.</summary>
            public string? Water { get; set; }
        }

        /// <summary>A bundle of converted content, named alike in both levels.</summary>
        public sealed class BundlePort
        {
            public string Name { get; set; } = "";

            /// <summary>Name prefixes to leave out beside the port's.</summary>
            public List<string> Skip { get; set; } = new();

            /// <summary>The mode this one is loaded in, for a bundle that is one's alone.</summary>
            public ModePort? Mode { get; set; }
        }

        /// <summary>A game mode's sub-world, built from one of the target game's (build_game_mode).</summary>
        public sealed class ModePort
        {
            public string Name { get; set; } = "";

            /// <summary>The target game's sub-world it is built from, and the level that has it: the template or one whose mode has as many flags.</summary>
            public string Template { get; set; } = "";
            public string TemplateLevel { get; set; } = "";

            /// <summary>The target game's blueprint of the mode, when it is made from that and the template only shows how it is loaded.</summary>
            public string? Blueprint { get; set; }

            /// <summary>The target game's shader variation databases of the vehicles it has.</summary>
            public List<string> Variations { get; set; } = new();

            /// <summary>The target game's bundles that hold how a soldier sits in the vehicles it has: without them the soldier is not drawn in one.</summary>
            public List<string> VehicleAnimations { get; set; } = new();

            /// <summary>The source's sub-world that links the mode's objects, and the layers that hold them, by name in the source's folder.</summary>
            public string Source { get; set; } = "";
            public List<string> Layers { get; set; } = new();

            /// <summary>Name prefixes the layers leave out beside the port's: the source game's setups.</summary>
            public List<string> Skip { get; set; } = new();

            /// <summary>The target game's setups of the mode, whose weapons and effects the main bundle holds.</summary>
            public List<string> Setups { get; set; } = new();

            /// <summary>The bundle of the source mode's sub-world, e.g. TeamDeathmatch0.</summary>
            public string Mode { get; set; } = "";
        }

        /// <summary>A loading screen bundle: the template's with some of its content exchanged for the source's.</summary>
        public sealed class LoadingPort
        {
            /// <summary>The template's bundle, by how its name ends.</summary>
            public string Bundle { get; set; } = "";
            public List<string> RemovePartitions { get; set; } = new();
            public List<string> RemoveResources { get; set; } = new();
            public List<GUID> RemoveChunks { get; set; } = new();
            public string Convert { get; set; } = "";

            /// <summary>Whether the converted names move into the target's folder.</summary>
            public bool Move { get; set; }

            /// <summary>The source's sound configuration to make from the template's (convert_sound_configuration).</summary>
            public (string Source, string Template)? Configuration { get; set; }
        }

        /// <summary>
        /// The folder of a level's own content: the one of its name beside it where it loads its sub-worlds from there, otherwise
        /// the one it is in, which can have another name (XP0/Levels/MP_007/XP0_Caspian).
        /// </summary>
        internal static string LevelFolder(string p_Level, IEnumerable<string> p_SubWorlds) =>
            p_SubWorlds.Any(p_W => p_W.StartsWith(p_Level + "/", StringComparison.OrdinalIgnoreCase)) ? p_Level + "/" : Folder(p_Level);

        /// <summary>The name of the converted level: the template's, with the level's own in place of the template's.</summary>
        /// <param name="p_Taken">Whether the target game has a level of a name: both games can have an XP1_001.</param>
        /// <param name="p_Game">The source game, whose name tells the level from one of the target's.</param>
        internal static string TargetName(string p_Source, string p_Template, Func<string, bool> p_Taken, string p_Game)
        {
            var (s_Ours, s_Theirs) = (p_Source.Split('/')[^1], p_Template.Split('/')[^1]);
            string Named(string p_Name) => string.Join('/', p_Template.Split('/').Select(p_P => p_P.Equals(s_Theirs, StringComparison.OrdinalIgnoreCase) ? p_Name : p_P));
            return p_Taken(Named(s_Ours)) ? Named($"{s_Ours}_{p_Game}") : Named(s_Ours);
        }

        /// <summary>The commands that build the level, for a session with both games mounted.</summary>
        /// <param name="p_Output">The folder to write the superbundle under.</param>
        /// <param name="p_Store">Whether that folder is a store.</param>
        public IEnumerable<Command> Steps(string p_Output, bool p_Store = false)
        {
            var (s_SourceFolder, s_TargetFolder) = (SourceFolder, Folder(Target));
            var s_Level = Target.ToLowerInvariant();
            var s_Main = "Win32/" + Target;
            var s_Move = $"{s_SourceFolder}={s_TargetFolder}";
            var s_Moves = $"{s_Move},sound/={s_TargetFolder}Sound/";
            // A level beside its folder has what is the level's own among the folder's.
            if (Folder(Source) != s_SourceFolder)
                s_Moves += $",{Source}={Target},{Source}/meshvariationdb_win32={Target}/meshvariationdb_win32";
            // One the target names differently is not in its folder by the name it has in the source's.
            else if (!Source.Split('/')[^1].Equals(Target.Split('/')[^1], StringComparison.OrdinalIgnoreCase))
                s_Moves = $"{Source}={Target},{s_Moves}";
            var s_Terrain = Terrain == null ? null : s_SourceFolder + Terrain.Name.ToLowerInvariant();
            var (s_Variations, s_TemplateVariations) = (s_Level + "/meshvariationdb_win32", Template + "/meshvariationdb_win32");
            var s_Shaders = s_Level + "/shaderdb";

            // Only the main bundle holds the level's radiosity.
            var s_Radiosity = Source + "/enlighten";
            ReferenceExistingPartitionCommand Own(string p_Partition) => new() { Name = p_Partition, Id = TargetGame };
            SetReferenceCommand Refers(string p_Field, string p_To, string? p_Instance = null) => new() { Partition = s_Level, Field = p_Field, Target = p_To, Id = TargetGame, Instance = p_Instance };

            yield return new BuildSbCommand { Name = s_Main, Engine = TargetEngine, OutputPath = new DirectoryInfo(p_Output), Target = TargetGame, Store = p_Store };
            yield return new TranslateShadersCommand();
            yield return new SetLiveRadiosityCommand();
            if (Skip.Count > 0)
                yield return new LeaveOutCommand { Prefixes = List(Skip) };
            if (Thrown.Count > 0)
                yield return new ThrowMeshesCommand { Meshes = List(Thrown) };
            if (Terrain?.Scatter is { } s_Method)
                yield return new ScatterMeshesCommand { Visual = s_Terrain, Id = s_Method };

            yield return new BuildBundleCommand { Bundle = s_Main, OwnVariations = true };
            foreach (var s_Root in TargetRoots)
                yield return Own(s_Root);
            yield return new ReferenceConvertedPartitionCommand
                { Name = List(Roots.Prepend(Source + "/meshvariationdb_win32").Prepend(Source)), Id = SourceGame, MoveNames = s_Moves, Top = Top };
            foreach (var (s_Name, s_Mode) in Modes.Select(p_M => (p_M.Name, p_M)).Concat(Bundles.Where(p_B => p_B.Mode != null).Select(p_B => (p_B.Name, p_B.Mode!))))
                yield return new AddSubWorldCommand
                {
                    Level = s_Level, Bundle = s_TargetFolder + s_Name, TemplateId = TargetGame, TemplateLevel = s_Mode.TemplateLevel, TemplateBundle = s_Mode.Template,
                    // Only a mode made from its blueprint takes the source's events.
                    SourceId = s_Mode.Blueprint == null ? 0 : SourceGame, SourceLevel = s_Mode.Blueprint == null ? null : Source, SourceBundle = s_Mode.Blueprint == null ? null : s_SourceFolder + s_Mode.Mode,
                };
            if (Terrain != null)
                yield return new AddTemplateVisualTerrainCommand
                {
                    Terrain = s_TargetFolder + Terrain.Name, Template = Terrain.Template + ".visual", Id = TargetGame, Decals = s_Terrain + ".decals", DecalsId = SourceGame, DecalShaders = "=*",
                    Visual = s_Terrain, LayerCombinations = s_Terrain + ".layercombinations_win32", MoveNames = s_Move, Keep3d = true, Scattering = Terrain.Scatter != null, Water = Terrain.Water,
                };
            if (SoundStates != null)
                yield return Refers("SoundStates", SoundStates);
            if (VoiceOverSystem != null)
                yield return Refers("VoiceOverSystem", VoiceOverSystem);
            if (SkeletonDatabase != null)
                yield return Refers("AnimatedSkeletonDatabase", Template, SkeletonDatabase);
            if (Minimap != null)
                yield return new AddMinimapCommand { Partition = s_Level, Minimap = Minimap, Source = SourceGame, Template = Template, Target = TargetGame };
            if (Animations != null)
                yield return new ReferenceExistingPartitionCommand { Name = Animations, Id = TargetGame, Strict = true, SkipPrefixes = Animations + "/" };
            // What the game leaves to each level's bundle: the weapons' animations and shaders.
            var s_Weapons = (Animations == null ? [] : new[] { Animations + "/" }).Concat(WeaponShaders).ToList();
            if (s_Weapons.Count > 0)
                yield return new ReferenceBundlePartitionsCommand { Bundle = "win32/" + Template, Prefixes = List(s_Weapons), Id = TargetGame };
            if (Animations != null)
                yield return Refers("AntProjectAssets", Animations);
            foreach (var s_Setup in Modes.SelectMany(p_M => p_M.Setups).Distinct())
                yield return new HoistContentCommand { Partition = s_Setup, Types = "SoldierWeaponBlueprint,EffectBlueprint", Id = TargetGame };
            yield return new AddVariationEntriesCommand { Partition = s_Variations, Source = s_TemplateVariations, Id = TargetGame };
            yield return new BuildBundleContent();

            foreach (var s_Bundle in Bundles)
            {
                var s_From = s_SourceFolder + s_Bundle.Name.ToLowerInvariant();
                yield return new ConvertBundleCommand
                {
                    Bundle = $"Win32/{s_TargetFolder}{s_Bundle.Name}", After = s_Main, Partitions = $"{s_From},{s_From}/meshvariationdb_win32", Id = SourceGame,
                    SkipPrefixes = List(s_Bundle.Skip.Prepend(s_Radiosity)), MoveNames = s_Moves, Top = Top,
                };
            }

            foreach (var s_Mode in Modes)
            {
                var (s_Name, s_Like) = (s_TargetFolder + s_Mode.Name, s_Mode.Template.ToLowerInvariant());
                yield return new BuildBundleCommand { Bundle = "Win32/" + s_Name, OwnVariations = true };
                yield return new AddDependencyBundleCommand { Name = s_Main };
                yield return new ReferenceConvertedPartitionCommand { Name = List(s_Mode.Layers.Select(p_L => s_SourceFolder + p_L)), Id = SourceGame, SkipPrefixes = List(s_Mode.Skip.Prepend(s_Radiosity)), MoveNames = s_Moves, Top = Top };
                foreach (var s_Setup in s_Mode.Setups)
                    yield return Own(s_Setup);
                yield return Own(s_Like + "/meshvariationdb_win32");
                foreach (var s_From in s_Mode.VehicleAnimations)
                    yield return new ReferenceBundlePartitionsCommand { Bundle = s_From, Prefixes = Animations + "/", Id = TargetGame };
                yield return new BuildGameModeCommand
                {
                    Name = s_Name, TemplateId = TargetGame, Template = s_Mode.Blueprint ?? s_Like, SourceId = SourceGame, Source = s_SourceFolder + s_Mode.Source, Mode = s_SourceFolder + s_Mode.Mode,
                    Parts = List(s_Mode.Layers.Select(p_L => s_TargetFolder.ToLowerInvariant() + p_L)), Raise = s_Mode.Blueprint == null ? null : Raise,
                };
                yield return new AddVariationEntriesCommand { Partition = s_Like + "/meshvariationdb_win32", Source = s_Mode.TemplateLevel + "/meshvariationdb_win32", Id = TargetGame };
                foreach (var s_Database in s_Mode.Variations)
                    yield return new AddVariationEntriesCommand { Partition = s_Like + "/meshvariationdb_win32", Source = s_Database, Id = TargetGame };
                yield return new DeriveRegistryContainerCommand { Partition = s_Name.ToLowerInvariant(), Id = TargetGame };
                yield return new CollectDrawnShadersCommand { Id = TargetGame };
                yield return new BuildBundleContent();
            }

            var s_Same = Clone.Where(p_B => p_B != c_Playing).ToList();
            if (s_Same.Count > 0)
                yield return new CloneBundlesCommand { From = $"win32/{Template}_", To = s_Main + "_", Names = List(s_Same), Id = TargetGame };
            if (s_Same.Count < Clone.Count)
            {
                yield return new BuildBundleCommand { Bundle = $"{s_Main}_{c_Playing}" };
                yield return new CloneBundleCommand { Bundle = $"win32/{Template}_{c_Playing}", Id = TargetGame };
                yield return new ReferenceInterfaceMoviesCommand { Id = TargetGame };
                yield return new BuildBundleContent();
            }
            foreach (var s_Loading in new[] { LoadingMusic, LoadingPicture }.OfType<LoadingPort>())
            {
                yield return new BuildBundleCommand { Bundle = $"{s_Main}_{s_Loading.Bundle}" };
                yield return new CloneBundleCommand { Bundle = $"win32/{Template}_{s_Loading.Bundle.ToLowerInvariant()}", Id = TargetGame };
                foreach (var s_Partition in s_Loading.RemovePartitions)
                    yield return new RemovePartitionCommand { Name = s_Partition };
                foreach (var s_Resource in s_Loading.RemoveResources)
                    yield return new RemoveResourceCommand { Name = s_Resource };
                foreach (var s_Chunk in s_Loading.RemoveChunks)
                    yield return new RemoveBundleChunk { Guid = s_Chunk };
                yield return new ReferenceConvertedPartitionCommand
                    { Name = s_Loading.Convert, Id = SourceGame, MoveNames = s_Loading.Move ? s_Move : null };
                if (s_Loading.Configuration is var (s_Own, s_Template))
                    yield return new ConvertSoundConfigurationCommand { Name = s_Own, Id = SourceGame, Template = s_Template, TemplateId = TargetGame };
                yield return new BuildBundleContent();
            }

            // The main bundle again, for what depends on all the others.
            yield return new BuildBundleCommand { Bundle = s_Main, OwnVariations = true };
            // The grid holds the damage properties of what is converted, all of which has to be by now.
            yield return new BuildMaterialGridCommand { Partition = Target + "/MaterialGrid_Win32/Grid", Materials = "all", Id = TargetGame, Level = s_Level, Carry = true };
            yield return new AddVariationEntriesCommand { Partition = s_Variations, Source = "*", Id = TargetGame };
            yield return new BuildEmitterSystemCommand { Name = Target + "/EmitterSystem_Win32", Template = Template + "/emittersystem_win32", TemplateId = TargetGame, SourceId = SourceGame };
            yield return Refers("EmitterSystemAsset", s_Level + "/emittersystem_win32");
            yield return new BuildShaderDatabaseCommand
                { Name = s_Shaders, AllSolutions = true, Id = TargetGame, Always = List(Terrain == null ? ["systems/"] : ["systems/", Folder(Terrain.Template)]) };
            yield return new AddShaderTexturesCommand { Name = s_Shaders, Partition = "*", Id = TargetGame };
            if (Terrain is { Shaders.Count: > 0 })
                yield return new AddConvertedShadersCommand
                {
                    Name = s_Shaders, Source = Source + "/shaderdb", Id = SourceGame, Templates = string.Join(";", Terrain.Shaders.Select(p_S => $"{p_S.Key}={p_S.Value}")),
                    TemplateId = TargetGame, MoveNames = s_Move,
                };
            yield return new AddTranslatedShadersCommand { Name = s_Shaders, TemplateId = TargetGame };
            yield return new BuildBundleContent();
            yield return new BuildSuperbundle();
        }

        /// <summary>The bundle a level has for the interface while it is played.</summary>
        private const string c_Playing = "uiplaying";

        private static string List(IEnumerable<string> p_Names) => string.Join(",", p_Names);

        private static string Folder(string p_Name) => p_Name[..(p_Name.LastIndexOf('/') + 1)];
    }
}
