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
    [CommandDescription("Mounts a level of a game with its bundles and enters the game, from any context. The target last selected stays " +
                        "mounted, and any other is mounted in a new mount of the game. Target: {game, engine, level, superbundles?, bundles, " +
                        "selection?}. The selection names what a later command mounts by itself, such as inspect_animation's bundles.")]
    public class SelectTargetCommand : Command
    {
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
            var s_Key = string.Join("\n", s_Game, s_Engine, s_Level, string.Join("|", s_Superbundles), string.Join("|", s_Bundles), s_Target.Selection ?? "");

            if (s_Base.Target is not { } s_Selected || s_Selected.Key != s_Key || !s_Base.TryGetMounterById(s_Selected.Id, out _))
            {
                // Nothing stays mounted when the new target fails.
                if (s_Base.Target is { } s_Old)
                    s_Base.DeregisterMounter(s_Old.Id);

                s_Base.Target = null;
                p_Context = s_Base;

                if (!AssemblyUtils.LoadEngine(s_Engine))
                    return Fail(p_Writer, new BuildError(BuildError.Unsupported, $"The engine {s_Engine} is not supported.", Field: "engine"));

                try
                {
                    var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(s_Engine);
                    s_Mounter.Mount(s_Game, false, s_Engine).GetAwaiter().GetResult();

                    foreach (var s_Superbundle in s_Mounter.GetSharedSuperbundles().Append(s_Level).Concat(s_Superbundles).Distinct())
                        s_Mounter.MountSuperbundle(s_Superbundle, false).GetAwaiter().GetResult();

                    foreach (var s_Bundle in s_Bundles.Prepend(s_Level))
                        s_Mounter.MountBundle(s_Bundle).GetAwaiter().GetResult();

                    s_Base.Target = (s_Key, s_Base.RegisterMounter(s_Mounter));
                }
                catch (Exception s_Error)
                {
                    p_Writer.WriteLine($"Could not mount {s_Level} of {s_Game}: {s_Error.Message}");
                    return false;
                }
            }

            var s_Id = s_Base.Target!.Value.Id;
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

            public string? Selection { get; set; }
        }
    }
}
