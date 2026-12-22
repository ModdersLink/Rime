using System;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.Base
{
    /// <summary>Builds a level of another engine's game for this one from a <see cref="LevelPort"/>, by running the commands it stands for.</summary>
    [CommandDescription("Builds another engine's level for this one from a port recipe (.json), such as a Battlefield 4 level for Battlefield 3.")]
    public class PortLevelCommand : Command
    {
        [CommandArgument(Description = "The recipe .json; the files it names are relative to it.")]
        public FileInfo? Recipe { get; set; }

        [CommandArgument(Description = "The folder to write the superbundle under.")]
        public string? Output { get; set; }

        [CommandArgument(Description = "Only list the commands it stands for.", Optional = true)]
        public bool List { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (Recipe is not { Exists: true } || string.IsNullOrWhiteSpace(Output))
            {
                p_Writer.WriteLine("usage: port_level <recipe.json> <output folder> [list]");
                return false;
            }

            var s_Port = JsonConvert.DeserializeObject<LevelPort>(File.ReadAllText(Recipe.FullName),
                new JsonSerializerSettings { MissingMemberHandling = MissingMemberHandling.Error, ObjectCreationHandling = ObjectCreationHandling.Replace })!;
            var s_Context = p_Context;
            foreach (var s_Command in s_Port.Commands(Output, Recipe.DirectoryName!))
            {
                p_Writer.WriteLine($"> {s_Command}");
                if (List)
                    continue;

                var s_Watch = Stopwatch.StartNew();
                var s_Done = s_Context.ProcessCommand(s_Command, p_Writer, out var s_Next);
                p_Writer.WriteLine($"[time] {s_Watch.Elapsed.TotalSeconds:0.0}s");
                if (!s_Done || s_Next == null)
                {
                    p_Writer.WriteLine($"port_level stopped: this command failed, see above: {s_Command}");
                    return false;
                }

                // What a long step leaves behind is given back before the next one, which may need as much.
                if (s_Watch.Elapsed.TotalSeconds > 10)
                    GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, true, true);

                s_Context = s_Next;
            }

            return true;
        }
    }
}
