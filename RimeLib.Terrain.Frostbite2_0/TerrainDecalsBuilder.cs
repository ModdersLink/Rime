using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Terrain.Resources;
using StableMath = RimeLib.Math.StableMath;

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
        /// How far from its middle a level's own ground goes, which is also the side of a block of water farther out, and
        /// how many blocks of a stretch may be on that ground. The game draws each with a command of its own into a list
        /// of 4096 for the whole terrain, and writes past its end; none of its levels has more than some hundreds, of up
        /// to 1861 metres.
        /// </summary>
        private const float c_WaterGround = 4096;
        private const int c_WaterBlocks = 256;

        /// <summary>
        /// Adds a level stretch of water between two corners at the height of its surface, in blocks of a grid. A sea that
        /// goes on around the level has larger ones the farther out they are.
        /// </summary>
        public void AddWater(string p_Shader, Vector3 p_Min, Vector3 p_Max)
        {
            // On the level's own ground.
            static int Count(float p_From, float p_To, float p_Side) =>
                System.Math.Max((int)MathF.Ceiling(MathF.Min(p_To, c_WaterGround) / p_Side) - (int)MathF.Floor(MathF.Max(p_From, -c_WaterGround) / p_Side), 0);

            var s_Near = c_WaterCell;
            while (s_Near < c_WaterGround && Count(p_Min.X, p_Max.X, s_Near) * Count(p_Min.Z, p_Max.Z, s_Near) > c_WaterBlocks)
                s_Near *= 2;

            for (var x = (int)MathF.Floor(p_Min.X / c_WaterGround); x * c_WaterGround < p_Max.X; x++)
            for (var z = (int)MathF.Floor(p_Min.Z / c_WaterGround); z * c_WaterGround < p_Max.Z; z++)
            {
                var s_IsNear = x is -1 or 0 && z is -1 or 0;
                var s_Side = s_IsNear ? s_Near : c_WaterGround;
                for (var s_X = x * c_WaterGround; s_X < (x + 1) * c_WaterGround; s_X += s_Side)
                for (var s_Z = z * c_WaterGround; s_Z < (z + 1) * c_WaterGround; s_Z += s_Side)
                {
                    var (s_From, s_To) = (Vector2.Max(new(s_X, s_Z), new(p_Min.X, p_Min.Z)), Vector2.Min(new(s_X + s_Side, s_Z + s_Side), new(p_Max.X, p_Max.Z)));
                    if (s_From.X >= s_To.X || s_From.Y >= s_To.Y)
                        continue;

                    var s_Corners = new[] { s_From, new(s_From.X, s_To.Y), s_To, new(s_To.X, s_From.Y) }
                        .Select(p_C => new GroundDecalVertex(new Vector3(p_C.X, p_Min.Y, p_C.Y), default, default)).ToList();
                    AddWaterBlock(p_Shader, p_Min.Y, new(s_X, s_Z), s_Side, s_Corners, [0, 1, 2, 0, 2, 3]);
                }
            }
        }

        /// <summary>Adds triangles of water, a block for each cell of the decals' grid they reach.</summary>
        public void AddWater(GroundWater p_Water)
        {
            var s_Triangles = p_Water.Indices.Select(i => new GroundDecalVertex(new Vector3(p_Water.Vertices[i].X, p_Water.Height, p_Water.Vertices[i].Y), default, default)).Chunk(3);
            foreach (var (s_Cell, s_Polygons) in Cells(s_Triangles, c_WaterCell))
            {
                var (s_Vertices, s_Indices) = Triangulate(s_Polygons);
                if (s_Indices.Count > 0)
                    AddWaterBlock(p_Water.Shader, p_Water.Height, new(s_Cell.X * c_WaterCell, s_Cell.Z * c_WaterCell), c_WaterCell, s_Vertices, s_Indices);
            }
        }

        private void AddWaterBlock(string p_Shader, float p_Height, Vector2 p_Cell, float p_Side, List<GroundDecalVertex> p_Vertices, List<uint> p_Indices)
        {
            static ushort Half(float p_Value) => BitConverter.HalfToUInt16Bits((Half)p_Value);

            var s_Geometry = m_Decals.GeometryWater;
            var s_Begin = (uint)s_Geometry.WaterVertices!.Count;
            s_Geometry.Blocks.Add(new DecalBlock
            {
                SurfaceShaderName = p_Shader,
                StartIndex = (uint)s_Geometry.Indices.Count,
                PrimitiveCount = (uint)(p_Indices.Count / 3),
                BoundingBox = Bounds(p_Vertices),
                BoundingBox2 = [p_Cell.X, p_Height, p_Cell.Y, p_Cell.X + p_Side, p_Height, p_Cell.Y + p_Side],
                DrawDistance = c_DrawDistance,
                VertexBegin = s_Begin,
                VertexEnd = s_Begin + (uint)p_Vertices.Count,
            });
            ++s_Geometry.BlockCount;
            s_Geometry.WaterVertices.AddRange(p_Vertices.Select(p_V => new DecalWaterVertex
            {
                Position = [Half(p_V.Position.X), Half(p_V.Position.Y), Half(p_V.Position.Z), Half(1)],
                Normal = [0, Half(1), 0, 0],
                Tangent = [Half(1), 0, 0, 0],
                TexCoord = [Half(p_V.Position.X / c_WaterTexture), Half(p_V.Position.Z / c_WaterTexture)],
                UserMasks = [Half(1), Half(1), Half(1), Half(1)],
            }));
            s_Geometry.Indices.AddRange(p_Indices.Select(p_Index => s_Begin + p_Index));
        }

        /// <summary>The sides of a decal block, and of the squares whose corners put the triangles near the camera on the ground.</summary>
        private const float c_DecalCell = 64, c_GroundCell = 4;

        /// <summary>Metres that a triangle may be off the ground and still lie on it.</summary>
        private const float c_OnGround = 1;

        /// <summary>
        /// Adds triangles that follow the ground. Those above it, where a road goes over a bridge, are only drawn near the
        /// camera, for the far ones become part of the ground.
        /// </summary>
        /// <param name="p_Height">The height of the ground by an x and a z.</param>
        public void AddDecals(IReadOnlyList<GroundDecals> p_Decals, Func<double, double, double>? p_Height)
        {
            // The blocks of a shader follow each other.
            foreach (var s_Same in p_Decals.GroupBy(p_D => (p_D.FarShader, p_D.NearShader)))
            {
                var s_Triangles = s_Same.SelectMany(p_D => p_D.Indices.Select(i => p_D.Vertices[i]).Chunk(3)).ToList();
                bool IsOnGround(GroundDecalVertex[] p_Triangle) => p_Triangle.All(p_V => MathF.Abs(p_V.Position.Y - (float)p_Height!(p_V.Position.X, p_V.Position.Z)) < c_OnGround);
                var s_OnGround = s_Triangles.Where(IsOnGround).ToHashSet();

                foreach (var (s_Cell, s_Polygons) in Cells(s_Triangles.Where(s_OnGround.Contains), c_DecalCell))
                {
                    var (s_Vertices, s_Indices) = Triangulate(s_Polygons);
                    if (s_Indices.Count > 0)
                        AddAs2d(Block(s_Cell, s_Vertices), s_Same.Key.FarShader, "", s_Vertices.Select(Vertex).ToList(), s_Indices);
                }

                var s_Near = Cells(s_Triangles.Where(s_OnGround.Contains), c_GroundCell).SelectMany(p_C => p_C.Polygons)
                    .Select(p_P => p_P.Select(p_V => p_V with { Position = p_V.Position with { Y = (float)p_Height!(p_V.Position.X, p_V.Position.Z) } }).ToArray());
                foreach (var (s_Cell, s_Polygons) in Cells(s_Near.Concat(s_Triangles.Where(p_T => !s_OnGround.Contains(p_T))), c_DecalCell))
                {
                    var (s_Vertices, s_Indices) = Triangulate(s_Polygons);
                    if (s_Indices.Count > 0)
                        Add(DecalGeometryKind.Decal3d, Block(s_Cell, s_Vertices), s_Same.Key.NearShader, "", s_Vertices.Select(Vertex).ToList(), s_Indices);
                }
            }

            static DecalVertex Vertex(GroundDecalVertex p_Vertex) => new()
            {
                Position = [p_Vertex.Position.X, p_Vertex.Position.Y, p_Vertex.Position.Z],
                TexCoord = [p_Vertex.TexCoord.X, p_Vertex.TexCoord.Y],
                UserMasks = Enumerable.Range(0, 4).Select(i => BitConverter.HalfToUInt16Bits((Half)p_Vertex.Masks[i])).ToArray(),
            };

            static DecalBlock Block((int X, int Z) p_Cell, List<GroundDecalVertex> p_Vertices)
            {
                var s_Bounds = Bounds(p_Vertices);
                return new DecalBlock
                {
                    BoundingBox = s_Bounds,
                    BoundingBox2 = [p_Cell.X * c_DecalCell, s_Bounds[1], p_Cell.Z * c_DecalCell, (p_Cell.X + 1) * c_DecalCell, s_Bounds[4], (p_Cell.Z + 1) * c_DecalCell],
                    DrawDistance = c_DrawDistance,
                };
            }
        }

        private static float[] Bounds(List<GroundDecalVertex> p_Vertices)
        {
            var s_Min = p_Vertices.Aggregate(new Vector3(float.MaxValue), (p_M, p_V) => Vector3.Min(p_M, p_V.Position));
            var s_Max = p_Vertices.Aggregate(new Vector3(float.MinValue), (p_M, p_V) => Vector3.Max(p_M, p_V.Position));
            return [s_Min.X, s_Min.Y, s_Min.Z, s_Max.X, s_Max.Y, s_Max.Z];
        }

        /// <summary>The parts of convex polygons in each square of a grid that they reach, in their order.</summary>
        private static List<((int X, int Z) Cell, List<GroundDecalVertex[]> Polygons)> Cells(IEnumerable<GroundDecalVertex[]> p_Polygons, float p_Size)
        {
            var s_Cells = new Dictionary<(int, int), List<GroundDecalVertex[]>>();
            foreach (var s_Polygon in p_Polygons)
            {
                int Index(float p_Value) => (int)MathF.Floor(p_Value / p_Size);
                var (s_MinX, s_MaxX) = (Index(s_Polygon.Min(p_V => p_V.Position.X)), Index(s_Polygon.Max(p_V => p_V.Position.X)));
                for (var x = s_MinX; x <= s_MaxX; ++x)
                {
                    var s_Column = Clipped(Clipped(s_Polygon, 0, x * p_Size, 1), 0, (x + 1) * p_Size, -1);
                    if (s_Column.Length < 3)
                        continue;

                    var (s_MinZ, s_MaxZ) = (Index(s_Column.Min(p_V => p_V.Position.Z)), Index(s_Column.Max(p_V => p_V.Position.Z)));
                    for (var z = s_MinZ; z <= s_MaxZ; ++z)
                    {
                        var s_Part = Clipped(Clipped(s_Column, 2, z * p_Size, 1), 2, (z + 1) * p_Size, -1);
                        if (s_Part.Length < 3)
                            continue;
                        if (!s_Cells.TryGetValue((x, z), out var s_Parts))
                            s_Cells[(x, z)] = s_Parts = [];
                        s_Parts.Add(s_Part);
                    }
                }
            }

            return s_Cells.OrderBy(p_C => p_C.Key).Select(p_C => (p_C.Key, p_C.Value)).ToList();
        }

        /// <summary>The part of a convex polygon on one side of a plane across an axis.</summary>
        private static GroundDecalVertex[] Clipped(GroundDecalVertex[] p_Polygon, int p_Axis, float p_At, int p_Side)
        {
            float Distance(GroundDecalVertex p_Vertex) => (p_Vertex.Position[p_Axis] - p_At) * p_Side;
            if (p_Polygon.All(p_V => Distance(p_V) >= 0))
                return p_Polygon;

            var s_Kept = new List<GroundDecalVertex>();
            for (var i = 0; i < p_Polygon.Length; ++i)
            {
                var (s_From, s_To) = (p_Polygon[i], p_Polygon[(i + 1) % p_Polygon.Length]);
                var (s_FromDistance, s_ToDistance) = (Distance(s_From), Distance(s_To));
                if (s_FromDistance >= 0)
                    s_Kept.Add(s_From);
                if (s_FromDistance > 0 && s_ToDistance < 0 || s_FromDistance < 0 && s_ToDistance > 0)
                {
                    var t = s_FromDistance / (s_FromDistance - s_ToDistance);
                    var s_Position = StableMath.Lerp(s_From.Position, s_To.Position, t);
                    s_Position[p_Axis] = p_At;
                    s_Kept.Add(new GroundDecalVertex(s_Position, StableMath.Lerp(s_From.TexCoord, s_To.TexCoord, t), StableMath.Lerp(s_From.Masks, s_To.Masks, t)));
                }
            }

            return s_Kept.ToArray();
        }

        /// <summary>The triangles of convex polygons, all wound the way the engine sees from above.</summary>
        private static (List<GroundDecalVertex> Vertices, List<uint> Indices) Triangulate(IEnumerable<GroundDecalVertex[]> p_Polygons)
        {
            const float c_LeastArea = 1e-4f;
            var s_Known = new Dictionary<GroundDecalVertex, uint>();
            var s_Vertices = new List<GroundDecalVertex>();
            var s_Indices = new List<uint>();
            uint Index(GroundDecalVertex p_Vertex)
            {
                if (s_Known.TryGetValue(p_Vertex, out var s_Index))
                    return s_Index;

                s_Vertices.Add(p_Vertex);
                return s_Known[p_Vertex] = (uint)s_Vertices.Count - 1;
            }

            foreach (var s_Polygon in p_Polygons)
            {
                for (var i = 2; i < s_Polygon.Length; ++i)
                {
                    var (a, b, c) = (s_Polygon[0], s_Polygon[i - 1], s_Polygon[i]);
                    var (s_B, s_C) = (b.Position - a.Position, c.Position - a.Position);
                    var s_Area = s_B.X * s_C.Z - s_B.Z * s_C.X;
                    if (MathF.Abs(s_Area) < c_LeastArea)
                        continue;
                    if (s_Area > 0)
                        (b, c) = (c, b);
                    s_Indices.AddRange([Index(a), Index(b), Index(c)]);
                }
            }

            return (s_Vertices, s_Indices);
        }

        /// <summary>What most of the game's own blocks have, and how many metres of them their texture coordinates go once around in.</summary>
        private const float c_DrawDistance = 1f / 101, c_WaterTexture = 512;

        public TerrainDecalsResource Build() => m_Decals;

        private DecalGeometry Geometry(DecalGeometryKind p_Kind) =>
            p_Kind == DecalGeometryKind.Decal2d ? m_Decals.Geometry2d : m_Decals.Geometry3d;
    }
}
