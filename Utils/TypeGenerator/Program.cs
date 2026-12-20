// See https://aka.ms/new-console-template for more information

using System.Text.Json;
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
    
    [Value(2, MetaName = "gameName", Required = true, HelpText = "The name of the game.")]
    public string GameName { get; set; } = string.Empty;

    [Value(3, MetaName = "outputDir", Required = true, HelpText = "Output directory for generated files.")]
    public required string OutputDirectory { get; set; } = string.Empty;
    
    [Option('q', "quiet", Default = false, HelpText = "Disable console output.")]
    public bool Quiet { get; set; }
}

internal class Program
{
    static Task Main(string[] p_Args)
    {
        try
        {
            Parser.Default.ParseArguments<Options>(p_Args).WithParsed(async void (p_Options) =>
            {
                try
                {
                    await LoadAndDumpFiles(p_Options);
                    Console.WriteLine("dumping complete.");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Environment.Exit(1);
                }
            }).WithNotParsed(p_Error =>
            {
                Environment.Exit(1);
            });
            return Task.CompletedTask;
        }
        catch (Exception exception)
        {
            return Task.FromException(exception);
        }
    }

    static async Task LoadAndDumpFiles(Options p_Options)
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
        
#if !DEBUG
        foreach (var (s_Name, s_MountedPartition) in s_Mounter.GetPartitions())
        {
            if (!p_Options.Quiet)
                Console.WriteLine($"Parsing {s_Name}.");

            s_Generator.ParseEbx(s_Name, s_MountedPartition);
        }
#else
        // ParseEbx is thread-safe, so partitions are parsed concurrently; reading each
        // partition's descriptors is the expensive part.
        Parallel.ForEach(s_Mounter.GetPartitions(), p_Partition =>
        {
            if (!p_Options.Quiet)
                Console.WriteLine($"Parsing {p_Partition.Key}.");

            s_Generator.ParseEbx(p_Partition.Key, p_Partition.Value);
        });
#endif
        
        var s_Game = s_Generator.ParseGame(p_Options.GameName);
        
        var s_Data = JsonSerializer.Serialize<Game>(s_Game, new  JsonSerializerOptions { WriteIndented = true });
        
        if (!Directory.Exists(p_Options.OutputDirectory))
            Directory.CreateDirectory(p_Options.OutputDirectory);
        
        await using TextWriter s_Writer = new StreamWriter($"{p_Options.OutputDirectory}/{p_Options.GameName}.json");
        await s_Writer.WriteAsync(s_Data);
        
    }
}