// See https://aka.ms/new-console-template for more information

using CommandLine;
using RimeLib;
using RimeLib.Frostbite;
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

    static void LoadAndDumpFiles(Options p_Options)
    {
        // Load the base libraries
        if (!AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, p_Options.EngineType) ||
            !AssemblyUtils.LoadSupportAssembly(AssemblyType.Serialization, p_Options.EngineType))
        {
            Console.WriteLine("Could not load support assemblies.");
            return;
        }
        
    }
}