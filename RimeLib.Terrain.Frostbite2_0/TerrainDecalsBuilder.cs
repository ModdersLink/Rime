using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Terrain.Resources;

namespace RimeLib.Terrain.Frostbite2_0
{
    /// <summary>
    /// Builds a Frostbite 2 TerrainDecals resource block by block. A block's vertex range is a range of
    /// vertex indices into its geometry's vertices and its indices index the whole geometry.
    /// </summary>
    public sealed class TerrainDecalsBuilder
    {
        /// <summary>The Y bounds Frostbite 2 gives a 2d block, which is drawn on the terrain at any height.</summary>
        public const float UnboundedY = 1e20f;

        private readonly TerrainDecalsResource m_Decals;

        /// <param name="p_Header">The resource whose draw distances and decal cells the built one takes.</param>
        public TerrainDecalsBuilder(TerrainDecalsResource p_Header)
        {
            m_Decals = new TerrainDecalsResource
            {
                Decal3dFarDrawDistance = p_Header.Decal3dFarDrawDistance,
                Decal2dNearDrawDistance = p_Header.Decal2dNearDrawDistance,
                DecalCellsPerHeightfieldTileSide = p_Header.DecalCellsPerHeightfieldTileSide,
                DecalDestructionMaskEnable = p_Header.DecalDestructionMaskEnable,
                Geometry2d = new DecalGeometry { Vertices = new List<DecalVertex>() },
                Geometry3d = new DecalGeometry { Vertices = new List<DecalVertex>() },
                GeometryWater = new DecalGeometry { WaterVertices = new List<DecalWaterVertex>() },
            };
        }

        /// <summary>
        /// Adds a 2d or 3d block drawn with <paramref name="p_Shader"/>, with <paramref name="p_Block"/>'s
        /// bounds and draw distance.
        /// </summary>
        /// <param name="p_Indices">Triangle list indices into <paramref name="p_Vertices"/>.</param>
        public void Add(DecalGeometryKind p_Kind, DecalBlock p_Block, string p_Shader, string p_ZOnlyShader,
            IReadOnlyList<DecalVertex> p_Vertices, IReadOnlyList<uint> p_Indices)
        {
            if (p_Kind == DecalGeometryKind.Water)
                throw new ArgumentException("water blocks have another vertex layout", nameof(p_Kind));

            var s_Geometry = Geometry(p_Kind);
            var s_Begin = (uint)s_Geometry.Vertices!.Count;

            s_Geometry.Blocks.Add(new DecalBlock
            {
                SurfaceShaderName = p_Shader,
                ZOnlySurfaceShaderName = p_ZOnlyShader,
                StartIndex = (uint)s_Geometry.Indices.Count,
                PrimitiveCount = (uint)(p_Indices.Count / 3),
                BoundingBox = (float[])p_Block.BoundingBox.Clone(),
                BoundingBox2 = (float[])p_Block.BoundingBox2.Clone(),
                DrawDistance = p_Block.DrawDistance,
                VertexBegin = s_Begin,
                VertexEnd = s_Begin + (uint)p_Vertices.Count,
            });
            ++s_Geometry.BlockCount;

            s_Geometry.Vertices.AddRange(p_Vertices);
            s_Geometry.Indices.AddRange(p_Indices.Select(p_Index => s_Begin + p_Index));
        }

        /// <summary>
        /// Adds a 3d block's geometry as a 2d block drawn with <paramref name="p_Shader"/>: its vertices
        /// without their height, its bounds unbounded in Y.
        /// </summary>
        public void AddAs2d(DecalBlock p_Block, string p_Shader, string p_ZOnlyShader, IReadOnlyList<DecalVertex> p_Vertices, IReadOnlyList<uint> p_Indices)
        {
            var s_Block = new DecalBlock
            {
                BoundingBox = (float[])p_Block.BoundingBox.Clone(),
                BoundingBox2 = (float[])p_Block.BoundingBox2.Clone(),
                DrawDistance = p_Block.DrawDistance,
            };
            foreach (var s_Box in new[] { s_Block.BoundingBox, s_Block.BoundingBox2 })
            {
                s_Box[1] = UnboundedY;
                s_Box[4] = -UnboundedY;
            }

            var s_Vertices = p_Vertices.Select(p_Vertex => new DecalVertex
            {
                Position = [p_Vertex.Position[0], p_Vertex.Position[2]],
                TexCoord = (float[])p_Vertex.TexCoord.Clone(),
                UserMasks = (ushort[])p_Vertex.UserMasks.Clone(),
            }).ToList();

            Add(DecalGeometryKind.Decal2d, s_Block, p_Shader, p_ZOnlyShader, s_Vertices, p_Indices);
        }

