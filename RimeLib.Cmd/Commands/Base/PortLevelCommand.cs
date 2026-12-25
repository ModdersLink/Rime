using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Commands.Game;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Building;
using BuildSuperbundle = RimeLib.Cmd.Commands.SbBuilding.BuildCommand;

namespace RimeLib.Cmd.Commands.Base
{
    /// <summary>
    /// Builds a level of another engine's game for this one: works out from the two mounted games what the level needs
    /// (<see cref="LevelPortReader"/>) and runs the commands that takes.
    /// </summary>
    [CommandDescription("Builds another engine's level for this one: a Battlefield 4 or Battlefield: Bad Company 2 level for Battlefield 3. Mount both games with automount first.")]
    public class PortLevelCommand : Command
    {
        /// <summary>The share of the time that reading the source level takes.</summary>
        private const double c_Read = 0.15;

        /// <summary>The mode of the levels that are read from Bad Company 2.</summary>
        private const string c_SmallConquest = "ConquestSmall0";

        [CommandArgument(Description = "The level to convert, e.g. levels/mp/mp_prison/mp_prison.")]
        public string? Source { get; set; }

        [CommandArgument(Description = "The level of the target game to take what the source has no counterpart of from, such as its game mode, UI and weapons, e.g. levels/mp_subway/mp_subway. A Bad Company 2 level gets the parts of a new level instead.")]
        public string? Template { get; set; }

        [CommandArgument(Description = "The folder to write the superbundle under.")]
        public string? Output { get; set; }

        [CommandArgument(Description = "Only list the commands it runs.", Optional = true)]
        public bool List { get; set; }

        [CommandArgument(Description = "The game mode to build, as the template names it, TeamDeathmatch by default. For a Bad Company 2 level as the map list names it, ConquestSmall0 by default.", Optional = true)]
        public string? Mode { get; set; }

        [CommandArgument(Description = "The target game's prefab the mode is set up by, or sub-world it is built from, for when the one found is not it (see the log).", Optional = true)]
        public string? Setup { get; set; }

        [CommandArgument(Description = "For a Bad Company 2 level: also bring the animations of the campaign, co-op, faces and voices, 320 MB, for when one is missing.", Optional = true)]
        public bool AllAnimations { get; set; }

        [CommandArgument(Description = "Make a Venice Unleashed mod of this name in the output folder, which lists and mounts the superbundles; they go into its folder sb.", Optional = true)]
        public string? Mod { get; set; }

        [CommandArgument(Description = "What the mod calls the level in the game; its name by default.", Optional = true)]
        public string? Title { get; set; }

        [CommandArgument(Description = "The most texels a side of a converted Battlefield 4 texture may have, 2048 by default; -1 for no limit.", Optional = true)]
        public int LargestTexture { get; set; }

        [CommandArgument(Description = "Add what Battlefield 3 does not have to this catalog, the path of a .cat file with its .cas files beside it, which is made if it is not there, and only refer to it. Several levels can share it. Without it the superbundles have it all.", Optional = true)]
        public string? Catalog { get; set; }

        [CommandArgument(Description = "Comma-separated flags to raise by metres, where the target's pole would stand under a roof the source's comes out of, e.g. A=1.5.", Optional = true)]
        public string? Raise { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Source) || string.IsNullOrWhiteSpace(Template) || string.IsNullOrWhiteSpace(Output))
            {
                p_Writer.WriteLine("usage: port_level <level> <template level> <output folder> [list] [mode] [setup] [all animations] [mod] [title] [largest texture] [catalog] [raise]");
                Error = new BuildError(BuildError.InvalidInput, "The level, the template level and the output folder are needed.");
                return false;
            }

