using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;
using RimeLib.Terrain.Resources;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Whether a level can be drawn as its source is: a ground that fits what the engine draws in a view, light of its
    /// own, and colours that run from dark to bright.
    /// </summary>
    internal sealed class LevelDrawCheck(IEngineMounter p_Game)
    {
        /// <summary>
        /// The blocks of decals and water a level may have, once more for each that is also drawn for its depth. The engine
        /// writes a command for each in view into a list of 4096, with those of the ground, and past the end of it. The
        /// game's own levels have at most 1500.
        /// </summary>
        public const int MostDecalBlocks = 2048;

        /// <summary>The tiles of the ground: as many as the game's own level with the most, MP_WhitePeak.</summary>
        public const int MostTiles = 1157;

        /// <summary>What is wrong with a level, a line for each fault.</summary>
        /// <param name="p_Bundles">The level's bundle and its sub-worlds'.</param>
        /// <param name="p_Chunk">The data of a chunk.</param>
        /// <param name="p_Exposure">That of the source, for a level that is made from another engine's.</param>
        public IEnumerable<string> Faults(IReadOnlyList<LevelCheck.Bundle> p_Bundles, Func<GUID, byte[]?> p_Chunk, ImportedExposure? p_Exposure = null)
        {
            var s_Engine = p_Game.GetEngineType();
            var s_Resources = new Dictionary<string, Func<(byte[] Data, byte[]? Meta)>>();
            foreach (var (s_Name, s_Read) in p_Bundles.SelectMany(p_B => p_B.Resources))
                s_Resources.TryAdd(s_Name, s_Read);

            foreach (var (s_Name, s_Read) in s_Resources.Where(p_R => p_R.Key.EndsWith(".decals", StringComparison.Ordinal)))
            {
                using var s_Reader = new RimeReader(new MemoryStream(s_Read().Data));
                var s_Decals = EngineInterfaceRegistry.Create<ITerrainDecalsConverter>(s_Engine).Read(s_Reader);
                if (Blocks(s_Decals) is var s_Blocks and > MostDecalBlocks)
                    yield return $"TERRAIN {s_Name} has {s_Blocks} blocks of decals and water, more than {MostDecalBlocks}: those in view may not fit what the engine draws";
            }

            foreach (var (s_Name, s_Read) in s_Resources.Where(p_R => p_R.Key.EndsWith(".streamingtree", StringComparison.Ordinal)))
            {
                if (EngineInterfaceRegistry.Create<ITerrainHeightfield>(s_Engine).ReadHeightfield(new MemoryResource(s_Name, s_Read().Data, ResourceType.TerrainStreamingTree, null), p_Game, out var s_Heights)
                    && s_Heights!.Nodes.Count > MostTiles)
                    yield return $"TERRAIN {s_Name} has {s_Heights.Nodes.Count} tiles, more than {MostTiles}";
            }

            // What the game has is of its effects and of the level that the port is made like.
            var s_Own = p_Bundles.SelectMany(p_B => p_B.Partitions).DistinctBy(p_P => p_P.PartitionGuid).Where(p_P => !p_Game.TryGetPartitionByGuid(p_P.PartitionGuid, out _, out _)).ToList();
            var s_Components = s_Own.SelectMany(p_P => p_P.Instances).Where(p_I => p_I != null).ToLookup(p_I => p_I!.GetType().Name);
            if (!s_Components.Contains("OutdoorLightComponentData"))
                yield return "LIGHT no environment of the level has a sun: it would be drawn in the light the game starts with";

            if (p_Exposure != null && !s_Components["TonemapComponentData"].Any(p_C => p_Exposure.Equals(Exposure(p_C!))))
            {
                var s_Has = s_Components["TonemapComponentData"].Select(p_C => Exposure(p_C!)?.ToString()).DefaultIfEmpty("none");
                yield return $"EXPOSURE {string.Join(", ", s_Has)} is not that of the source, {p_Exposure}: it would be too bright or too dark";
            }

            foreach (var s_Texture in s_Components["ColorCorrectionComponentData"].Select(p_C => p_C!.GetType().GetProperty("ColorGradingTexture")?.GetValue(p_C)).OfType<CtrRefBase>().Where(p_R => !p_R.IsNull())
                         .Select(p_R => s_Own.Find(p_P => p_P.PartitionGuid.Equals(p_R.PartitionGuid))?.Name.ToLowerInvariant()).OfType<string>().Distinct().Order(StringComparer.Ordinal))
            {
                if (!s_Resources.TryGetValue(s_Texture, out var s_Read))
                    yield return $"COLOUR {s_Texture}: no bundle has its data";
                else if (!RunsDarkToBright(s_Texture, s_Read().Data, p_Chunk))
                    yield return $"COLOUR {s_Texture} does not run from dark to bright along its sides: the picture would have false colours";
            }
        }

        /// <summary>The exposure and the bloom that an environment gives the picture.</summary>
        internal static ImportedExposure? Exposure(DataContainerBase p_Tonemap)
        {
            object? Value(object p_From, string p_Name) => p_From.GetType().GetProperty(p_Name)?.GetValue(p_From);
            float Number(object p_From, string p_Name) => Value(p_From, p_Name) as float? ?? float.NaN;
            return Value(p_Tonemap, "BloomScale") is { } s_Bloom
                ? new ImportedExposure(Number(p_Tonemap, "MiddleGray"), Number(p_Tonemap, "MinExposure"), Number(p_Tonemap, "MaxExposure"), Number(p_Tonemap, "ExposureAdjustTime"),
                    new Vector3(Number(s_Bloom, "x"), Number(s_Bloom, "y"), Number(s_Bloom, "z")))
                : null;
        }

        /// <summary>The commands a view needs that has all of a terrain's decals and water in it.</summary>
        internal static int Blocks(TerrainDecalsResource p_Decals) => new[] { p_Decals.Geometry2d, p_Decals.Geometry3d, p_Decals.GeometryWater }
            .SelectMany(p_G => p_G.Blocks).Sum(p_B => p_B.ZOnlySurfaceShaderName.Length > 0 ? 2 : 1);

        /// <summary>
        /// Whether a table that gives each colour the one it is drawn as is one: a volume, whose corner of no colour is its
        /// darkest and the one across its brightest.
        /// </summary>
        private bool RunsDarkToBright(string p_Name, byte[] p_Header, Func<GUID, byte[]?> p_Chunk)
        {
            var s_Codec = EngineInterfaceRegistry.Create<ITextureCodec>(p_Game.GetEngineType());
            var s_Table = s_Codec.Decode(p_Name, p_Header, []);
            if (p_Chunk(s_Table.ChunkId) is not { } s_Data)
                return false;

            s_Table = s_Codec.Decode(p_Name, p_Header, s_Data);
            var s_Size = (int)s_Table.Format.RowSize(1);
            if (s_Table is not { Width: > 1, Height: > 1, Depth: > 1 } || s_Size != 4)
                return false;

            // Without the fourth byte, which is not a colour.
            int At(int p_X, int p_Y, int p_Z) => s_Table.Data.AsSpan(s_Size * (p_X + s_Table.Width * (p_Y + s_Table.Height * p_Z)), 3).ToArray().Sum(p_B => p_B);
            var (s_X, s_Y, s_Z) = (s_Table.Width - 1, s_Table.Height - 1, s_Table.Depth - 1);
            int[] s_Sides = [At(s_X, 0, 0), At(0, s_Y, 0), At(0, 0, s_Z)];
            return At(0, 0, 0) <= s_Sides.Min() && At(s_X, s_Y, s_Z) >= s_Sides.Max() && At(0, 0, 0) < At(s_X, s_Y, s_Z);
        }
    }
}
