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
                return Report(p_Request.Name, p_Output, []);
            }

            var s_Base = (BaseContext)p_Game.Parent!;
            var s_Engine = p_Game.GetMounter().GetEngineType();
            var s_World = Require<ILevelWorld>(p_Game.GetMounter());
            var s_Sources = p_Request.Objects.Select(p_O => p_O.Source).Distinct().Order(StringComparer.Ordinal).ToList();
            var s_Path = p_Game.GetMounter().GetGamePath();
            var (s_Mounter, s_Id) = s_Base.KeptForObjects(string.Join('\n', s_Sources.Prepend(s_Path)), () => Mount(s_Path, s_Engine, s_Sources));

            var s_Partitions = s_Base.PartitionsOf(s_Mounter);
            var s_Objects = new List<DatabasePartitionBase>();

            foreach (var s_Object in p_Request.Objects)
            {
                if (!s_Mounter.TryGetPartitionByGuid(AssetIds.Reference(s_Object.Blueprint), out var s_Blueprint, out var s_Partition))
                    throw new BuildException(BuildError.InvalidInput, $"{s_Object.Source} has no partition {s_Object.Blueprint}.", Field: "blueprint");

                s_Objects.Add(s_Partitions.Reader.FromPartitionObject(s_Blueprint, s_Partition.FirstVariant));
            }

            var s_Name = p_Request.Name;
            var s_Superbundle = "Win32/" + s_Name;

            using var s_Cache = PartitionCache.Begin();
            var s_Bundle = (BundleBuildingContext)CreateLevelCommand.RunSteps(s_Base,
            [
                new BuildSbCommand { Name = s_Superbundle, Engine = s_Engine, Cas = true, OutputPath = new DirectoryInfo(p_Output), Target = s_Id },
                new BuildBundleCommand { Bundle = s_Superbundle }
            ], p_Writer);

            s_Bundle.AddRawPartitionBytes(s_Name, s_Partitions.Writer.ToBytes(s_World.ObjectRoot(s_Name, s_Objects)));

            CreateLevelCommand.RunSteps(s_Bundle,
            [
                // Some material variations name a shader that their own level does not have. The game draws them with the material's.
                .. s_Objects.Select(p_O => new ReferenceExistingPartitionCommand { Name = p_O.Name, Id = s_Id, Strict = false }),
                new BuildMeshVariationDbCommand { Partition = s_Name, Id = s_Id, VariedOnly = true },
                new BuildShaderDatabaseCommand { Name = s_Name + "/shaderdb", AllSolutions = true, Id = s_Id, DrawnOnly = true },
                new DeriveRegistryContainerCommand { Partition = s_Name, Id = s_Id },
                new BuildBundleContent(),
                new BuildSuperbundle()
            ], p_Writer);

            var s_Blueprints = BundlePartitionVariant.All(s_Bundle)
                .Select(p_P => s_Partitions.Reader.FromPartitionObject(p_P.Key, p_P.Value))
                .Where(p_P => p_P.PrimaryInstance.GetType().Name.EndsWith("Blueprint"))
                .Select(p_P => new Guid(p_P.PartitionGuid.Id))
                .ToArray();

            return Report(s_Name, p_Output, s_Blueprints);
        }

        private static ObjectReport Report(string p_Name, string p_Output, Guid[] p_Blueprints)
        {
            string[] s_Files = [$"Win32/{p_Name}.toc", $"Win32/{p_Name}.sb"];
            var s_Bytes = s_Files.Sum(p_File => new FileInfo(Path.Join(p_Output, p_File)).Length);

            return new ObjectReport(s_Files, s_Bytes, p_Blueprints);
        }

        /// <summary>A game with these superbundles and all that every level can use.</summary>
        private static IEngineMounter Mount(string p_Game, EngineType p_Engine, IEnumerable<string> p_Sources)
        {
            var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(p_Engine);
            s_Mounter.Mount(p_Game, false, p_Engine).GetAwaiter().GetResult();

            var s_Needed = s_Mounter.GetAvailableSuperbundles().Where(p_S => p_S.Contains("chunks", StringComparison.OrdinalIgnoreCase))
                .Concat(s_Mounter.GetSharedSuperbundles())
                .Concat(p_Sources)
                .Distinct().ToList();
            foreach (var s_Source in s_Needed)
                s_Mounter.MountSuperbundle(s_Source, true).GetAwaiter().GetResult();

            return s_Mounter;
        }
    }

    /// <param name="Name">The name of the superbundle, of its bundle and of the bundle's root partition, which has the network registry.</param>
    /// <param name="Picture">A picture of the author for the ground, in place of Objects.</param>
    /// <param name="Folder">The folder with the picture's file.</param>
    public sealed record ObjectRequest(string Name, ObjectSource[] Objects, GroundPictureRequest? Picture = null, string? Folder = null);

    /// <param name="Blueprint">The partition of the object's blueprint.</param>
    /// <param name="Source">A superbundle that has the object, with the bundles of a level.</param>
    public sealed record ObjectSource(Guid Blueprint, string Source);

    /// <param name="Bytes">The size of the files, which every player receives.</param>
    /// <param name="Blueprints">The partitions of the blueprints in the bundle, which a level can place once it has the bundle.</param>
    public sealed record ObjectReport(string[] Files, long Bytes, Guid[] Blueprints);
}
