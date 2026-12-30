using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Utils;

namespace RimeLib.Cmd.Commands.Base
{
    [CommandDescription("Mounts a game.")]
    public class MountGameCommand : Command
    {
        [CommandArgument(Description = "The path to the game to mount.")]
        public DirectoryInfo? Path { get; set; } = null;

        [CommandArgument(Description = "The game, by its codename or title, e.g. Warsaw or \"Battlefield 4\". Found by its executable when left out. An engine type also works, for a game Rime has no types of.", Optional = true)]
        public string? Game { get; set; }

        [CommandArgument(Description = "Whether to automatically mount all superbundles and their contained bundles. Defaults to false.", Optional = true)]
        public bool AutoMount { get; set; } = false;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (!Path!.Exists)
            {
                p_Writer.WriteLine("The specified game path does not exist.");
                return false;
            }

            // The game can be left out before the last argument.
            if (bool.TryParse(Game, out var s_AutoMount))
                (Game, AutoMount) = (null, s_AutoMount);

            if (!TryResolve(p_Writer, out var s_Engine, out var s_Game))
                return false;

            if (s_Game is { HasTypes: false })
            {
                p_Writer.WriteLine(s_Game.MissingTypes);
                return false;
            }

            // Load the required support assemblies.
            if (!AssemblyUtils.LoadEngine(s_Engine))
            {
                p_Writer.WriteLine($"Failed to load supporting content assembly for engine '{s_Engine}'. This means that the engine is not supported or that you are missing required files.");
                return false;
            }

            // Create the mounter and mount the game.
            p_Writer.WriteLine("Mounting game. Please wait...");

            try
            {
                var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(s_Engine);
                if (s_Game != null)
                    s_Mounter.SetGame(s_Game.Name);
                s_Mounter.Mount(Path.FullName, AutoMount, s_Engine).Wait();

                // Register the mounter with the context.
                var s_MounterId = ((BaseContext)p_Context).RegisterMounter(s_Mounter);

                p_Writer.WriteLine($"Game successfully mounted with id '{s_MounterId}'.");
                p_Writer.WriteLine(s_Game != null ? $"Using the types of {s_Game}."
                    : GameTypes.DefaultGame(s_Engine) is { } s_Default ? $"The game is not known, so it is read with the types of {GameInfo.Find(s_Default)}. Name the game if it is another one."
                    : $"Rime has no types for a game of {s_Engine}.");
                if (s_Mounter.GetBuildWarning() is { } s_Warning)
                    p_Writer.WriteLine($"WARN: {s_Warning}");

                return true;
            }
            catch (Exception s_Exception)
            {
                p_Writer.WriteLine();
                p_Writer.WriteLine("Failed to mount the game with the following error:");
                p_Writer.WriteLine(s_Exception.Message);
                
                return false;
            }
        }

        /// <summary>The engine to mount with, and the game where it is known.</summary>
        private bool TryResolve(TextWriter p_Writer, out EngineType p_Engine, out GameInfo? p_Game)
        {
            p_Engine = default;
            p_Game = Game == null ? GameInfo.In(Path!.FullName) : GameInfo.Find(Game);
            if (p_Game != null)
            {
                p_Engine = p_Game.Engine;
                return true;
            }

            if (Game != null && Enum.TryParse(Game, true, out p_Engine) && Enum.IsDefined(p_Engine))
            {
                p_Game = GameInfo.In(Path!.FullName) is { } s_Installed && s_Installed.Engine == p_Engine ? s_Installed : null;
                return true;
            }

            p_Writer.WriteLine(Game == null ? "No known game executable is in this folder, so name the game." : $"There is no game or engine '{Game}'.");
            p_Writer.WriteLine($"Games: {string.Join(", ", GameInfo.All.Where(p_G => p_G.HasTypes))}.");
            return false;
        }
    }
}
