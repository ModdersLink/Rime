// See https://aka.ms/new-console-template for more information

using System.Text;
using System.Text.Json;
using CommandLine;
using RimeLib;
using RimeLib.Content.Mounting;
using RimeLib.Serialization.Generation;
using RimeLib.Utils;
using TypeGenerator.Options;

namespace TypeGenerator;

internal class Program
{
    static Task Main(string[] p_Args)
    {
        try
        {
            Parser.Default.ParseArguments<ParseGameOptions, CreateInterfacesOptions>(p_Args).WithParsed<ParseGameOptions>(p_Options =>
            {
                try
                {
                    // Block until done: an async void handler would let Main return (and the process exit) mid-write,
                    // leaving a truncated json.
                    LoadAndParseGame(p_Options).GetAwaiter().GetResult();
                    Console.WriteLine("dumping complete.");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Environment.Exit(1);
                }
            }).WithParsed<CreateInterfacesOptions>(p_Options =>
            {
                try
                {
                    // Block until done: an async void handler would let Main return (and the process exit) mid-generation.
                    if (!InterfaceGenerator.Run(p_Options).GetAwaiter().GetResult())
                    {
                        Console.WriteLine("interface generation stopped, nothing was written.");
                        Environment.Exit(1);
                    }

                    Console.WriteLine("interface generation complete.");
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

    static async Task LoadAndParseGame(ParseGameOptions p_Options)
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
        
#if DEBUG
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
        
        var s_Game = s_Generator.ParseGame(p_Options.GameName, p_Options.EngineType);
        
        var s_Data = JsonSerializer.Serialize<Game>(s_Game, new  JsonSerializerOptions { WriteIndented = true });
        
        if (!Directory.Exists(p_Options.OutputDirectory))
            Directory.CreateDirectory(p_Options.OutputDirectory);
        
        await File.WriteAllTextAsync(Path.Combine(p_Options.OutputDirectory, $"{p_Options.GameName}.json"), s_Data);
    }
}