            try
            {
                if (!string.IsNullOrEmpty(Mod))
                    LevelMod.CheckName(Mod);
                // A catalog that cannot be written is found out now, not when all the work is done.
                if (Given(Catalog) is { } s_Catalog && !List)
                    EngineInterfaceRegistry.Create<ICasCatalogWriter>(EngineType.Frostbite2_0).OpenStore(s_Catalog).Dispose();
                return Port(ref p_Context, p_Writer);
            }
            catch (Exception s_Ex) when (s_Ex is BuildException or InvalidDataException or ArgumentException or IOException or UnauthorizedAccessException)
            {
                return Fail((s_Ex as BuildException)?.Error ?? new BuildError(s_Ex is IOException or UnauthorizedAccessException ? BuildError.Refused : BuildError.InvalidInput, s_Ex.Message), p_Writer);
            }
        }

        private bool Fail(BuildError p_Error, TextWriter p_Writer)
        {
            Error = p_Error;
            p_Writer.WriteLine(p_Error.Message);
            return false;
        }

        private bool Port(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Base = (BaseContext)p_Context;
            var s_Progress = new WorkProgress(s_Base.Progress);
            (int Id, IEngineMounter Game) Holding(string p_Level, EngineType p_Engine) => s_Base.GetMounters()
                .Where(p_M => p_M.Value.GetEngineType() == p_Engine && p_M.Value.TryGetPartition(p_Level.ToLowerInvariant(), out _))
                .Select(p_M => (p_M.Key, p_M.Value)).FirstOrDefault();

            var (s_TargetId, s_Target) = Holding(Template, EngineType.Frostbite2_0);
            var (s_SourceId, s_Source) = Holding(Source, EngineType.Frostbite2013_2);
            // The levels of Bad Company 2 are mounted one at a time.
            if (s_Source == null && s_Target != null && s_Base.GetMounters().Values.FirstOrDefault(p_M => p_M.GetEngineType() == EngineType.Frostbite1_5) is { } s_Older)
                return Import(s_Base, s_Older, s_Target, p_Writer, s_Progress);

            if (s_Source == null || s_Target == null)
                return Fail(new BuildError(BuildError.NotFound, $"No mounted game has the level '{(s_Target == null ? Template : Source)}'."), p_Writer);

            // Reading the source's takes seconds, and the first steps do not need it yet.
            Task.Run(() => ShaderDatabaseIndex.Get(s_Source));

            var s_Watch = Stopwatch.StartNew();
            s_Progress.Report(0, "Reading the level");
            var s_Port = new LevelPortReader(s_Source, s_Base.PartitionsOf(s_Source).Reader, s_Target, s_Base.PartitionsOf(s_Target).Reader).Read(Source, Template, Given(Mode) ?? "TeamDeathmatch", Given(Setup), p_Writer);

            p_Writer.WriteLine($"  took {s_Watch.Elapsed.TotalSeconds:0.0} s");
            (s_Port.SourceGame, s_Port.TargetGame, s_Port.Raise, s_Port.Catalog) = (s_SourceId, s_TargetId, Given(Raise), Given(Catalog));
            if (LargestTexture != 0)
                s_Port.LargestTexture = System.Math.Max(0, LargestTexture);
            var s_Context = p_Context;
            var s_Steps = s_Port.Steps(Superbundles).ToList();
            foreach (var (i, s_Command) in s_Steps.Index())
            {
                var s_Line = CommandUtils.Format(s_Command);
                p_Writer.WriteLine($"> {s_Line}");
                if (List)
                    continue;

                s_Progress.Report(c_Read + (1 - c_Read) * i / s_Steps.Count, $"Putting the level together, step {i + 1} of {s_Steps.Count}");
                s_Watch.Restart();
                var s_Done = s_Command.Execute(ref s_Context, p_Writer);
                p_Writer.WriteLine($"  took {s_Watch.Elapsed.TotalSeconds:0.0} s");
                if (!s_Done)
                {
                    p_Writer.WriteLine($"port_level stopped: this command failed, see above: {s_Line}");
                    Error = s_Command.Error ?? new BuildError(BuildError.Unsupported, $"The step {CommandUtils.GetCommandName(s_Command.GetType())} failed, see the log.");
                    return false;
                }

                if (s_Command is BuildSuperbundle s_Build)
                    WriteMod("BF4", s_Port.Target, (Given(Mode) ?? "TeamDeathmatch").TrimEnd('0') + "0", s_Build.Written, p_Writer);

                // What a long step leaves behind is given back before the next one, which may need as much.
                if (s_Watch.Elapsed.TotalSeconds > 5)
                    GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, true, true);
            }

            return true;
        }

        private static string? Given(string? p_Argument) => string.IsNullOrWhiteSpace(p_Argument) ? null : p_Argument;

        /// <summary>The folder of the superbundles.</summary>
        private string Superbundles => string.IsNullOrEmpty(Mod) ? Output! : Path.Join(Output, "sb");

        private void WriteMod(string p_Game, string p_Level, string p_Mode, IReadOnlyList<string> p_Superbundles, TextWriter p_Writer)
        {
            if (string.IsNullOrEmpty(Mod))
                return;

            var s_Name = p_Level[(p_Level.LastIndexOf('/') + 1)..];
            var s_Port = new PortRecipe(p_Game, Source!, Template!, Given(Mode) ?? "", Given(Setup) ?? "", Given(Title) ?? "", Mod, s_Name, Given(Raise), LargestTexture == 0 ? null : LargestTexture);
            new LevelMod(Mod, p_Level, Given(Title) ?? s_Name, [p_Mode], p_Superbundles, s_Port).Write(Output!);
            p_Writer.WriteLine($"Mod {Mod}: ModList.txt '{Mod}', MapList.txt '{s_Name} {p_Mode} 1'.");
        }

        /// <summary>Makes a new level with the ground, models and places of a level whose engine shares no formats with this one.</summary>
        private bool Import(BaseContext p_Base, IEngineMounter p_Source, IEngineMounter p_Target, TextWriter p_Writer, WorkProgress p_Progress)
        {
            // The game loads the terrain with room behind the playable area.
            const int c_Edge = 128;
            p_Progress.Report(0, "Reading the level");
            var s_Engine = p_Source.GetEngineType();
            var s_Reader = EngineInterfaceRegistry.Create<ILevelSource>(s_Engine);
            // The levels hold different versions of the same content, so each is read from a mount without those before it.
            var s_Game = EngineInterfaceRegistry.Create<IEngineMounter>(s_Engine);
            s_Game.Mount(p_Source.GetGamePath(), true, s_Engine).GetAwaiter().GetResult();
            try
            {
                foreach (var s_Superbundle in s_Reader.Superbundles(Source!.ToLowerInvariant()))
                    s_Game.MountSuperbundle(s_Superbundle, true).GetAwaiter().GetResult();
            }
            catch (ArgumentException)
            {
                throw new BuildException(BuildError.NotFound, $"The game in '{p_Source.GetGamePath()}' has no level '{Source}'.");
            }

            var s_Level = s_Reader.Read(s_Game, Source.ToLowerInvariant(), p_Writer);
            var s_Mode = Given(Mode) ?? c_SmallConquest;
            s_Level = s_Level with { Name = PortedLevelName.For(s_Reader.Game, s_Level.Name, s_Mode, c_SmallConquest) };
            p_Writer.WriteLine($"{s_Level.Name}: {s_Level.Models.Count} models, {s_Level.Placements.Count} placed, {s_Level.Setup.Flags.Length} flags, {s_Level.Ground.Size} m of ground.");
            foreach (var s_Note in s_Level.Notes)
                p_Writer.WriteLine($"Not converted: {s_Note}.");
            if (List)
                return true;

            var s_Report = CreateLevelCommand.Create(p_Base, p_Target, new NewLevelRequest
            {
                Id = AssetIds.For("port_level", s_Level.Name),
                Level = s_Level.Name,
                Width = s_Level.Ground.Size - c_Edge,
                Length = s_Level.Ground.Size - c_Edge,
                Modes = [s_Mode],
                AllAnimations = AllAnimations,
                Import = s_Level,
            }, Superbundles, p_Writer, p_Progress.Part(c_Read, 1), Given(Catalog));
            foreach (var s_Warning in s_Report.Warnings)
                p_Writer.WriteLine($"Warning: {s_Warning}");
            WriteMod(s_Reader.Game, s_Report.Level!, s_Mode, s_Report.Superbundles, p_Writer);
            p_Writer.WriteLine($"Built {s_Report.Level} in {s_Report.Seconds} s: {string.Join(", ", s_Report.Files)}");
            return true;
        }
    }
}
