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
    /// own, textures whose mips the engine finds, and colours that run from dark to bright.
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
        /// <param name="p_Chunk">A chunk, from the bundles or the game.</param>
        /// <param name="p_Exposure">That of the source, for a level that is made from another engine's.</param>
        public IEnumerable<string> Faults(IReadOnlyList<LevelCheck.Bundle> p_Bundles, Func<GUID, IChunkObject?> p_Chunk, ImportedExposure? p_Exposure = null)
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

            var s_Codec = EngineInterfaceRegistry.Create<ITextureCodec>(s_Engine);
            foreach (var s_Bundle in p_Bundles)
            foreach (var (s_Name, s_Read) in s_Bundle.Resources.Where(p_R => s_Bundle.Textures.Contains(p_R.Key) && !p_Game.TryGetResource(p_R.Key, out _)))
            {
                var s_Image = s_Codec.Decode(s_Name, s_Read().Data, []);
                if (p_Chunk(s_Image.ChunkId) is { } s_Chunk && MountedTextures.FirstMip(s_Chunk) is var s_FirstMip && !IsFirstMip(s_Image, s_FirstMip))
                    yield return $"TEXTURE {s_Name}: its chunk names {s_FirstMip?.ToString() ?? "no mip"} as the first, not {s_Image.MipBaseIndex}: the engine would mix up its mips or slices";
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

            // A look is one the level places. The others are what is seen through a sight, by heat or at night.
            var s_Looks = s_Components["VisualEnvironmentReferenceObjectData"].Select(p_R => p_R!.GetType().GetProperty("Blueprint")?.GetValue(p_R)).OfType<CtrRefBase>().Select(p_R => p_R.PartitionGuid).ToHashSet();
            var s_Tables = s_Own.SelectMany(p_P => p_P.Instances.Where(p_I => p_I?.GetType().Name == "ColorCorrectionComponentData").Select(p_C => (Look: s_Looks.Contains(p_P.PartitionGuid), Table: p_C.GetType().GetProperty("ColorGradingTexture")?.GetValue(p_C) as CtrRefBase)))
                .Where(p_T => p_T.Table?.IsNull() == false)
                .Select(p_T => (p_T.Look, Name: s_Own.Find(p_P => p_P.PartitionGuid.Equals(p_T.Table!.PartitionGuid))?.Name.ToLowerInvariant())).Where(p_T => p_T.Name != null)
                .GroupBy(p_T => p_T.Name!, p_T => p_T.Look).OrderBy(p_G => p_G.Key, StringComparer.Ordinal);
            foreach (var s_Table in s_Tables)
            {
                if (!s_Resources.TryGetValue(s_Table.Key, out var s_Read))
                {
                    yield return $"COLOUR {s_Table.Key}: no bundle has its data";
                    continue;
                }

                if (Table(s_Codec, s_Table.Key, s_Read().Data, p_Chunk) is not { } s_Colours || !RunsDarkToBright(s_Colours))
                    yield return $"COLOUR {s_Table.Key} does not run from dark to bright along its sides: the picture would have false colours";
                else if (s_Table.Any(p_L => p_L) && Fall(s_Colours) is var s_Fall and > MostFall)
                    yield return $"COLOUR {s_Table.Key} falls by {s_Fall} where a colour gets brighter, more than {MostFall}: the picture would have false colours";
            }
        }

        /// <summary>
        /// Whether a chunk that names this mip as its first, or none, goes with the texture. The game's own volumes and cube maps
        /// name it even when it is 0, flat textures only when it is another.
        /// </summary>
        public static bool IsFirstMip(TextureImage p_Image, int? p_Named) => (p_Named ?? (p_Image.Kind == TextureKind.Texture2D ? 0 : null)) == p_Image.MipBaseIndex;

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
        /// The most a colour of a look may fall by while its own side of the table gets brighter. In the games' looks it is 30,
        /// and 65 in one under water; from 122 on the tables show heat, and a byte that ran over falls by more than 200.
        /// </summary>
        internal const int MostFall = 96;

        private static TextureImage? Table(ITextureCodec p_Codec, string p_Name, byte[] p_Header, Func<GUID, IChunkObject?> p_Chunk) =>
            p_Chunk(p_Codec.Decode(p_Name, p_Header, []).ChunkId) is { } s_Chunk ? p_Codec.Decode(p_Name, p_Header, s_Chunk.ReadAll()) : null;

        /// <summary>How far one of the three colours falls below what it was, at most, along any line of the table that it gets brighter on.</summary>
        internal static int Fall(TextureImage p_Table)
        {
            int[] s_Sizes = [p_Table.Width, p_Table.Height, p_Table.Depth], s_Steps = [4, 4 * p_Table.Width, 4 * p_Table.Width * p_Table.Height];
            var s_Fall = 0;
            for (var c = 0; c < 3; ++c)
            {
                var (s_One, s_Other) = ((c + 1) % 3, (c + 2) % 3);
                for (var i = 0; i < s_Sizes[s_One] * s_Sizes[s_Other]; ++i)
                {
                    var s_At = i % s_Sizes[s_One] * s_Steps[s_One] + i / s_Sizes[s_One] * s_Steps[s_Other] + c;
                    var s_Highest = 0;
                    for (var j = 0; j < s_Sizes[c]; ++j, s_At += s_Steps[c])
                    {
                        s_Highest = System.Math.Max(s_Highest, p_Table.Data[s_At]);
                        s_Fall = System.Math.Max(s_Fall, s_Highest - p_Table.Data[s_At]);
                    }
                }
            }

            return s_Fall;
        }

        /// <summary>
        /// Whether a table that gives each colour the one it is drawn as is one: a volume, whose corner of no colour is its
        /// darkest and the one across its brightest. At the end of each side its own colour is brighter.
        /// </summary>
        internal static bool RunsDarkToBright(TextureImage p_Table)
        {
            var s_Size = (int)p_Table.Format.RowSize(1);
            if (p_Table is not { Width: > 1, Height: > 1, Depth: > 1 } || s_Size != 4)
                return false;

            // The fourth byte is not a colour.
            byte[] At(int p_X, int p_Y, int p_Z) => p_Table.Data.AsSpan(s_Size * (p_X + p_Table.Width * (p_Y + p_Table.Height * p_Z)), 3).ToArray();
            var (s_X, s_Y, s_Z) = (p_Table.Width - 1, p_Table.Height - 1, p_Table.Depth - 1);
            var (s_Black, s_White) = (At(0, 0, 0), At(s_X, s_Y, s_Z));
            byte[][] s_Sides = [At(s_X, 0, 0), At(0, s_Y, 0), At(0, 0, s_Z)], s_Across = [At(0, s_Y, s_Z), At(s_X, 0, s_Z), At(s_X, s_Y, 0)];
            static int Light(byte[] p_Colour) => p_Colour.Sum(p_B => p_B);
            return s_Sides.All(p_S => Light(s_Black) <= Light(p_S) && Light(p_S) <= Light(s_White))
                && Enumerable.Range(0, 3).All(p_C => s_Black[p_C] < s_Sides[p_C][p_C] && s_Across[p_C][p_C] <= s_White[p_C]);
        }
    }
}
