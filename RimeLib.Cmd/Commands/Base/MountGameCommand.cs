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

        [CommandArgument(Description = "The game's internal name (Venice, Warsaw, Havana): partitions are read with its generated types, RimeLib.Serialization.<name>. Required; it comes after auto_mount. A game with no types yet mounts for extract_ebx_types only.", Optional = true)]
        public string? Game { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (!Path!.Exists)
            {
                p_Writer.WriteLine("The specified game path does not exist.");
                return false;
            }

            // Load the required support assemblies.
            if (!AssemblyUtils.LoadEngine(Engine))
            {
                p_Writer.WriteLine($"Failed to load supporting content assembly for engine '{Engine}'. This means that the engine is not supported or that you are missing required files.");
                return false;
            }

            // Optional only in position, after auto_mount: the engines have no types of their own (PLAN_MULTIGAME.md, phase 5).
            if (string.IsNullOrWhiteSpace(Game))
            {
                p_Writer.WriteLine("Name the game's internal name: mount_game <path> <engine> <auto_mount> <game> (Venice, Warsaw, Havana).");
                return false;
            }

            // A game with no types yet still mounts, so extract_ebx_types can make its first schema; whatever
            // reads partitions refuses until generate_types has made the types (PLAN_MULTIGAME.md).
            RimeLib.Serialization.Types.GameTypes? s_Types = null;
            if (!RimeLib.Serialization.Types.GameTypes.TryLoad(Game, out _))
                p_Writer.WriteLine($"Warning: there are no types for {Game} yet ({RimeLib.Serialization.Types.GameTypes.AssemblyName(Game)} is missing). " +
                                   "Only extraction works: extract_ebx_types, then generate_types, make them.");
            else if (!MountedGames.TryLoad(Game, Engine, p_Writer, out s_Types))
                return false;

            // Create the mounter and mount the game.
            p_Writer.WriteLine("Mounting game. Please wait...");

            try
            {
                var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(Engine);
                s_Mounter.Mount(Path.FullName, AutoMount, Engine).Wait();

                // Register the mounter with the context.
                var s_MounterId = ((BaseContext)p_Context).RegisterMounter(s_Mounter);
                MountedGames.SetName(s_Mounter, Game.Trim());
                if (s_Types != null)
                {
                    MountedGames.Set(s_Mounter, s_Types);
                    p_Writer.WriteLine($"Reading with {s_Types}'s types.");
                }

                p_Writer.WriteLine($"Game successfully mounted with id '{s_MounterId}'.");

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
    }
}
