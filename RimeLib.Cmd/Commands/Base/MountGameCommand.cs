using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Utils;

namespace RimeLib.Cmd.Commands.Base
{
    [CommandDescription("Mounts a game.")]
    public class MountGameCommand : Command
    {
        [CommandArgument(Description = "The path to the game to mount.")]
        public DirectoryInfo? Path { get; set; } = null;

        [CommandArgument(Description = "The engine type of the game.")]
        public EngineType Engine { get; set; }

        [CommandArgument(Description = "Whether to automatically mount all superbundles and their contained bundles. Defaults to false.", Optional = true)]
        public bool AutoMount { get; set; } = false;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (!Path!.Exists)
            {
                return Fail(BuildError.NotFound, $"There is no folder '{Path.FullName}'.");
            }

            // Load the required support assemblies.
            if (!AssemblyUtils.LoadEngine(Engine))
            {
                return Fail(BuildError.Unsupported, $"The engine {Engine} is not supported, or files of Rime are missing.");
            }

            // Create the mounter and mount the game.
            p_Writer.WriteLine("Mounting game. Please wait...");
            ((BaseContext)p_Context).Progress?.Invoke(0, "Opening the game");

            try
            {
                var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(Engine);
                s_Mounter.Mount(Path.FullName, AutoMount, Engine).GetAwaiter().GetResult();

                // Register the mounter with the context.
                var s_MounterId = ((BaseContext)p_Context).RegisterMounter(s_Mounter);

                p_Writer.WriteLine($"Game successfully mounted with id '{s_MounterId}'.");

                return true;
            }
            catch (Exception s_Exception)
            {
                p_Writer.WriteLine();
                return Fail(BuildError.Refused, $"The game in '{Path.FullName}' could not be mounted: {s_Exception.Message}");
            }

            bool Fail(string p_Code, string p_Message)
            {
                Error = new BuildError(p_Code, p_Message);
                p_Writer.WriteLine(p_Message);
                return false;
            }
        }
    }
}
