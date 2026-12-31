using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Adds a reference to a sub-world's bundle to a level of this bundle, loaded as a template
    /// level loads one of its own: with that reference's inclusion settings (the game modes it
    /// loads in) and autoload.
    /// </summary>
    [CommandDescription("Adds a sub-world bundle to a level of this bundle, included as a template level includes one of its sub-worlds.")]
    public class AddSubWorldCommand : Command
    {
        [CommandArgument(Description = "The level partition of this bundle, e.g. levels/mp_prison/mp_prison.")]
        public string? Level { get; set; }

        [CommandArgument(Description = "The sub-world's bundle, e.g. Levels/MP_Prison/TeamDeathmatch.")]
        public string? Bundle { get; set; }

        [CommandArgument(Description = "Id returned by mount_game, of the game the template level comes from (this bundle's engine).")]
        public int TemplateId { get; set; }

        [CommandArgument(Description = "The template level, e.g. levels/mp_subway/mp_subway.")]
        public string? TemplateLevel { get; set; }

        [CommandArgument(Description = "The template level's sub-world bundle to include it like, e.g. Levels/MP_Subway/TeamDeathmatch.")]
        public string? TemplateBundle { get; set; }

        [CommandArgument(Description = "Id returned by mount_game, of the game the level was converted from, to send the sub-world the events its source gets.", Optional = true)]
        public int SourceId { get; set; }

        [CommandArgument(Description = "The level it was converted from, e.g. levels/mp/mp_prison/mp_prison.", Optional = true)]
        public string? SourceLevel { get; set; }

        [CommandArgument(Description = "The bundle of the source's sub-world, e.g. Levels/MP/MP_Prison/ConquestLarge0.", Optional = true)]
        public string? SourceBundle { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Level) || string.IsNullOrWhiteSpace(Bundle) || string.IsNullOrWhiteSpace(TemplateLevel) || string.IsNullOrWhiteSpace(TemplateBundle))
            {
                p_Writer.WriteLine("usage: add_sub_world <level> <bundle> <template_id> <template_level> <template_bundle> [source_id] [source_level] [source_bundle]");
                return false;
            }

            var s_Bundle = (BundleBuildingContext)p_Context;
            var s_Sb = (SbBuildingContext)s_Bundle.Parent!;
            var s_Composer = Require<ILevelComposer>(s_Sb.EngineType, p_Writer, s_Sb.Types);
            if (s_Composer == null)
                return false;

            var s_Converter = s_Sb.PartitionsOf(TemplateId).Reader;
            var s_LevelName = Level!.ToLowerInvariant();
            if (!BundlePartitionVariant.All(s_Bundle).TryGetValue(s_LevelName, out var s_LevelVariant))
            {
                p_Writer.WriteLine($"The bundle has no level '{Level}'.");
                return false;
            }

            if (!((BaseContext)s_Sb.Parent!).GetMounters().TryGetValue(TemplateId, out var s_Game)
                || !s_Game.TryGetPartition(TemplateLevel!, out var s_Mounted) || s_Mounted.FirstVariant is not { } s_TemplateVariant)
            {
                p_Writer.WriteLine($"No mounted level '{TemplateLevel}' in game {TemplateId}.");
                return false;
            }

            IReadOnlyList<LevelEvent> s_Events = [];
            if (!string.IsNullOrWhiteSpace(SourceLevel) && !string.IsNullOrWhiteSpace(SourceBundle))
            {
                if (!((BaseContext)s_Sb.Parent!).GetMounters().TryGetValue(SourceId, out var s_SourceGame)
                    || !s_SourceGame.TryGetPartition(SourceLevel, out var s_SourceMounted) || s_SourceMounted.FirstVariant is not { } s_SourceVariant)
                {
                    p_Writer.WriteLine($"No mounted level '{SourceLevel}' in game {SourceId}.");
                    return false;
                }
                s_Events = s_Composer.EventsInto(s_SourceGame, ((BaseContext)s_Sb.Parent!).PartitionsOf(s_SourceGame).Reader.FromPartitionObject(SourceLevel, s_SourceVariant), SourceBundle);
            }

            DatabasePartitionBase s_Built;
            string s_Summary;
            try
            {
                s_Built = s_Composer.AddSubWorld(s_Converter.FromPartitionObject(s_LevelName, s_LevelVariant),
                    s_Converter.FromPartitionObject(TemplateLevel!, s_TemplateVariant), TemplateBundle!, Bundle!, s_Events, out s_Summary);
            }
            catch (InvalidDataException s_Ex)
            {
                p_Writer.WriteLine(s_Ex.Message);
                return false;
            }

            s_Bundle.ReplacePartition(s_LevelName, s_Sb.PartitionsOf(TemplateId).Writer.ToBytes(s_Built));
            p_Writer.WriteLine($"'{s_LevelName}' includes '{Bundle}' as '{TemplateLevel}' includes '{TemplateBundle}': {s_Summary}.");
            return true;
        }
    }
}
