using CommandLine;
using RimeLib.Frostbite;

namespace TypeGenerator.Options;

[Verb("parseGame", HelpText = "Parses game types to json.")]
internal class ParseGameOptions : CommonOptions
{
    [Value(0, MetaName = "gamePath", Required = true, HelpText = "The path of the game to be whose content you want to extract.")]
    public required string GamePath { get; set; } = string.Empty;

    [Value(1, MetaName = "engineType", Required = true, HelpText = "The engine type of the game.")]
    public required EngineType EngineType { get; set; }
    
    [Value(2, MetaName = "gameName", Required = true, HelpText = "The name of the game.")]
    public string GameName { get; set; } = string.Empty;
}