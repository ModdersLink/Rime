using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Commands.Base;
using RimeLib.Cmd.Commands.BundleBuilding;
using RimeLib.Cmd.Commands.SbBuilding;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Building;
using BuildBundleContent = RimeLib.Cmd.Commands.BundleBuilding.BuildCommand;
using BuildSuperbundle = RimeLib.Cmd.Commands.SbBuilding.BuildCommand;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Makes a new level with flat ground, light and game modes in a superbundle of its own. " +
                        "Request: {id, level, title?, width, length, modes: [the map list's names], allAnimations?: true for those of the campaign too}. The report is written beside the request.")]
    public class CreateLevelCommand : JsonCommand<NewLevelRequest>
    {
        /// <summary>The share of the time that the level's own parts take, before the content of the game is added.</summary>
        private const double c_Parts = 0.65;

        // The output directory is the mod's superbundle folder, so the report goes beside the request.
        protected override string GetReportPath(string p_Output) =>
            Path.Combine(Path.GetDirectoryName(Path.GetFullPath(Input!))!, "create_level.json");

        protected override object Run(GameContext p_Game, NewLevelRequest p_Request, string p_Output, TextWriter p_Writer) =>
            Create((BaseContext)p_Game.Parent!, p_Game.GetMounter(), p_Request, p_Output, p_Writer, new WorkProgress(((BaseContext)p_Game.Parent!).Progress));

        /// <summary>Makes the level from the game that the mounter has, and writes its superbundles under the folder.</summary>
        /// <exception cref="BuildException">The request or the game does not have what the level needs.</exception>
        /// <param name="p_Catalog">The path of the catalog that takes the payloads and the chunks (see <see cref="BuildSuperbundle.Catalog"/>); null to embed them.</param>
        /// <param name="p_Checked">Whether to stop before a level that the game would crash with is written (see <see cref="CheckLevelCommand"/>).</param>
        internal static NewLevelReport Create(BaseContext p_Base, IEngineMounter p_Game, NewLevelRequest p_Request, string p_Output, TextWriter p_Writer, WorkProgress p_Progress, string? p_Catalog = null, bool p_Checked = false)
        {
            var s_Watch = Stopwatch.StartNew();
            var s_Engine = p_Game.GetEngineType();

            // The content of a level comes from everywhere in the game, which stays mounted without the level.
            var s_Path = p_Game.GetGamePath();
            var (s_Game, s_GameId) = p_Base.Kept($"{s_Path}\n{s_Engine}", () =>
            {
                var s_Whole = EngineInterfaceRegistry.Create<IEngineMounter>(s_Engine);
                s_Whole.Mount(s_Path, true, s_Engine).GetAwaiter().GetResult();
                return s_Whole;
            });
            var s_Mounter = s_Game.Copy();
            var s_Id = p_Base.RegisterMounter(s_Mounter);
            var s_Folder = Directory.CreateTempSubdirectory("rime_level_");

            try
            {
                var s_Partitions = p_Base.PartitionsOf(s_Mounter);
                var s_Assets = (p_Request.Assets ?? []).Select(p_Asset => s_Mounter.TryGetPartitionByGuid(AssetIds.Reference(p_Asset), out var s_Name, out _)
                    ? s_Name
                    : throw new BuildException(BuildError.InvalidInput, $"The game has no partition {p_Asset}.", Field: "assets")).ToList();
                // With a catalog, the chunks are written with all the rest at the end, and only mounted until then.
                var (s_Report, s_Prefabs, s_Ground, s_Chunks, s_Added) = NewLevel.WriteParts(s_Mounter, p_Request, s_Partitions.Reader, s_Partitions.Writer, s_Folder.FullName,
                    p_Catalog == null ? p_Output : null, p_Writer, p_Progress.Part(0, c_Parts));
                foreach (var s_Superbundle in s_Report.Superbundles)
                {
                    var s_Root = s_Superbundle == s_Report.Superbundle || p_Catalog != null ? s_Folder.FullName : p_Output;
                    s_Mounter.MountStandaloneSuperbundle(s_Superbundle, Path.Combine(s_Root, s_Superbundle + ".sb"), true).GetAwaiter().GetResult();
                }

                var s_Build = new BuildSuperbundle
                {
                    Chunks = $"Win32/Chunks/{s_Report.Level![(s_Report.Level.LastIndexOf('/') + 1)..]}_Mips", Catalog = p_Catalog,
                    // As they are mounted, so that they are not compressed a second time.
                    Beside = p_Catalog == null ? null : (s_Chunks.GetSbName(), s_Chunks.GetChunks().Keys.ToDictionary(p_C => p_C, p_C => (IChunkObject)MountedTextures.WholeChunk(s_Mounter, p_C))),
                };
                var s_Steps = Steps(s_Report, s_Prefabs, s_Ground, s_Assets, s_Added, s_Id, s_Engine, p_Output, p_Request.AllAnimations)
                    .Concat(p_Checked ? [new CheckLevelCommand { Level = s_Report.Level, GameId = s_GameId, Import = p_Request.Import }] : Array.Empty<Command>()).Append(s_Build).ToList();
                using var s_Cache = PartitionCache.Begin();
                RunSteps(p_Base, s_Steps, p_Writer, p_Progress.Part(c_Parts, 1));
                var s_Superbundles = (p_Catalog == null ? s_Build.Written.Concat(s_Report.Superbundles.Skip(1)) : s_Build.Written).ToArray();
                return s_Report with { Superbundles = s_Superbundles, Files = NewLevelReport.FilesOf(s_Superbundles), Seconds = System.Math.Round(s_Watch.Elapsed.TotalSeconds, 1) };
            }
            finally
            {
                p_Base.DeregisterMounter(s_Id);
                s_Folder.Delete(true);
            }
        }

        /// <returns>The context after the last step.</returns>
        internal static ExecutionContext RunSteps(ExecutionContext p_Context, IReadOnlyList<Command> p_Steps, TextWriter p_Writer, WorkProgress? p_Progress = null)
        {
            var s_Context = p_Context;

            foreach (var (i, s_Step) in p_Steps.Index())
            {
                p_Progress?.Report((double)i / p_Steps.Count, $"Putting the level together, step {i + 1} of {p_Steps.Count}");
                p_Writer.WriteLine($"> {CommandUtils.Format(s_Step)}");
                var s_Watch = Stopwatch.StartNew();
                if (!s_Step.Execute(ref s_Context, p_Writer))
                    throw new BuildException(s_Step.Error ?? new BuildError(BuildError.Unsupported, $"The step {CommandUtils.GetCommandName(s_Step.GetType())} failed, see the log."));
                p_Writer.WriteLine($"  took {s_Watch.Elapsed.TotalSeconds:0.0} s");
            }

            return s_Context;
        }

        private static IEnumerable<Command> Steps(NewLevelReport p_Level, IReadOnlyDictionary<string, IReadOnlyList<string>> p_Prefabs, LevelGround p_Ground, IReadOnlyList<string> p_Assets, IReadOnlyList<string> p_Added, int p_Id, EngineType p_Engine, string p_Output, bool p_AllAnimations)
        {
            var s_Template = EngineInterfaceRegistry.Create<INewLevel>(p_Engine).Template;
            var s_Main = p_Level.Superbundle!;
            var s_Level = p_Level.Level!.ToLowerInvariant();
            var s_Shaders = s_Level + "/shaderdb";
            var s_Unused = p_AllAnimations ? null : string.Join(",", s_Template.Unused);

            yield return new BuildSbCommand { Name = s_Main, Engine = p_Engine, Cas = true, OutputPath = new DirectoryInfo(p_Output), Target = p_Id };

            yield return new BuildBundleCommand { Bundle = s_Main, OwnVariations = true };
            foreach (var s_Superbundle in s_Template.Superbundles)
                yield return new AddDependencySuperbundleCommand { Name = s_Superbundle };
            yield return new ReferenceExistingPartitionCommand { Name = s_Level, Id = p_Id, SkipPrefixes = s_Unused };
            var s_Growth = p_Ground.Growth.Values.SelectMany(p_G => p_G).Select(p_G => p_G.Mesh.ToLowerInvariant()).Distinct().Order(StringComparer.Ordinal);
            foreach (var s_Name in s_Template.Named.Concat(s_Growth).Concat(p_Assets).Concat(p_Added))
                yield return new ReferenceExistingPartitionCommand { Name = s_Name, Id = p_Id, SkipPrefixes = s_Unused };
            yield return new BuildMaterialGridCommand { Partition = p_Level.Level + "/MaterialGrid_Win32/Grid", Materials = "all", Id = p_Id, Level = s_Level, Carry = true };
            yield return new ReferenceBundlePartitionsCommand { Bundle = "win32/" + s_Template.Level, Prefixes = string.Join(",", s_Template.Weapons), Id = p_Id };
            foreach (var s_Mode in p_Level.Modes)
                yield return new HoistContentCommand { Partition = s_Mode.Partition, Types = "SoldierWeaponBlueprint,EffectBlueprint,UI*,VeniceUI*,ShaderGraph", Id = p_Id };
            yield return new BuildMeshVariationDbCommand { Partition = s_Level, Id = p_Id };
            yield return new BuildBundleContent();

            foreach (var s_Mode in p_Level.Modes)
            {
                yield return new BuildBundleCommand { Bundle = "Win32/" + s_Mode.Bundle, OwnVariations = true };
                yield return new AddDependencyBundleCommand { Name = s_Main };
                foreach (var s_Superbundle in s_Template.Superbundles)
                    yield return new AddDependencySuperbundleCommand { Name = s_Superbundle };
                yield return new ReferenceExistingPartitionCommand { Name = s_Mode.Partition, Id = p_Id, SkipPrefixes = s_Unused };
                foreach (var s_Prefab in p_Prefabs[s_Mode.Bundle])
                    yield return new ReferenceExistingPartitionCommand { Name = s_Prefab, Id = p_Id, SkipPrefixes = s_Unused };
                yield return new BuildMeshVariationDbCommand { Partition = s_Mode.Partition, Id = p_Id };
                yield return new CollectDrawnShadersCommand { Id = p_Id };
                yield return new DeriveRegistryContainerCommand { Partition = s_Mode.Partition, Id = p_Id };
                yield return new BuildBundleContent();
            }

            yield return new CloneBundlesCommand { From = $"win32/{s_Template.Level}_", To = s_Main + "_", Names = string.Join(",", s_Template.Bundles), Id = p_Id };

            // The main bundle again, for what depends on all the others.
            yield return new BuildBundleCommand { Bundle = s_Main, OwnVariations = true };
            // Scripts draw with the shaders among the assets, which nothing in the level does.
            yield return new BuildShaderDatabaseCommand
            {
                Name = s_Shaders, AllSolutions = true, Id = p_Id, Textures = p_Ground.Textures, Ground = p_Level.Terrain!.Visual,
                Always = string.Join(",", p_Ground.Shaders.Prepend(s_Template.Terrain[..(s_Template.Terrain.LastIndexOf('/') + 1)]).Prepend("systems/").Concat(p_Assets)),
            };
            yield return new AddShaderTexturesCommand { Name = s_Shaders, Partition = "*", Id = p_Id };
            yield return new DeriveRegistryContainerCommand { Partition = s_Level, Id = p_Id, Also = string.Join(',', p_Assets) };
            yield return new BuildBundleContent();
        }
    }
}
