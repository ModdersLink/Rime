using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Json;
using RimeLib.Utils;

namespace RimeLib.Cmd.Commands.Common
{
    [CommandDescription("Mounts a level of a game with its bundles and enters the game, from any context. The two targets last selected " +
                        "stay mounted, and any other is mounted in a new mount of the game. Target: {game, engine, level, superbundles?, bundles, " +
                        "folders?, selection?}. The folders hold superbundles that are not of the game, at Win32/NAME.sb. The selection names what a later command mounts by itself, such as inspect_animation's bundles.")]
    public class SelectTargetCommand : Command
    {
        /// <summary>Inspections with a selection and builds without one take turns.</summary>
        private const int c_KeptTargets = 2;

        [CommandArgument(Description = "The target as JSON text.")]
        public string? Target { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Context = p_Context;
            while (s_Context is not BaseContext)
                s_Context = s_Context.Parent!;

            var s_Base = (BaseContext)s_Context;

            TargetRequest s_Target;
            try
            {
                s_Target = JsonSerializer.Deserialize<TargetRequest>(Target ?? "", CommandJson.Options) ?? new TargetRequest();
            }
            catch (JsonException s_Error)
            {
                return Fail(p_Writer, new BuildError(BuildError.InvalidInput, $"The target could not be read: {s_Error.Message}", Field: "target"));
            }

            if (string.IsNullOrWhiteSpace(s_Target.Game) || s_Target.Engine is not { } s_Engine || string.IsNullOrWhiteSpace(s_Target.Level)
                || s_Target.Bundles == null)
                return Fail(p_Writer, new BuildError(BuildError.InvalidInput, "The target needs a game, an engine, a level and a list of bundles.", Field: "target"));

            var s_Game = Path.GetFullPath(s_Target.Game);
            var s_Level = BundleNames.Engine(s_Target.Level);
            var s_Superbundles = Names(s_Target.Superbundles ?? [], s_Level);
            var s_Bundles = Names(s_Target.Bundles, s_Level);
            var s_Files = FindFiles(s_Target.Folders ?? [], s_Superbundles.Prepend(s_Level));
            var s_Key = string.Join("\n", s_Game, s_Engine, s_Level, string.Join("|", s_Superbundles), string.Join("|", s_Bundles),
                string.Join("|", s_Files.Values.Select(p_File => $"{p_File} {File.GetLastWriteTimeUtc(p_File):O}")), s_Target.Selection ?? "");

            s_Base.Targets.RemoveAll(p_Target => !s_Base.TryGetMounterById(p_Target.Id, out _));

            if (s_Base.Targets.FindIndex(p_Target => p_Target.Key == s_Key) is >= 0 and var s_Index)
            {
                var s_Selected = s_Base.Targets[s_Index];
                s_Base.Targets.RemoveAt(s_Index);
                s_Base.Targets.Add(s_Selected);
            }
            else
            {
                if (s_Base.Targets.Count == c_KeptTargets)
                {
                    s_Base.DeregisterMounter(s_Base.Targets[0].Id);
                    s_Base.Targets.RemoveAt(0);
                }

                // No game is selected when the new target fails.
                p_Context = s_Base;

                if (!AssemblyUtils.LoadEngine(s_Engine))
                    return Fail(p_Writer, new BuildError(BuildError.Unsupported, $"The engine {s_Engine} is not supported.", Field: "engine"));

                try
                {
                    var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(s_Engine);
                    s_Mounter.Mount(s_Game, false, s_Engine).GetAwaiter().GetResult();

                    foreach (var s_Superbundle in s_Mounter.GetSharedSuperbundles().Append(s_Level).Concat(s_Superbundles).Distinct())
                    {
                        if (s_Files.TryGetValue(s_Superbundle, out var s_File))
                            s_Mounter.MountStandaloneSuperbundle(s_Superbundle, s_File, false).GetAwaiter().GetResult();
                        else if (s_Superbundle != s_Level || s_Files.Count == 0 || s_Mounter.GetAvailableSuperbundles().Contains(s_Level))
                            s_Mounter.MountSuperbundle(s_Superbundle, false).GetAwaiter().GetResult();
                    }

                    foreach (var s_Bundle in s_Bundles.Prepend(s_Level))
                        s_Mounter.MountBundle(s_Bundle).GetAwaiter().GetResult();

                    s_Base.Targets.Add((s_Key, s_Base.RegisterMounter(s_Mounter)));
                }
                catch (Exception s_Error)
                {
                    p_Writer.WriteLine($"Could not mount {s_Level} of {s_Game}: {s_Error.Message}");
                    return false;
                }
            }

            var s_Id = s_Base.Targets[^1].Id;
            s_Base.TryGetMounterById(s_Id, out var s_Current);
            p_Context = new GameContext(s_Base, s_Id, s_Current!);
            return true;
        }

        private bool Fail(TextWriter p_Writer, BuildError p_Error)
        {
            Error = p_Error;
            p_Writer.WriteLine(p_Error.Message);
            return false;
        }

        /// <summary>The names as the mounter lists them, sorted and without the level's own.</summary>
        private static List<string> Names(IEnumerable<string> p_Names, string p_Level) =>
            p_Names.Select(BundleNames.Engine).Where(p_Name => p_Name != p_Level).Distinct().Order(StringComparer.Ordinal).ToList();

        /// <summary>The files of the superbundles that are in one of the folders, by the superbundle's name.</summary>
        private static Dictionary<string, string> FindFiles(IEnumerable<string> p_Folders, IEnumerable<string> p_Superbundles)
        {
            var s_Files = new Dictionary<string, string>();
            foreach (var s_Folder in p_Folders.Where(Directory.Exists))
            {
                foreach (var s_File in Directory.EnumerateFiles(s_Folder, "*.sb", SearchOption.AllDirectories))
                    s_Files.TryAdd(BundleNames.Engine(Path.ChangeExtension(Path.GetRelativePath(s_Folder, s_File), null).Replace('\\', '/')), s_File);
            }

            return p_Superbundles.Where(s_Files.ContainsKey).ToDictionary(p_Name => p_Name, p_Name => s_Files[p_Name]);
        }

        public sealed class TargetRequest
        {
            /// <summary>The game's installation folder.</summary>
            public string? Game { get; set; }

            public EngineType? Engine { get; set; }

            /// <summary>The level's superbundle and bundle.</summary>
            public string? Level { get; set; }

            /// <summary>Further superbundles the bundles are in.</summary>
            public List<string>? Superbundles { get; set; }

            public List<string>? Bundles { get; set; }

            /// <summary>Folders with superbundles that are not of the game. The level can be in one of them, under any superbundle name.</summary>
            public List<string>? Folders { get; set; }

            public string? Selection { get; set; }
        }
    }
}
