using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Commands.Base;
using RimeLib.Cmd.Commands.BundleBuilding;
using RimeLib.Cmd.Commands.SbBuilding;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Toolkit.Authoring;
using BuildBundleContent = RimeLib.Cmd.Commands.BundleBuilding.BuildCommand;
using BuildSuperbundle = RimeLib.Cmd.Commands.SbBuilding.BuildCommand;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Copies objects of the game with all that they need into a superbundle with one bundle, which a level can load while it runs.")]
    public class BuildObjectCommand : JsonCommand<ObjectRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Join(p_Output, BuildReport.FileName);

        protected override object Run(GameContext p_Game, ObjectRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            if (p_Request.Picture is { } s_Picture)
            {
                GroundPicture.Build(p_Game.GetMounter(), "Win32/" + p_Request.Name, s_Picture, p_Request.Folder, p_Output);
                return Report(p_Request.Name, p_Output, [], [s_Picture.Id]);
            }

            if (p_Request.Border is { } s_Border)
                return Report(p_Request.Name, p_Output, [], BorderPicture.Build(p_Game.GetMounter(), "Win32/" + p_Request.Name, s_Border, p_Output));

            if (p_Request.Minimap is { } s_Minimap)
                return MinimapPictures.Build(p_Game.GetMounter(), "Win32/" + p_Request.Name, s_Minimap, p_Request.Folder, p_Output);

            var s_Base = (BaseContext)p_Game.Parent!;
            var s_Engine = p_Game.GetMounter().GetEngineType();

            if (p_Request.Water is { } s_Water)
            {
                WaterBuild.Build(p_Game.GetMounter(), "Win32/" + p_Request.Name, p_Request.Name, s_Water, p_Output);
                return Report(p_Request.Name, p_Output, [], []);
            }

            if (p_Request.WaterLook is { } s_Look)
            {
                var (s_Level, _) = s_Base.KeptForObjects($"{p_Game.GetMounter().GetGamePath()}\n{s_Look.Source}",
                    () => Mount(p_Game.GetMounter().GetGamePath(), s_Engine, [s_Look.Source]));
                WaterBuild.BuildLook(s_Level, "Win32/" + p_Request.Name, p_Request.Name, s_Look, p_Output);
                return Report(p_Request.Name, p_Output, [], []);
            }

            var s_World = Require<ILevelWorld>(p_Game.GetMounter());
            var s_Sources = p_Request.Objects.Select(p_O => p_O.Source).Distinct().Order(StringComparer.Ordinal).ToList();
            var s_Path = p_Game.GetMounter().GetGamePath();
            var (s_Mounter, s_Id) = s_Base.KeptForObjects(string.Join('\n', s_Sources.Prepend(s_Path)), () => Mount(s_Path, s_Engine, s_Sources));

            var s_Partitions = s_Base.PartitionsOf(s_Mounter);
            var s_Objects = p_Request.Objects
                .Select(p_O => (Blueprint: Read(p_O, p_O.Blueprint, "blueprint"), Variation: p_O.Variation is { } s_Variation ? Read(p_O, s_Variation, "variation") : null))
                .ToList();
            var s_Variations = s_Objects.Select(p_O => p_O.Variation).OfType<DatabasePartitionBase>().ToList();

            DatabasePartitionBase Read(ObjectSource p_Object, Guid p_Partition, string p_Field)
            {
                if (!s_Mounter.TryGetPartitionByGuid(AssetIds.Reference(p_Partition), out var s_PartitionName, out var s_Partition))
                    throw new BuildException(BuildError.InvalidInput, $"{p_Object.Source} has no partition {p_Partition}.", Field: p_Field);

                return s_Partitions.Reader.FromPartitionObject(s_PartitionName, s_Partition.FirstVariant);
            }

            var s_Name = p_Request.Name;
            var s_Superbundle = "Win32/" + s_Name;
            // The level has given its own numbers to an object that only gets another variation, so the root leaves it out.
            var s_VariationRoot = s_Variations.Count > 0 ? s_Name + "/variations" : s_Name;

            using var s_Cache = PartitionCache.Begin();
            var s_Bundle = (BundleBuildingContext)CreateLevelCommand.RunSteps(s_Base,
            [
                new BuildSbCommand { Name = s_Superbundle, Engine = s_Engine, Cas = true, OutputPath = new DirectoryInfo(p_Output), Target = s_Id },
                new BuildBundleCommand { Bundle = s_Superbundle }
            ], p_Writer);

            s_Bundle.AddRawPartitionBytes(s_Name, s_Partitions.Writer.ToBytes(s_World.ObjectRoot(s_Name, s_Objects.Where(p_O => p_O.Variation == null))));
            if (s_VariationRoot != s_Name)
                s_Bundle.AddRawPartitionBytes(s_VariationRoot, s_Partitions.Writer.ToBytes(s_World.ObjectRoot(s_VariationRoot, s_Objects)));

            CreateLevelCommand.RunSteps(s_Bundle,
            [
                // Some material variations name a shader that their own level does not have. The game draws them with the material's.
                .. s_Objects.Select(p_O => p_O.Blueprint).Concat(s_Variations)
                    .Select(p_P => new ReferenceExistingPartitionCommand { Name = p_P.Name, Id = s_Id, Strict = false }),
                new BuildMeshVariationDbCommand { Partition = s_VariationRoot, Id = s_Id, VariedOnly = true },
                new BuildShaderDatabaseCommand { Name = s_Name + "/shaderdb", AllSolutions = true, Id = s_Id, DrawnOnly = true },
                new DeriveRegistryContainerCommand { Partition = s_Name, Also = string.Join(',', s_Variations.Select(p_V => p_V.Name)), Id = s_Id },
                new BuildBundleContent(),
                new BuildSuperbundle()
            ], p_Writer);

            var s_Contents = BundlePartitionVariant.All(s_Bundle)
                .Select(p_P => s_Partitions.Reader.FromPartitionObject(p_P.Key, p_P.Value))
                .Select(p_P => (Guid: new Guid(p_P.PartitionGuid.Id), IsBlueprint: p_P.PrimaryInstance.GetType().Name.EndsWith("Blueprint")))
                .ToArray();

            return Report(s_Name, p_Output, s_Contents.Where(p_C => p_C.IsBlueprint).Select(p_C => p_C.Guid).ToArray(),
                s_Contents.Select(p_C => p_C.Guid).ToArray());
        }

        private static ObjectReport Report(string p_Name, string p_Output, Guid[] p_Blueprints, Guid[] p_Partitions)
        {
            string[] s_Files = [$"Win32/{p_Name}.toc", $"Win32/{p_Name}.sb"];
            var s_Bytes = s_Files.Sum(p_File => new FileInfo(Path.Join(p_Output, p_File)).Length);

            return new ObjectReport(s_Files, s_Bytes, p_Blueprints, p_Partitions);
        }

        /// <summary>A game with these superbundles and all that every level can use.</summary>
        private static IEngineMounter Mount(string p_Game, EngineType p_Engine, IEnumerable<string> p_Sources)
        {
            var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(p_Engine);
            s_Mounter.Mount(p_Game, false, p_Engine).GetAwaiter().GetResult();
            s_Mounter.MountLevels(p_Sources);
            return s_Mounter;
        }
    }

    /// <param name="Name">The name of the superbundle, of its bundle and of the bundle's root partition, which has the network registry.</param>
    /// <param name="Picture">A picture of the author for the ground, in place of Objects.</param>
    /// <param name="Border">The picture of a combat area, in place of Objects.</param>
    /// <param name="Minimap">The pictures of a minimap, in place of Objects.</param>
    /// <param name="Folder">The folder with the files of Picture and Minimap.</param>
    /// <param name="Water">Water for the level that is the game of the command, in place of Objects.</param>
    /// <param name="WaterLook">What Water looks like, in place of Objects.</param>
    public sealed record ObjectRequest(string Name, ObjectSource[] Objects, GroundPictureRequest? Picture = null, BorderRequest? Border = null,
        MinimapRequest? Minimap = null, string? Folder = null, WaterRequest? Water = null, WaterLookRequest? WaterLook = null);

    /// <param name="Blueprint">The partition of the object's blueprint.</param>
    /// <param name="Source">A superbundle that has the object, with the bundles of a level.</param>
    /// <param name="Variation">The partition of an object variation from the same superbundle, for an object that the level has without this variation.</param>
    public sealed record ObjectSource(Guid Blueprint, string Source, Guid? Variation = null);

    /// <param name="Bytes">The size of the files, which every player receives.</param>
    /// <param name="Blueprints">The partitions of the blueprints in the bundle, which a level can place once it has the bundle.</param>
    /// <param name="Partitions">All partitions in the bundle.</param>
    public sealed record ObjectReport(string[] Files, long Bytes, Guid[] Blueprints, Guid[] Partitions);
}
