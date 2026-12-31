using CommandLine;

namespace TypeGenerator.Options;

[Verb("createInterfaces", HelpText = "Creates interfaces for Rime from all parsed game jsons.")]
internal class CreateInterfacesOptions : CommonOptions
{
    [Value(0, MetaName = "inputDirectory", Required = true, HelpText = "Input directory containing all games .jsons")]
    public required string InputDirectory { get; set; } = string.Empty;
    
    [Option('c', "createProjects", HelpText = "Write the interfaces and classes into the Generated folder of their project (RimeLib.Serialization.Types, RimeLib.Serialization.<engine>, Games/<game>) below the output directory, which should be the repository root.")]
    public bool CreateProjects { get; set; }

    [Option('g', "games", Separator = ',', HelpText = "Games to also create classes for, in a project each; the interfaces then cover only these. The project goes to the Games folder of the engine's its json names, which gets the enums that engines number differently. As game:classes, these enums ignore the game, for one whose resources the engine code does not read. As game:later, so do the interfaces: the game shares what fits the others, but does not decide the type of anything they have. Needs --createProjects.")]
    public IEnumerable<string> Games { get; set; } = [];

    [Option('m', "minGames", Default = 2, HelpText = "Only create an interface for types at least this many games have.")]
    public int MinGames { get; set; }

    [Option('u', "unions", HelpText = "Use a union wherever games disagree on a field's type, without asking.")]
    public bool Unions { get; set; }
}