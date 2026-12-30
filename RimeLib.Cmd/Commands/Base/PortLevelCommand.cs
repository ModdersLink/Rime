using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Cmd.Commands.Base
{
    /// <summary>
    /// Builds a level of another engine's game for this one: works out from the two mounted games what the level needs
    /// (<see cref="LevelPortReader"/>) and runs the commands that takes.
    /// </summary>
    [CommandDescription("Builds another engine's level for this one, such as a Battlefield 4 level for Battlefield 3. Mount both games with automount first.")]
    public class PortLevelCommand : Command
    {
        [CommandArgument(Description = "The level to convert, e.g. levels/mp/mp_prison/mp_prison.")]
        public string? Source { get; set; }

        [CommandArgument(Description = "The level of the target game to take what the source has no counterpart of from, such as its game mode, UI and weapons, e.g. levels/mp_subway/mp_subway.")]
        public string? Template { get; set; }

        [CommandArgument(Description = "The folder to write the superbundle under.")]
        public string? Output { get; set; }

        [CommandArgument(Description = "Only list the commands it runs.", Optional = true)]
        public bool List { get; set; }

        [CommandArgument(Description = "The game mode to build, as the template names it.", Optional = true)]
        public string Mode { get; set; } = "TeamDeathmatch";

        [CommandArgument(Description = "The target game's prefab the mode is set up by, or sub-world it is built from, for when the one found is not it (see the log).", Optional = true)]
        public string? Setup { get; set; }

        [CommandArgument(Description = "Comma-separated flags to raise by metres, where the target's pole would stand under a roof the source's comes out of, e.g. A=1.5.", Optional = true)]
        public string? Raise { get; set; }

        [CommandArgument(Description = "The output folder is a store: levels there share the data that the game does not have, and a level that is there already is not converted again.", Optional = true)]
        public bool Store { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Source) || string.IsNullOrWhiteSpace(Template) || string.IsNullOrWhiteSpace(Output))
            {
                p_Writer.WriteLine("usage: port_level <level> <template level> <output folder> [list] [mode] [setup] [raise] [store]");
                return false;
            }

            var s_Base = (BaseContext)p_Context;
            (int Id, IEngineMounter Game) Holding(string p_Level, EngineType p_Engine) => s_Base.GetMounters()
                .Where(p_M => p_M.Value.GetEngineType() == p_Engine && p_M.Value.TryGetPartition(p_Level.ToLowerInvariant(), out _))
                .Select(p_M => (p_M.Key, p_M.Value)).FirstOrDefault();

            var (s_SourceId, s_Source) = Holding(Source, EngineType.Frostbite2013_2);
            var (s_TargetId, s_Target) = Holding(Template, EngineType.Frostbite2_0);
            if (s_Source == null || s_Target == null)
            {
                p_Writer.WriteLine($"No mounted game has '{(s_Source == null ? Source : Template)}'.");
                return false;
            }

            // Reading the source's takes seconds, and the first steps do not need it yet.
            Task.Run(() => ShaderDatabaseIndex.Get(s_Source));

            LevelPort s_Port;
            var s_Watch = Stopwatch.StartNew();
            try
            {
                s_Port = new LevelPortReader(s_Source, s_Base.PartitionsOf(s_Source).Reader, s_Target, s_Base.PartitionsOf(s_Target).Reader).Read(Source, Template, Mode, NullIfEmpty(Setup), p_Writer);
            }
            catch (InvalidDataException s_Ex)
            {
                p_Writer.WriteLine(s_Ex.Message);
                return false;
            }

            p_Writer.WriteLine($"  took {s_Watch.Elapsed.TotalSeconds:0.0} s");
            (s_Port.SourceGame, s_Port.TargetGame, s_Port.Raise) = (s_SourceId, s_TargetId, Raise);
            var s_Superbundle = Path.Combine(Output, "Win32", s_Port.Target);
            var s_Level = Store && !List ? new StoredLevel(s_Port.Source, s_Port.Template, Mode, NullIfEmpty(Setup), NullIfEmpty(Raise), StoredLevel.c_ConverterVersion, StoredLevel.Lists(s_Source), StoredLevel.Lists(s_Target)) : null;
            if (s_Level?.IsIn(s_Superbundle) == true)
            {
                p_Writer.WriteLine("The store has this level already.");
                return true;
            }

            var s_Context = p_Context;
            try
            {
                foreach (var s_Command in s_Port.Steps(Output, Store))
                {
                    var s_Line = CommandUtils.Format(s_Command);
                    p_Writer.WriteLine($"> {s_Line}");
                    if (List)
                        continue;

                    s_Watch.Restart();
                    var s_Done = s_Command.Execute(ref s_Context, p_Writer);
                    p_Writer.WriteLine($"  took {s_Watch.Elapsed.TotalSeconds:0.0} s");
                    if (!s_Done)
                    {
                        p_Writer.WriteLine($"port_level stopped: this command failed, see above: {s_Line}");
                        return false;
                    }

                    // What a long step leaves behind is given back before the next one, which may need as much.
                    if (s_Watch.Elapsed.TotalSeconds > 5)
                        GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, true, true);
                }
            }
            finally
            {
                // A step that fails leaves its superbundle open, and with it the store.
                for (var s_Open = s_Context; s_Open != null; s_Open = s_Open.Parent)
                    (s_Open as SbBuildingContext)?.Store?.Dispose();
            }

            s_Level?.Write(s_Superbundle);
            return true;
        }

        private static string? NullIfEmpty(string? p_Text) => string.IsNullOrWhiteSpace(p_Text) ? null : p_Text;
    }
}
