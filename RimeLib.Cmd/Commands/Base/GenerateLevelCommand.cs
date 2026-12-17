using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Frostbite;
using RimeLib.Modding;

namespace RimeLib.Cmd.Commands.Base
{
    /// <summary>
    /// The headless level generator (phase 8): the game's own level plus patches, in load order, generated whole as
    /// its own superbundle in the output folder. The game's files are only read. What Venice Unleashed runs before
    /// joining a server; the editor's Build → Generate Level… gives the same bytes from the same inputs.
    /// </summary>
    [CommandDescription("Generates a level from the game's files and .rimepatch files (in load order, separated by ';') as its own .sb/.toc in the output folder; the game's files are only read.")]
    public class GenerateLevelCommand : Command
    {
        [CommandArgument(Description = "The game's folder.")]
        public DirectoryInfo? Game { get; set; }

        [CommandArgument(Description = "The game's engine.")]
        public EngineType Engine { get; set; }

        [CommandArgument(Description = "The level's superbundle, e.g. win32/levels/mp_subway/mp_subway.")]
        public string? Superbundle { get; set; }

        [CommandArgument(Description = "The folder the .sb/.toc are written to (under the superbundle's own path); not the game's.")]
        public DirectoryInfo? Output { get; set; }

        [CommandArgument(Description = "Write a CAS superbundle (refers to the game's CAS data) rather than non-CAS (everything inline). Defaults to false.", Optional = true)]
        public bool Cas { get; set; }

        [CommandArgument(Description = "The .rimepatch files in load order, separated by ';'. None gives the level as the game ships it.", Optional = true)]
        public string? Patches { get; set; }

        [CommandArgument(Description = "The game's internal name (Venice, Warsaw, Havana): read with its generated types, RimeLib.Serialization.<name>.", Optional = true)]
        public string? GameName { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (Game is not { Exists: true } || Output == null || string.IsNullOrWhiteSpace(Superbundle))
            {
                p_Writer.WriteLine("usage: generate_level <game> <engine> <superbundle> <output> [cas] [patches] [game name]");
                return false;
            }

            try
            {
                var s_Patches = (Patches ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(RimePatch.Read).ToList();
                var s_Result = LevelGenerator.GenerateFromGameAsync(Game.FullName, Engine, GameName,
                    new LevelGenerationRequest(Superbundle, s_Patches, Output.FullName) { Cas = Cas }, new SynchronousProgress(p_Writer)).GetAwaiter().GetResult();

                foreach (var s_Problem in s_Result.Applied.Problems)
                    p_Writer.WriteLine($"  {s_Problem}");
                foreach (var s_Problem in s_Result.Problems)
                    p_Writer.WriteLine($"  Error: {s_Problem}");
                foreach (var s_Warning in s_Result.Warnings)
                    p_Writer.WriteLine($"  Warning: {s_Warning}");

                p_Writer.WriteLine($"generate_level: {Superbundle} ({(Cas ? "CAS" : "non-CAS")}), {s_Patches.Count} patch(es), {s_Result.Bundles} bundles, " +
                                   $"{s_Result.PartitionsWritten} partition(s) from the patches → {s_Result.SuperbundlePath}" +
                                   (s_Result.HasErrors ? "; with errors." : "."));
                return !s_Result.HasErrors;
            }
            catch (Exception s_Exception)
            {
                p_Writer.WriteLine($"generate_level failed: {s_Exception.Message}");
                return false;
            }
        }

        /// <summary>Progress written as it's reported (<see cref="Progress{T}"/> posts to the thread pool).</summary>
        private sealed class SynchronousProgress(TextWriter p_Writer) : IProgress<string>
        {
            public void Report(string p_Value) => p_Writer.WriteLine(p_Value);
        }
    }
}
