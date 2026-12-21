using CommandLine;

namespace TypeGenerator.Options;

[Verb("createInterfaces", HelpText = "Creates interfaces for Rime from all parsed game jsons.")]
internal class CreateInterfacesOptions : CommonOptions
{
    [Value(0, MetaName = "inputDirectory", Required = true, HelpText = "Input directory containing all games .jsons")]
    public required string InputDirectory { get; set; } = string.Empty;
    
    [Option('c', "createProjects", HelpText = "Create C# .csproj projects.")]
    public bool CreateProjects { get; set; }
}