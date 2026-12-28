using CommandLine;

namespace TypeGenerator.Options;

internal class CommonOptions
{
    [Option('q', "quiet", Default = false, HelpText = "Disable console output.")]
    public bool Quiet { get; set; }
    
    [Option('y', "yes", Default = false, HelpText = "Accept the default answer to every question instead of asking.")]
    public bool Yes { get; set; }

    [Option('o', "outputDir", Required = true, HelpText = "Output directory for generated files.")]
    public required string OutputDirectory { get; set; } = string.Empty;
}