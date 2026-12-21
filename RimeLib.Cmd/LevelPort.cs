using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RimeLib.Cmd
{
    /// <summary>
    /// What port_level reads: a level of a Frostbite 2013.2 game to build for a Frostbite 2 game, with a level of
    /// that game as the template for what the source has no counterpart of. <see cref="Commands"/> writes it out as
    /// the commands that build it, so a port can be read, changed and run by hand.
    /// </summary>
    public sealed class LevelPort
    {
        /// <summary>The level to convert, e.g. levels/mp/mp_prison/mp_prison.</summary>
        public string Source { get; set; } = "";

        /// <summary>The level to build, cased as its assets are to be named, e.g. Levels/MP_Prison/MP_Prison.</summary>
        public string Target { get; set; } = "";

        /// <summary>The template level, e.g. levels/mp_subway/mp_subway.</summary>
        public string Template { get; set; } = "";

        /// <summary>The ids mount_game gave the game to convert from and the one to build for.</summary>
        public int SourceGame { get; set; } = 1;
        public int TargetGame { get; set; } = 2;

        /// <summary>Files, relative to the recipe's: see set_light_probes and set_lightmaps.</summary>
        public string? LightProbes { get; set; }
        public string? Lightmaps { get; set; }
        public bool LiveRadiosity { get; set; }

        /// <summary>See let_go, set_collision_object and set_light_emitter.</summary>
        public List<string> LetGo { get; set; } = new();
        public string? CollisionObject { get; set; }
        public string? LightEmitter { get; set; }

        /// <summary>Name prefixes the target game has its own content for, left out of every conversion.</summary>
        public List<string> Skip { get; set; } = new()
        {
            "sound/vo", "sound/audiosystem", "sound/master", "sound/mixer", "sound/streampools/", "ui/", "characters/", "weapons/",
            "gameplay/", "vehicles/", "fx/vehicles", "levels/frontend", "fx/soldier", "fx/weapons", "xp4/fx/tiretrails", "levels/mp/levellayerinclusion",
        };

        /// <summary>More partitions to convert into the main bundle.</summary>
        public List<string> Roots { get; set; } = new();

        /// <summary>Partitions of the target game the main bundle holds first.</summary>
        public List<string> TargetRoots { get; set; } = new() { "sound/audiosystem", "sound/mixers/ambienttype_mixer" };

        /// <summary>The instance of the template level that is its animated skeleton database.</summary>
        public string? SkeletonDatabase { get; set; }

        public TerrainPort? Terrain { get; set; }
        public List<BundlePort> Bundles { get; set; } = new();
        public List<ModePort> Modes { get; set; } = new();
        public LoadingPort? LoadingMusic { get; set; }
        public LoadingPort? LoadingPicture { get; set; }

        /// <summary>The template's bundles to take as they are, by how their names end, before and after the loading screen's.</summary>
        public List<string> Clone { get; set; } = new() { "GameConfigLight_Win32", "Settings_Win32" };
        public List<string> CloneLast { get; set; } = new() { "UiPlaying", "UiEndOfRound", "UiPreEndOfRound" };

        /// <summary>How many entries to list per kind of loss.</summary>
        public int Top { get; set; } = 5;

        public sealed class TerrainPort
        {
            /// <summary>The terrain, from the target's folder, e.g. MP_Prison_Terrain_8k/MP_Prison_Terrain_8k; the source's has the same name.</summary>
            public string Name { get; set; } = "";

            /// <summary>The target game's terrain it draws like, e.g. levels/xp5_004/xp5_004_terrain/xp5_004_terrain.</summary>
            public string Template { get; set; } = "";

            /// <summary>The instancing method its scattered meshes draw with (scatter_meshes); null to scatter none.</summary>
            public int? Scatter { get; set; }

            /// <summary>Its shaders and the target game's to draw them like (add_converted_shaders).</summary>
            public Dictionary<string, string> Shaders { get; set; } = new();
        }

        /// <summary>A bundle of converted content, named alike in both levels.</summary>
        public sealed class BundlePort
        {
            public string Name { get; set; } = "";

            /// <summary>Name prefixes to leave out beside the port's, '!' for one to convert after all.</summary>
            public List<string> Skip { get; set; } = new();

            /// <summary>The template's sub-world this one is included like, for a bundle that is one.</summary>
            public string? IncludedLike { get; set; }
        }

        /// <summary>A game mode's sub-world, built from the template's of the same name (build_game_mode).</summary>
        public sealed class ModePort
        {
            public string Name { get; set; } = "";

            /// <summary>The source's sub-world that links the mode's objects, and its layer that holds them, by name in the source's folder.</summary>
            public string Source { get; set; } = "";
            public string Layer { get; set; } = "";

            /// <summary>The bundle of the source mode's sub-world, e.g. TeamDeathmatch0.</summary>
            public string Mode { get; set; } = "";

            /// <summary>The target game's setup of the mode, whose weapons and effects the main bundle holds.</summary>
            public string Setup { get; set; } = "";
            public Dictionary<string, string> Fields { get; set; } = new();
        }

        /// <summary>A loading screen bundle: the template's with some of its content exchanged for the source's.</summary>
        public sealed class LoadingPort
        {
            /// <summary>The template's bundle, by how its name ends.</summary>
            public string Bundle { get; set; } = "";
            public List<string> RemovePartitions { get; set; } = new();
            public List<string> RemoveResources { get; set; } = new();
            public List<string> RemoveChunks { get; set; } = new();
            public string Convert { get; set; } = "";
            public List<string> Skip { get; set; } = new();

            /// <summary>Whether the converted names move into the target's folder.</summary>
            public bool Move { get; set; }

            /// <summary>Partitions to add from .json files, relative to the recipe's, by name.</summary>
            public Dictionary<string, string> Add { get; set; } = new();
        }

        /// <summary>The commands that build the level, for a session with both games mounted.</summary>
        /// <param name="p_Output">The folder to write the superbundle under.</param>
        /// <param name="p_Folder">The folder the port's files are relative to.</param>
        public IEnumerable<string> Commands(string p_Output, string p_Folder)
        {
            string File(string p_Name) => Quote(Path.Combine(p_Folder, p_Name).Replace('\\', '/'));
            var (s_SourceFolder, s_TargetFolder, s_TemplateFolder) = (Folder(Source), Folder(Target), Folder(Template));
            var s_Level = Target.ToLowerInvariant();
            var s_Main = "Win32/" + Target;
            var s_Move = $"{s_SourceFolder}={s_TargetFolder}";
            var s_Moves = $"{s_Move},sound/={s_TargetFolder}Sound/";
            var s_Skip = Skip.Concat([s_SourceFolder + "gameplay", Source + "/materialgrid", "animations/warsawanimations", s_SourceFolder + "minimaps"]).ToList();
            // Only the main bundle holds the level's radiosity.
            string Skips(IEnumerable<string>? p_More = null) => string.Join(",", s_Skip.Append(Source + "/enlighten").Concat(p_More ?? []));

            yield return $"build_sb {s_Main} Frostbite2_0 {Quote(p_Output)}";
            yield return "translate_shaders";
            if (LightProbes != null)
                yield return $"set_light_probes {File(LightProbes)}";
            if (Lightmaps != null)
                yield return $"set_lightmaps {File(Lightmaps)}";
            if (LiveRadiosity)
                yield return "set_live_radiosity";
            if (LetGo.Count > 0)
                yield return $"let_go {string.Join(",", LetGo)}";
            if (CollisionObject != null)
                yield return $"set_collision_object {CollisionObject}";
            if (LightEmitter != null)
                yield return $"set_light_emitter {LightEmitter}";
            var s_Terrain = Terrain == null ? "" : s_SourceFolder + Terrain.Name.ToLowerInvariant();
            if (Terrain?.Scatter is { } s_Scatter)
                yield return $"scatter_meshes {s_Terrain} {s_Scatter}";

            yield return $"build_bundle {s_Main}";
            foreach (var s_Root in TargetRoots)
                yield return $"reference_existing_partition {s_Root} {TargetGame}";
            yield return $"reference_converted_partition {string.Join(",", new[] { Source, Source + "/meshvariationdb_win32" }.Concat(Roots))} {SourceGame} {string.Join(",", s_Skip)} {s_Moves} {Top}";
            yield return $"build_material_grid {Target}/MaterialGrid_Win32/Grid all {TargetGame} {s_Level} true";
            foreach (var (s_Name, s_Like) in Modes.Select(p_M => (p_M.Name, p_M.Name)).Concat(Bundles.Where(p_B => p_B.IncludedLike != null).Select(p_B => (p_B.Name, p_B.IncludedLike!))))
                yield return $"add_sub_world {s_Level} {s_TargetFolder}{s_Name} {TargetGame} {Template} {s_TemplateFolder}{s_Like}";
            if (Terrain != null)
                yield return $"add_template_visual_terrain {s_TargetFolder}{Terrain.Name} {Terrain.Template}.visual {TargetGame} {s_Terrain}.decals {SourceGame} \"=*\" {s_Terrain} {s_Terrain}.layercombinations_win32 {s_Move} true {(Terrain.Scatter != null ? "true" : "false")}";
            yield return $"set_reference {s_Level} SoundStates sound/soundstates {TargetGame}";
            yield return $"set_reference {s_Level} VoiceOverSystem sound/vo/vo_system {TargetGame}";
            if (SkeletonDatabase != null)
                yield return $"set_reference {s_Level} AnimatedSkeletonDatabase {Template} {TargetGame} {SkeletonDatabase}";
            yield return $"add_minimap {s_Level} {s_SourceFolder}minimaps/win32/minimap_minimap2dtexture {SourceGame} {Template} {TargetGame}";
            yield return $"reference_existing_partition animations/antanimations {TargetGame} true animations/antanimations/";
            yield return $"reference_bundle_partitions win32/{Template} animations/antanimations/,weapon_shaderstateassets/ {TargetGame}";
            yield return $"set_reference {s_Level} AntProjectAssets animations/antanimations {TargetGame}";
            foreach (var s_Mode in Modes)
                yield return $"hoist_content {s_Mode.Setup} SoldierWeaponBlueprint,EffectBlueprint {TargetGame}";
            yield return $"add_variation_entries {s_Level}/meshvariationdb_win32 {Template}/meshvariationdb_win32 {TargetGame}";
            yield return "build";

            foreach (var s_Bundle in Bundles)
            {
                var s_From = s_SourceFolder + s_Bundle.Name.ToLowerInvariant();
                yield return $"convert_bundle Win32/{s_TargetFolder}{s_Bundle.Name} {s_Main} {s_From},{s_From}/meshvariationdb_win32 {SourceGame} {Skips(s_Bundle.Skip)} {s_Moves} {Top}";
            }

            foreach (var s_Mode in Modes)
            {
                var (s_Name, s_Like) = (s_TargetFolder + s_Mode.Name, s_TemplateFolder + s_Mode.Name.ToLowerInvariant());
                yield return $"build_bundle Win32/{s_Name}";
                yield return $"add_dependency_bundle {s_Main}";
                yield return $"reference_converted_partition {s_SourceFolder}{s_Mode.Layer} {SourceGame} {Skips()} {s_Moves} {Top}";
                yield return $"reference_existing_partition {s_Mode.Setup} {TargetGame}";
                yield return $"reference_existing_partition {s_Like}/meshvariationdb_win32 {TargetGame}";
                yield return $"build_game_mode {s_Name} {TargetGame} {s_Like} {SourceGame} {s_SourceFolder}{s_Mode.Source} {s_SourceFolder}{s_Mode.Mode} {s_TargetFolder.ToLowerInvariant()}{s_Mode.Layer} {string.Join(",", s_Mode.Fields.Select(p_F => $"{p_F.Key}={p_F.Value}"))}".TrimEnd();
                yield return $"add_variation_entries {s_Like}/meshvariationdb_win32 {Template}/meshvariationdb_win32 {TargetGame}";
                yield return $"derive_registry_container {s_Name.ToLowerInvariant()} {TargetGame}";
                yield return $"collect_drawn_shaders {TargetGame}";
                yield return "build";
            }

            if (Clone.Count > 0)
                yield return $"clone_bundles win32/{Template}_ {s_Main}_ {string.Join(",", Clone)} {TargetGame}";
            foreach (var s_Loading in new[] { LoadingMusic, LoadingPicture }.OfType<LoadingPort>())
            {
                yield return $"build_bundle {s_Main}_{s_Loading.Bundle}";
                yield return $"clone_bundle win32/{Template}_{s_Loading.Bundle.ToLowerInvariant()} {TargetGame}";
                foreach (var s_Partition in s_Loading.RemovePartitions)
                    yield return $"remove_partition {s_Partition}";
                foreach (var s_Resource in s_Loading.RemoveResources)
                    yield return $"remove_resource {s_Resource}";
                foreach (var s_Chunk in s_Loading.RemoveChunks)
                    yield return $"remove_chunk {s_Chunk}";
                yield return $"reference_converted_partition {s_Loading.Convert} {SourceGame} {(s_Loading.Skip.Count > 0 ? string.Join(",", s_Loading.Skip) : "\"\"")} {(s_Loading.Move ? s_Move : "")}".TrimEnd();
                foreach (var (s_Name, s_File) in s_Loading.Add)
                    yield return $"add_json_partition {s_Name} {File(s_File)}";
                yield return "build";
            }

            if (CloneLast.Count > 0)
                yield return $"clone_bundles win32/{Template}_ {s_Main}_ {string.Join(",", CloneLast)} {TargetGame}";

            // The main bundle again, for what depends on all the others.
            yield return $"build_bundle {s_Main}";
            yield return $"add_variation_entries {s_Level}/meshvariationdb_win32 * {TargetGame}";
            yield return $"build_emitter_system {Target}/EmitterSystem_Win32 {Template}/emittersystem_win32 {TargetGame} {SourceGame}";
            yield return $"set_reference {s_Level} EmitterSystemAsset {s_Level}/emittersystem_win32 {TargetGame}";
            yield return $"build_shader_database {s_Level}/shaderdb true {TargetGame} systems/{(Terrain == null ? "" : "," + Folder(Terrain.Template))}";
            yield return $"add_shader_textures {s_Level}/shaderdb * {TargetGame}";
            if (Terrain is { Shaders.Count: > 0 })
                yield return $"add_converted_shaders {s_Level}/shaderdb {Source}/shaderdb {SourceGame} \"{string.Join(";", Terrain.Shaders.Select(p_S => $"{p_S.Key}={p_S.Value}"))}\" {TargetGame} {s_Move}";
            yield return $"add_translated_shaders {s_Level}/shaderdb {TargetGame}";
            yield return "build";
            yield return "build";
        }

        private static string Folder(string p_Name) => p_Name[..(p_Name.LastIndexOf('/') + 1)];

        private static string Quote(string p_Value) => p_Value.Contains(' ') ? $"\"{p_Value}\"" : p_Value;
    }
}
