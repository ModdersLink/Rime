using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Frostbite;
using RimeLib.Utils;

namespace RimeLib.Cmd.Commands.Base
{
    [CommandDescription("Enters the superbundle building context. " +
        "For a mod that must not redistribute game data, build cas with refs-only: " +
        "build_sb Win32/X/X Frostbite2_0 \"<out>\" true refsonly -- every ebx/res/chunk sourced from the game " +
        "(including entries retail stores inline) is written as a sha1 ref to the player's own cas.cat; mod-authored " +
        "content (new or modified partitions, generated resources, files) stays inline. A game entry whose bytes are " +
        "not in cas.cat (e.g. xpack noncas content) fails the build with a list and nothing is written; use " +
        "refsonlydrop instead to leave such entries out and list them as warnings. Default: embed.")]
    public class BuildSbCommand : Command
    {
        [CommandArgument(Description = "The name of the superbundle to build.")]
        public string? Name { get; set; }

        [CommandArgument(Description = "The target engine type for the built superbundle.")]
        public EngineType Engine { get; set; }

        [CommandArgument(Description = "The folder to put the built superbundle in. Will be created if it doesn't exist.")]
        public DirectoryInfo? OutputPath { get; set; }

        [CommandArgument(Description = "Build this as a content addressable storage superbundle.", Optional = true)]
        public bool Cas { get; set; }

        [CommandArgument(Description = "What a cas build may do with game-sourced content: embed (default: ref what cas.cat holds, " +
            "embed the rest), refsonly (ref everything; fail listing anything not in cas.cat), refsonlydrop (ref everything; " +
            "leave out and report anything not in cas.cat). Refs-only never embeds game bytes.", Optional = true)]
        public GameContentMode GameContent { get; set; } = GameContentMode.Embed;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            try
            {
                OutputPath!.Create();
            }
            catch
            {
                p_Writer.WriteLine("Could not create the output directory. Please verify that your path is correct and that you have the required access.");
                return false;
            }

            if (!PlatformNames.HasPlatform(Name))
            {
                p_Writer.WriteLine(PlatformNames.Problem("superbundle", Name));
                return false;
            }

            if (GameContent != GameContentMode.Embed)
            {
                if (!Cas)
                {
                    p_Writer.WriteLine("refsonly/refsonlydrop need a cas superbundle: build_sb <name> <engine> <out> true refsonly");
                    return false;
                }

                // Only the Frostbite2_0 cas serializer implements the gate; another would silently embed.
                if (Engine != EngineType.Frostbite2_0)
                {
                    p_Writer.WriteLine($"refsonly is implemented for Frostbite2_0 cas builds only, not {Engine}.");
                    return false;
                }
            }

            // Load the required support assemblies.
            if (!AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, Engine))
            {
                p_Writer.WriteLine($"Failed to load supporting content assembly for engine '{Engine}'. This means that the engine is not supported or that you are missing required files.");
                return false;
            }
            
            if (!AssemblyUtils.LoadSupportAssembly(AssemblyType.Serialization, Engine))
            {
                p_Writer.WriteLine($"Failed to load supporting serialization assembly for engine '{Engine}'. This means that the engine is not supported or that you are missing required files.");
                return false;
            }

            // Create a new sb building context and replace our current one with it.
            p_Context = new SbBuildingContext((BaseContext) p_Context, Engine, OutputPath!.FullName, Name!, Cas, GameContent);
            return true;
        }
    }
}
