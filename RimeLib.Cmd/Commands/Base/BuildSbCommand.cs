using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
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

        [CommandArgument(Description = "The id of the mounted game the superbundle is built for, whose content converted content uses. " +
                                       "Needed only when several games of the engine are mounted. Can be left out before game_content.", Optional = true)]
        public string? Target { get; set; }

        [CommandArgument(Description = "What a cas build may do with game-sourced content: embed (default: ref what cas.cat holds, " +
            "embed the rest), refsonly (ref everything; fail listing anything not in cas.cat), refsonlydrop (ref everything; " +
            "leave out and report anything not in cas.cat). Refs-only never embeds game bytes.", Optional = true)]
        public GameContentMode GameContent { get; set; } = GameContentMode.Embed;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Base = (BaseContext)p_Context;
            if (!TryReadTarget(Target, GameContent, out var s_TargetId, out var s_GameContent))
            {
                p_Writer.WriteLine($"'{Target}' is neither the id of a mounted game nor one of {string.Join(", ", Enum.GetNames<GameContentMode>())}.");
                return false;
            }

            if (!TryGetTarget(s_Base, s_TargetId, p_Writer, out var s_Target))
                return false;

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

            if (s_GameContent != GameContentMode.Embed)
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
            p_Context = new SbBuildingContext(s_Base, Engine, OutputPath!.FullName, Name!, Cas, s_Target, s_GameContent);
            return true;
        }

        /// <summary>Reads the target argument: a game id, or the content mode where the id was left out ("true refsonly").</summary>
        public static bool TryReadTarget(string? p_Target, GameContentMode p_Given, out int p_Id, out GameContentMode p_Mode)
        {
            p_Id = 0;
            p_Mode = p_Given;
            if (string.IsNullOrEmpty(p_Target) || int.TryParse(p_Target, out p_Id))
                return true;

            return p_Given == GameContentMode.Embed && Enum.TryParse(p_Target, true, out p_Mode);
        }

        /// <summary>The mounted game given as the target, or the only one of the engine; none where no game of the engine is mounted.</summary>
        private bool TryGetTarget(BaseContext p_Base, int p_Id, TextWriter p_Writer, out (int Id, IEngineMounter Game)? p_Target)
        {
            p_Target = null;
            if (p_Id != 0)
            {
                if (!p_Base.TryGetMounterById(p_Id, out var s_Game) || s_Game!.GetEngineType() != Engine)
                {
                    p_Writer.WriteLine($"No game of engine '{Engine}' is mounted as {p_Id}.");
                    return false;
                }

                p_Target = (p_Id, s_Game!);
                return true;
            }

            var s_Games = p_Base.GetMounters().Where(p_M => p_M.Value.GetEngineType() == Engine).ToList();
            if (s_Games.Count > 1)
            {
                p_Writer.WriteLine($"Games {string.Join(", ", s_Games.Select(p_M => p_M.Key))} are of engine '{Engine}': give the id of the one the superbundle is built for.");
                return false;
            }

            if (s_Games.Count == 1)
                p_Target = (s_Games[0].Key, s_Games[0].Value);
            return true;
        }
    }
}
