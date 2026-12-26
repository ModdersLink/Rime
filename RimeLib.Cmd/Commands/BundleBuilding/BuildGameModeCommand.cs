using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Builds a game mode's sub-world from a template sub-world of this engine: the template's
    /// setups (the references its sub-world links and feeds, a full_teamdeathmatch say) linked to
    /// the objects a source map's mode is linked to (spawns, combat area, zones), which converted
    /// partitions of this bundle hold, and fed the source mode's interface values. The template's
    /// own map content is left out. Given the mode's own blueprint instead of a sub-world, the mode is wired as the
    /// game's levels that place it do, with the game's vehicles where the source has its own.
    /// </summary>
    [CommandDescription("Builds a game mode's sub-world from a template sub-world's setups, linked to the objects a source map's mode is linked to.")]
    public class BuildGameModeCommand : Command
    {
        [CommandArgument(Description = "The sub-world to build, e.g. Levels/MP_Prison/TeamDeathmatch; its partition is the name in lower case.")]
        public string? Name { get; set; }

        [CommandArgument(Description = "Id returned by mount_game, of the game the template comes from (this bundle's engine).")]
        public int TemplateId { get; set; }

        [CommandArgument(Description = "The template sub-world, e.g. levels/mp_subway/teamdeathmatch, or the blueprint of a mode of flags, e.g. gameplay/gamemodes/conquest.")]
        public string? Template { get; set; }

        [CommandArgument(Description = "Id returned by mount_game, of the game the map comes from.")]
        public int SourceId { get; set; }

        [CommandArgument(Description = "The source sub-world that links the mode's objects, e.g. levels/mp/mp_prison/deathmatch.")]
        public string? Source { get; set; }

        [CommandArgument(Description = "The bundle of the source mode's sub-world, which the source references, e.g. Levels/MP/MP_Prison/TeamDeathmatch0.")]
        public string? Mode { get; set; }

        [CommandArgument(Description = "Comma-separated converted partitions of this bundle that hold the linked objects.")]
        public string? Parts { get; set; }

        [CommandArgument(Description = "Comma-separated template=source field pairs, by name or id, where the source names a link or interface field differently, e.g. 698556373=FriendZones.", Optional = true)]
        public string? Fields { get; set; }

        [CommandArgument(Description = "Comma-separated flags to raise by metres, for a mode given by its blueprint, e.g. A=1.5.", Optional = true)]
        public string? Raise { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Template) || string.IsNullOrWhiteSpace(Source)
                || string.IsNullOrWhiteSpace(Mode) || string.IsNullOrWhiteSpace(Parts))
            {
                p_Writer.WriteLine("usage: build_game_mode <name> <template_id> <template> <source_id> <source> <mode> <parts> [fields] [raise]");
                return false;
            }

            var s_Bundle = (BundleBuildingContext)p_Context;
            var s_Sb = (SbBuildingContext)s_Bundle.Parent!;
            var s_Base = (BaseContext)s_Sb.Parent!;
            var s_Mounters = s_Base.GetMounters();
            if (!s_Mounters.TryGetValue(TemplateId, out var s_TemplateGame) || !s_Mounters.TryGetValue(SourceId, out var s_SourceGame))
            {
                p_Writer.WriteLine("Mount the template's and the source's games first.");
                return false;
            }

            if (!TryParseFields(Fields, out var s_Fields))
            {
                p_Writer.WriteLine($"Could not read the field pairs '{Fields}'.");
                return false;
            }

            if (!TryParseRaise(Raise, out var s_Raise))
            {
                p_Writer.WriteLine($"Could not read the flags to raise '{Raise}'.");
                return false;
            }

            var s_Composer = Require<ILevelComposer>(s_Sb.EngineType, p_Writer);
            if (s_Composer == null)
                return false;

            if (Parse(s_TemplateGame, s_Base.PartitionsOf(s_TemplateGame).Reader, Template!) is not { } s_TemplatePartition)
            {
                p_Writer.WriteLine($"'{Template}' is not a partition of the template's game.");
                return false;
            }

            if (Parse(s_SourceGame, s_Base.PartitionsOf(s_SourceGame).Reader, Source!) is not { } s_SourcePartition)
            {
                p_Writer.WriteLine($"'{Source}' is not a partition of the source's game.");
                return false;
            }

            var s_Converter = s_Sb.PartitionsOf(TemplateId).Reader;
            var s_BundleParts = BundlePartitionVariant.All(s_Bundle);
            var s_Parts = new List<DatabasePartitionBase>();
            foreach (var s_Name in Parts!.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (!s_BundleParts.TryGetValue(s_Name.ToLowerInvariant(), out var s_Variant))
                {
                    p_Writer.WriteLine($"The bundle has no partition '{s_Name}'.");
                    return false;
                }
                s_Parts.Add(s_Converter.FromPartitionObject(s_Name, s_Variant));
            }

            var s_Names = Require<IPlaceNames>(s_SourceGame.GetEngineType(), p_Writer);
            string? Text(string p_Id)
            {
                var s_Name = s_Names?.Name(p_Id);
                if (s_Name == null)
                    p_Writer.WriteLine($"NAME '{p_Id}' is not known: it is made of the words of the id.");
                return s_Name;
            }

            DatabasePartitionBase s_Built;
            bool s_Composed;
            try
            {
                var s_Levels = EngineInterfaceRegistry.Create<ILevelReader>(s_TemplateGame.GetEngineType());
                s_Composed = s_Levels.ContentOf(s_TemplatePartition) == LevelContent.Prefab;
                s_Built = s_Composed
                    ? s_Composer.ComposeGameMode(Name!, s_TemplateGame, Template!.ToLowerInvariant(), ModeWorlds(s_TemplateGame, s_Base.PartitionsOf(s_TemplateGame).Reader, s_Levels, Name![(Name!.LastIndexOf('/') + 1)..]),
                        s_SourceGame, s_SourcePartition, Mode!, s_Parts, p_N => Lowest(s_TemplateGame, p_N), s_Raise, Text, p_Writer)
                    : s_Composer.BuildGameMode(Name!, s_TemplateGame, s_TemplatePartition, s_SourceGame, s_SourcePartition, Mode!, s_Parts, s_Fields, Text, p_Writer);
            }
            catch (InvalidDataException s_Ex)
            {
                p_Writer.WriteLine(s_Ex.Message);
                return false;
            }

            s_Bundle.ReplacePartition(s_Built.Name, s_Sb.PartitionsOf(TemplateId).Writer.ToBytes(s_Built));
            p_Writer.WriteLine($"Built '{s_Built.Name}' from '{Template}'.");
            return true;
        }

        /// <summary>The height of a mesh's lowest point, from its origin; null when the game has no such mesh.</summary>
        private static float? Lowest(IEngineMounter p_Game, string p_Mesh) =>
            p_Game.TryGetResource(p_Mesh, out var s_Resource) && s_Resource.FirstVariant is var s_Variant && s_Variant.GetResourceType() == ResourceType.MeshSet
                ? EngineInterfaceRegistry.Create<IMeshSetCodec>(p_Game.GetEngineType()).Decode(MeshSetPayload.Read(s_Variant)).BoundsMin.Y : null;

        /// <summary>The sub-worlds a game's levels load, those of a mode marked.</summary>
        internal static List<ModeWorld> ModeWorlds(IEngineMounter p_Game, IPartitionConverter p_Reader, ILevelReader p_Levels, string p_Mode)
        {
            var s_Worlds = new Dictionary<string, ModeWorld>();
            // A level is named as the folder it is in.
            foreach (var s_Level in p_Game.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant()).Where(p_N => p_N.Split('/') is ["levels", var s_In, var s_As] && s_In == s_As).Distinct().Order(StringComparer.Ordinal))
            {
                if (Parse(p_Game, p_Reader, s_Level) is not { } s_Partition || p_Levels.Outline(s_Partition) == null)
                    continue;

                // What is loaded in every mode has none of its own.
                foreach (var s_World in p_Levels.SubWorlds(s_Partition).Where(p_W => p_W.Modes.Count > 0))
                {
                    var s_Name = s_World.Bundle.ToLowerInvariant();
                    if (!s_Worlds.ContainsKey(s_Name) && Parse(p_Game, p_Reader, s_Name) is { } s_Own)
                        s_Worlds[s_Name] = new ModeWorld(s_Level, s_Own, s_World.IsFor(p_Mode));
                }
            }
            return s_Worlds.Values.ToList();
        }

        private static bool TryParseFields(string? p_Fields, out Dictionary<int, int> p_Map)
        {
            p_Map = new Dictionary<int, int>();
            foreach (var s_Pair in (p_Fields ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var s_Sides = s_Pair.Split('=', StringSplitOptions.TrimEntries);
                if (s_Sides.Length != 2 || s_Sides.Any(string.IsNullOrEmpty))
                    return false;
                p_Map[FieldId(s_Sides[0])] = FieldId(s_Sides[1]);
            }
            return true;
        }

        private static bool TryParseRaise(string? p_Raise, out Dictionary<string, float> p_By)
        {
            p_By = new Dictionary<string, float>();
            foreach (var s_Pair in (p_Raise ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (s_Pair.Split('=', StringSplitOptions.TrimEntries) is not [{ Length: > 0 } s_Flag, var s_Metres]
                    || !float.TryParse(s_Metres, NumberStyles.Float, CultureInfo.InvariantCulture, out var s_By))
                    return false;
                p_By[s_Flag] = s_By;
            }
            return true;
        }

        /// <summary>A field by id, or by name as the engine hashes it.</summary>
        private static int FieldId(string p_Field) =>
            int.TryParse(p_Field, NumberStyles.Integer, CultureInfo.InvariantCulture, out var s_Id) ? s_Id : unchecked((int)RimeLib.Frostbite.Utils.HashQuick(p_Field));

        private static DatabasePartitionBase? Parse(IEngineMounter p_Game, IPartitionConverter p_Reader, string p_Name) =>
            p_Game.TryGetPartition(p_Name, out var s_Mounted) && s_Mounted.FirstVariant is { } s_Variant
                ? p_Reader.FromPartitionObject(p_Name, s_Variant)
                : null;
    }
}
