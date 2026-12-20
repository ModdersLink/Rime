// See https://aka.ms/new-console-template for more information

using CommandLine;
using RimeLib;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization.Generation;
using RimeLib.Utils;

namespace TypeGenerator;

internal class Options
{
    [Value(0, MetaName = "gamePath", Required = true, HelpText = "The path of the game to be whose content you want to extract.")]
    public required string GamePath { get; set; } = string.Empty;

    [Value(1, MetaName = "engineType", Required = true, HelpText = "The engine type of the game.")]
    public required EngineType EngineType { get; set; }

    [Value(2, MetaName = "outputDir", Required = true, HelpText = "Output directory for generated files.")]
    public required string OutputDirectory { get; set; } = string.Empty;
    
    [Option('q', "quiet", Default = false, HelpText = "Disable console output.")]
    public bool Quiet { get; set; }
}

internal class Program
{
    static void Main(string[] p_Args)
    {
        Parser.Default.ParseArguments<Options>(p_Args).WithParsed(p_Options =>
        {
            LoadAndDumpFiles(p_Options);
        }).WithNotParsed(p_Error =>
        {
            Environment.Exit(1);
        });
    }

    static async void LoadAndDumpFiles(Options p_Options)
    {
        // Load the base libraries
        if (!AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, p_Options.EngineType) ||
            !AssemblyUtils.LoadSupportAssembly(AssemblyType.Serialization, p_Options.EngineType))
        {
            Console.WriteLine("Could not load support assemblies.");
            return;
        }

        var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(p_Options.EngineType);
        
        Console.WriteLine($"Mounting game with engine '{p_Options.EngineType}' at path '{p_Options.GamePath}'. Please wait, this could take a while.");
        
        await s_Mounter.Mount(p_Options.GamePath, true, p_Options.EngineType);
        
        var s_Generator = EngineInterfaceRegistry.Create<IEbxTypesGenerator>(p_Options.EngineType);
        
        foreach (var (s_Name, s_MountedPartition) in s_Mounter.GetPartitions())
        {
            if (!p_Options.Quiet)
                Console.WriteLine($"Parsing {s_Name}.");
            
            s_Generator.ParseEbx(s_Name, s_MountedPartition);
        }
    }
}