        /// <summary>The sides of a block of water: a level's own are smaller where a shore needs the ground's height below in more detail.</summary>
        private const float c_WaterCell = 128;

        /// <summary>
        /// Adds a level stretch of water between two corners at the height of its surface, a block for each cell of the
        /// decals' grid it reaches.
        /// </summary>
        public void AddWater(string p_Shader, Vector3 p_Min, Vector3 p_Max)
        {
            static ushort Half(float p_Value) => BitConverter.HalfToUInt16Bits((Half)p_Value);

            var s_Geometry = m_Decals.GeometryWater;
            for (var s_CellX = MathF.Floor(p_Min.X / c_WaterCell) * c_WaterCell; s_CellX < p_Max.X; s_CellX += c_WaterCell)
            {
                for (var s_CellZ = MathF.Floor(p_Min.Z / c_WaterCell) * c_WaterCell; s_CellZ < p_Max.Z; s_CellZ += c_WaterCell)
                {
                    var (s_MinX, s_MinZ) = (MathF.Max(p_Min.X, s_CellX), MathF.Max(p_Min.Z, s_CellZ));
                    var (s_MaxX, s_MaxZ) = (MathF.Min(p_Max.X, s_CellX + c_WaterCell), MathF.Min(p_Max.Z, s_CellZ + c_WaterCell));
                    var s_Begin = (uint)s_Geometry.WaterVertices!.Count;
                    s_Geometry.Blocks.Add(new DecalBlock
                    {
                        SurfaceShaderName = p_Shader,
                        StartIndex = (uint)s_Geometry.Indices.Count,
                        PrimitiveCount = 2,
                        BoundingBox = [s_MinX, p_Min.Y, s_MinZ, s_MaxX, p_Min.Y, s_MaxZ],
                        BoundingBox2 = [s_CellX, p_Min.Y, s_CellZ, s_CellX + c_WaterCell, p_Min.Y, s_CellZ + c_WaterCell],
                        DrawDistance = c_WaterDrawDistance,
                        VertexBegin = s_Begin,
                        VertexEnd = s_Begin + 4,
                    });
                    ++s_Geometry.BlockCount;
                    foreach (var (s_X, s_Z) in new[] { (s_MinX, s_MinZ), (s_MinX, s_MaxZ), (s_MaxX, s_MaxZ), (s_MaxX, s_MinZ) })
                    {
                        s_Geometry.WaterVertices.Add(new DecalWaterVertex
                        {
                            Position = [Half(s_X), Half(p_Min.Y), Half(s_Z), Half(1)],
                            Normal = [0, Half(1), 0, 0],
                            Tangent = [Half(1), 0, 0, 0],
                            TexCoord = [Half(s_X / c_WaterTexture), Half(s_Z / c_WaterTexture)],
                            UserMasks = [Half(1), Half(1), Half(1), Half(1)],
                        });
                    }
                    s_Geometry.Indices.AddRange(new uint[] { 0, 1, 2, 0, 2, 3 }.Select(p_Index => s_Begin + p_Index));
                }
            }
        }

        /// <summary>What the game's own water blocks all have, and how many metres of them their texture coordinates go once around in.</summary>
        private const float c_WaterDrawDistance = 1f / 101, c_WaterTexture = 512;

        public TerrainDecalsResource Build() => m_Decals;

        private DecalGeometry Geometry(DecalGeometryKind p_Kind) =>
            p_Kind == DecalGeometryKind.Decal2d ? m_Decals.Geometry2d : m_Decals.Geometry3d;
    }
}
