using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite;
using RimeLib.Utils;

namespace RimeLib.Cmd.Commands.Base
{
    [CommandDescription("Enters the superbundle building context, for the selected game: of its engine, its partitions made with its types.")]
    public class BuildSbCommand : Command
    {
        [CommandArgument(Description = "The name of the superbundle to build.")]
        public string? Name { get; set; }

        [CommandArgument(Description = "The folder to put the built superbundle in. Will be created if it doesn't exist.")]
        public DirectoryInfo? OutputPath { get; set; }

        [CommandArgument(Description = "Build this as a content addressable storage superbundle.", Optional = true)]
        public bool Cas { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Game = (GameContext)p_Context;
            var s_Mounter = s_Game.GetMounter();
            var s_Engine = s_Mounter.GetEngineType();
            var s_Types = MountedGames.TypesOf(s_Mounter);

            try
            {
                OutputPath!.Create();
            }
            catch
            {
                p_Writer.WriteLine("Could not create the output directory. Please verify that your path is correct and that you have the required access.");
                return false;
            }

            // TODO: Make sure that the Sb name is valid.

            // Load the required support assemblies.
            if (!AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, s_Engine))
            {
                p_Writer.WriteLine($"Failed to load supporting content assembly for engine '{s_Engine}'. This means that the engine is not supported or that you are missing required files.");
                return false;
            }
            
            if (!AssemblyUtils.LoadSupportAssembly(AssemblyType.Serialization, s_Engine))
            {
                p_Writer.WriteLine($"Failed to load supporting serialization assembly for engine '{s_Engine}'. This means that the engine is not supported or that you are missing required files.");
                return false;
            }

            p_Writer.WriteLine($"Building for {s_Types}.");

            // Create a new sb building context and replace our current one with it.
            p_Context = new SbBuildingContext(s_Game, OutputPath!.FullName, Name!, Cas);
            return true;
        }
    }
}
