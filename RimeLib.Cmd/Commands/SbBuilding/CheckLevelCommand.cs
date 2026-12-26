using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Fails where a level that is being built lacks something the game takes from it without a look at whether it is
    /// there (see <see cref="LevelCheck"/>), and so would crash with it, or would be drawn wrong (<see cref="LevelDrawCheck"/>).
    /// </summary>
    [CommandDescription("Checks the level's bundles built so far for what the game would crash without: networked objects no registry lists, assets without their resource, meshes without a material for each subset; and for what it would be drawn wrong by: too much ground for a view, no light, textures without their mips, false colours.")]
    public class CheckLevelCommand : Command
    {
        [CommandArgument(Description = "The level, e.g. Levels/MP_Example/MP_Example: its bundle is loaded with each of its sub-worlds'.")]
        public string? Level { get; set; }

        [CommandArgument(Description = "The id of the game without the level, when the superbundle's game has parts of the level mounted too: what that one has would count as the game's own.", Optional = true)]
        public int GameId { get; set; }

        /// <summary>The source, for a level that is made from another engine's.</summary>
        internal ImportedLevel? Import { get; init; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Sb = (SbBuildingContext)p_Context;
            if (s_Sb.Target is not { Game: var s_Game })
            {
                p_Writer.WriteLine("No game of the superbundle's engine is mounted.");
                return false;
            }

            IEngineMounter? s_Plain = null;
            if (GameId != 0 && !((BaseContext)s_Sb.Parent!).TryGetMounterById(GameId, out s_Plain))
            {
                p_Writer.WriteLine($"No game with id '{GameId}' is mounted.");
                return false;
            }
            s_Plain ??= s_Game;

            var s_Bundles = s_Sb.GetBundles().Values.ToDictionary(p_B => p_B.BundleName[(p_B.BundleName.IndexOf('/') + 1)..], StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(Level) || !s_Bundles.TryGetValue(Level, out var s_Level))
            {
                p_Writer.WriteLine($"The superbundle has no level '{Level}'.");
                return false;
            }

            LevelCheck.Bundle Read(BundleDescriptor p_Bundle) => new(p_Bundle.BundleName,
                p_Bundle.Partitions.AsParallel().AsOrdered().Select(p_P => s_Sb.Partitions.Reader.FromPartitionObject(p_P.Key, p_P.Value as IObjectVariant ?? new BundlePartitionVariant(p_P.Value, p_Bundle.BundleName))).ToList(),
                p_Bundle.Resources.ToDictionary(p_R => p_R.Key.ToLowerInvariant(), p_R => new Func<(byte[], byte[]?)>(() => (p_R.Value.ReadAll(), p_R.Value.TryGetMeta(out var s_Meta) ? s_Meta : null))))
                { Textures = p_Bundle.Resources.Where(p_R => p_R.Value.GetResourceType() == ResourceType.DxTexture).Select(p_R => p_R.Key.ToLowerInvariant()).ToHashSet() };

            // A sub-world's bundle is named as its partition is.
            var s_Worlds = s_Bundles.Where(p_B => p_B.Value != s_Level && p_B.Value.Partitions.Keys.Contains(p_B.Key, StringComparer.OrdinalIgnoreCase)).Select(p_B => Read(p_B.Value)).ToList();
            var s_Main = Read(s_Level);
            var s_Chunks = s_Bundles.Values.SelectMany(p_B => p_B.Chunks).DistinctBy(p_C => p_C.Key).ToDictionary();
            IChunkObject? Chunk(GUID p_Id) => s_Chunks.TryGetValue(p_Id, out var s_Chunk) ? s_Chunk : s_Game.TryGetChunk(p_Id, out var s_Mounted) ? s_Mounted.Whole() : null;
            var s_Faults = new LevelCheck(s_Plain, s_Sb.Partitions.Reader).Faults(s_Main, s_Worlds).Concat(LevelCheck.WorldFaults(s_Main, s_Worlds)).Concat(new LevelDrawCheck(s_Plain).Faults([s_Main, .. s_Worlds], Chunk, Import?.Environment?.Exposure))
                .Concat(Import == null ? [] : LevelStationCheck.Faults(Import).Concat(ImportedLevelCheck.Faults(Import))).ToList();
            foreach (var s_Fault in s_Faults)
                p_Writer.WriteLine($"  FAULT {s_Fault}");
            p_Writer.WriteLine(s_Faults.Count == 0 ? $"'{Level}' has what the game takes from it unchecked, and is drawn as it can." : $"'{Level}' has {s_Faults.Count} fault(s) the game would crash with or draw it wrong for.");
            return s_Faults.Count == 0;
        }
    }
}
