using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CommandLine;
using RimeLib;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Mesh;
using RimeLib.Mesh.Sets;
using RimeLib.Utils;
using SharpGLTF.Schema2;

namespace MeshExtractor;

internal static class Program
{
    internal class Options
    {
        [Option('q', "quiet", Required = false, Default = false, HelpText = "Only print errors.")]
        public bool Quiet { get; set; }

        [Option('f', "format", Required = false, Default = MeshConverterType.Glb, HelpText = "The format of the meshes: Glb, Gltf or Obj.")]
        public MeshConverterType Format { get; set; }

        [Option('s', "superbundles", Required = false, HelpText = "The superbundles whose meshes to extract, such as win32/levels/mp_001/mp_001. All of the game's when left out.")]
        public IEnumerable<string> Superbundles { get; set; } = [];

        [Value(0, MetaName = "gamePath", Required = true, HelpText = "The path of the game whose meshes you want to extract.")]
        public string GamePath { get; set; } = "";

        [Value(1, MetaName = "engineType", Required = true, HelpText = "The engine type of the game.")]
        public EngineType EngineType { get; set; }

        [Value(2, MetaName = "outPath", Required = true, HelpText = "The output directory where the extracted files will be put into.")]
        public string OutputPath { get; set; } = "";
    }

    private static int Main(string[] p_Args) =>
        Parser.Default.ParseArguments<Options>(p_Args).MapResult(Run, _ => 1);

    private static int Run(Options p_Options)
    {
        if (!AssemblyUtils.LoadEngine(p_Options.EngineType) || !EngineInterfaceRegistry.IsSupported<IMeshSetCodec>(p_Options.EngineType))
        {
            Console.Error.WriteLine($"Reading meshes is not supported for engine '{p_Options.EngineType}'.");
            return 1;
        }

        var s_Mounter = Mount(p_Options);
        var s_Codec = EngineInterfaceRegistry.Create<IMeshSetCodec>(p_Options.EngineType);
        var s_Extracted = 0;
        var s_Empty = 0;
        var s_Failed = 0;

        foreach (var (s_Name, s_Resource) in s_Mounter.GetResources())
        {
            var s_Variant = s_Resource.FirstVariant;
            if (s_Variant.GetResourceType() != ResourceType.MeshSet)
                continue;

            try
            {
                var s_Meshes = MeshExporter.Meshes(s_Codec.Decode(MeshSetPayload.Read(s_Variant)), s_Mounter);
                if (s_Meshes.All(p_Mesh => p_Mesh.IsEmpty))
                {
                    s_Empty++;
                    continue;
                }

                var s_File = new FileInfo(Path.Combine(p_Options.OutputPath, s_Name + Extension(p_Options.Format)));
                s_File.Directory!.Create();

                var s_Model = MeshExporter.ToModel(s_Meshes);
                switch (p_Options.Format)
                {
                    case MeshConverterType.Gltf:
                        s_Model.SaveGLTF(s_File.FullName);
                        break;
                    case MeshConverterType.Glb:
                        s_Model.SaveGLB(s_File.FullName);
                        break;
                    default:
                        s_Model.SaveAsWavefront(s_File.FullName);
                        break;
                }

                s_Extracted++;
            }
            catch (Exception s_Exception)
            {
                Console.Error.WriteLine($"Could not extract {s_Name}: {s_Exception.Message}");
                s_Failed++;
            }
        }

        Log(p_Options, $"Extracted {s_Extracted} meshes, {s_Empty} had nothing to export and {s_Failed} failed.");
        return s_Failed == 0 ? 0 : 1;
    }

    private static IEngineMounter Mount(Options p_Options)
    {
        Log(p_Options, $"Mounting '{p_Options.GamePath}' with engine '{p_Options.EngineType}'. This can take a while.");

        var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(p_Options.EngineType);
        s_Mounter.Mount(p_Options.GamePath, false, p_Options.EngineType).Wait();

        // The geometry can be in the chunk superbundles instead of next to the meshes
        IEnumerable<string> s_Superbundles = s_Mounter.GetAvailableSuperbundles().ToList();
        if (p_Options.Superbundles.Any())
            s_Superbundles = s_Superbundles.Where(p_Name => p_Name.Contains("chunks", StringComparison.OrdinalIgnoreCase)).Concat(p_Options.Superbundles);

        foreach (var s_Superbundle in s_Superbundles.Distinct(StringComparer.OrdinalIgnoreCase))
            s_Mounter.MountSuperbundle(s_Superbundle, true).Wait();

        return s_Mounter;
    }

    private static string Extension(MeshConverterType p_Format) => p_Format switch
    {
        MeshConverterType.Gltf => ".gltf",
        MeshConverterType.Glb => ".glb",
        MeshConverterType.Obj => ".obj",
        _ => throw new NotSupportedException($"format {p_Format}"),
    };

    private static void Log(Options p_Options, string p_Message)
    {
        if (!p_Options.Quiet)
            Console.WriteLine(p_Message);
    }
}
