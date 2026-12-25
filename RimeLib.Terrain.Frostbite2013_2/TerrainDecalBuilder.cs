using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Terrain.Resources;

namespace RimeLib.Terrain.Frostbite2013_2
{
    /// <summary>One RibbonPointData of a road: the ribbon's half widths and user masks at a control point.</summary>
    public sealed class RoadRibbonPoint
    {
        public float Left { get; set; } = 5.0f;
        public float Right { get; set; } = -5.0f;
        public Vector4 UserMaskLeft { get; set; } = Vector4.One;
        public Vector4 UserMaskRight { get; set; } = Vector4.One;
    }

    /// <summary>
    /// What a RoadData carries for its terrain decal, with the shaders as names (empty for none). The
    /// defaults are RoadData's, RibbonData's, VisualVectorShapeData's and VectorShapeData's.
    /// </summary>
    public sealed class RoadInput
    {
        /// <summary>Control points in world space; y is used only when <see cref="StickToTerrain"/> is off.</summary>
        public List<Vector3> Points { get; set; } = new();
        public float Tension { get; set; } = 0.5f;
        public bool IsClosed { get; set; }
        public float ErrorTolerance { get; set; } = 0.1f;
        public uint DrawOrderIndex { get; set; } = 100;
        public float TessellationTriangleSize { get; set; } = 4.0f;

        /// <summary>One per control point; missing ones take RibbonPointData's defaults (as the engine does).</summary>
        public List<RoadRibbonPoint> RibbonPoints { get; set; } = new();

        public float UvTileFactor { get; set; } = 1.0f;
        public bool StickToTerrain { get; set; } = true;
        public bool TangentSpaceEnable { get; set; }

        public string Shader2d { get; set; } = "";
        public string Shader3d { get; set; } = "";
        public string Shader3dZOnly { get; set; } = "";
        public string Shader2dMeshScatteringMask { get; set; } = "";
    }

    /// <summary>
    /// Builds a Frostbite 2013.2 (BF4) TerrainDecals resource from roads the way the engine's
    /// decal build does: a port of SplineTesselator (thin splines) and of the decal tessellation steps
    /// (gather per material, cull per leaf, split into cells, triangulate quads, split by planes,
    /// weld vertices, ground clamp, build geometry lists, write output geometry).
    /// </summary>
    public static class TerrainDecalBuilder
    {
        /// <summary>
        /// Tessellates <paramref name="p_Roads"/> into the 2d and 3d decal geometries. The heightfield is
        /// a quadtree over the terrain extent whose leaves are <paramref name="p_HeightfieldTileSize"/>
        /// wide; each leaf is split into DecalCellsPerHeightfieldTileSide^2 decal cells (from the
        /// template). <paramref name="p_HeightAt"/> gives the terrain height at world (x, z), used for
        /// ground clamping.
        /// </summary>
        public static TerrainDecalsResource Build(
            IEnumerable<RoadInput> p_Roads,
            Func<float, float, float> p_HeightAt,
            float p_MinX, float p_MinZ, float p_MaxX, float p_MaxZ,
            float p_HeightfieldTileSize,
            TerrainDecalsResource p_HeaderTemplate)
        {
            if (p_HeightfieldTileSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(p_HeightfieldTileSize));

            var s_CellsPerTileSide = System.Math.Max(1u, p_HeaderTemplate.DecalCellsPerHeightfieldTileSide);

            var s_Resource = new TerrainDecalsResource
            {
                Decal3dFarDrawDistance = p_HeaderTemplate.Decal3dFarDrawDistance,
                Decal2dNearDrawDistance = p_HeaderTemplate.Decal2dNearDrawDistance,
                DecalCellsPerHeightfieldTileSide = p_HeaderTemplate.DecalCellsPerHeightfieldTileSide,
                DecalDestructionMaskEnable = p_HeaderTemplate.DecalDestructionMaskEnable,
            };

            // Gather geometry for each road entity (merged per material).
            var s_GeometryPerMaterial = new SortedDictionary<DecalTessellator.DecalMaterial, DecalTessellator.RawDecalGeometry>(DecalTessellator.DecalMaterialComparer.Instance);
            foreach (var s_Road in p_Roads)
                DecalTessellator.GatherRoadGeometry(s_Road, s_GeometryPerMaterial);

            // Flatten the heightfield quadtree into a node list.
            var s_Heightfields = DecalTessellator.FlattenHeightfield(p_MinX, p_MinZ, p_MaxX, p_MaxZ, p_HeightfieldTileSize, p_HeightAt);

            foreach (var s_Bucket in new[] { DecalTessellator.Bucket2d, DecalTessellator.Bucket3d })
            {
                var s_DecalGeometries = new List<(DecalTessellator.DecalMaterial Material, List<DecalTessellator.DecalGeometry> Geometries)>();
                uint s_VertexBytes = 0, s_IndexCount = 0;

                foreach (var s_Pair in s_GeometryPerMaterial)
                    DecalTessellator.BuildDecalGeometryList(s_Pair.Key, s_Pair.Value, s_Bucket, s_Heightfields, s_CellsPerTileSide, false, s_DecalGeometries, ref s_VertexBytes, ref s_IndexCount);

                var s_Geometry = new DecalGeometry();
                if (s_VertexBytes != 0)
                {
                    DecalTessellator.BuildOutputGeometry(s_DecalGeometries, s_Bucket, s_Geometry);
                    if (s_Geometry.VertexData!.Length != s_VertexBytes || s_Geometry.Indices.Count != s_IndexCount)
                        throw new InvalidOperationException("TerrainDecalBuilder: output buffer sizes do not match the geometry list.");
                }

                if (s_Bucket == DecalTessellator.Bucket2d)
                    s_Resource.Geometry2d = s_Geometry;
                else
                    s_Resource.Geometry3d = s_Geometry;
            }

            s_Resource.GeometryWater = new DecalGeometry();
            return s_Resource;
        }

        /// <summary>The byte size of one vertex of a 2013.2 block (the retail Terrain/Decal* vertex declarations).</summary>
        public static int VertexSize(DecalGeometryKind p_Kind, bool p_TangentSpaceEnable) =>
            DecalTessellator.GetVertexSize(p_Kind == DecalGeometryKind.Decal2d ? DecalTessellator.Bucket2d : DecalTessellator.Bucket3d, p_TangentSpaceEnable);
    }

    // ---------------------------------------------------------------------------------------------
    // SplineTesselator (Engine.Terrain.Base)
    // ---------------------------------------------------------------------------------------------

    internal struct ControlPoint
    {
        public Vector2 Pos;
        public Vector4 Masks;
        public Vector4 MasksLeft;
        public Vector4 MasksRight;
        public float Level;
        public float Left;
        public float Right;
    }

    internal struct ControlEdge
    {
        public int Start;
        public int End;
    }

    internal sealed class ControlSpline
    {
        public enum SplineType { CtThin, CtFill, CtFillInner }

        public SplineType Type;
        public List<ControlEdge> Edges = new();
        public ControlSpline? Inner;
        public float ErrorTolerance;
    }

    internal enum TesselatorType { WtThin, WtFill, WtJoin, WtLast }

    internal struct TesselatorVertex
    {
        public Vector2 Pos;
        public Vector4 Masks;
        public float Level;
        public float Gradient;
        public Vector2 Uv;
    }

    internal struct TesselatorTriangle
    {
        public int I0, I1, I2;
        public int Segment;
    }

    internal struct TesselatorQuad
    {
        public int I0, I1, I2, I3;
        public int Segment;

        public int this[int p_Index] => p_Index switch { 0 => I0, 1 => I1, 2 => I2, _ => I3 };
    }

    internal struct TesselatorSegment
    {
        public TesselatorType Type;
        public float Length;
        public int TriangleOffset;
        public int TriangleCount;
    }

    internal static class SplineTesselator
    {
        public enum UvMapMethod { UmmTiled, UmmContinuous }

        public sealed class Settings
        {
            public float StiffnessThin = 0.25f;
            public float StiffnessFill = 0.5f;
            public float TilesPerLength = 0.1f;
            public float MinStepDistance = 0.05f;
            public UvMapMethod UvMapMethod = UvMapMethod.UmmTiled;
        }

        private sealed class ControlEdgeWithOwner
        {
            public int Start;
            public int End;
            public ControlSpline Spline = null!;
        }

        private sealed class ThinSilouetteEdge
        {
            public int Start;
            public int End;
            public ControlSpline Spline = null!;
            public ThinSilouetteEdge? Prev;
            public ThinSilouetteEdge? Next;
        }

        public static void Freeze(
            Settings p_Settings,
            List<ControlPoint> p_Points,
            List<ControlSpline> p_Splines,
            List<TesselatorVertex> p_OutVertices,
            List<TesselatorTriangle> p_OutTriangles,
            List<TesselatorSegment> p_OutSegments,
            List<TesselatorQuad>? p_OutQuads)
        {
            if (p_Splines.Any(p_Spline => p_Spline.Type == ControlSpline.SplineType.CtFill && p_Spline.Edges.Count >= 3))
                throw new NotSupportedException("SplineTesselator: fill splines are not ported.");

            FreezeThin(p_Settings, p_Points, p_Splines, p_OutVertices, p_OutTriangles, p_OutSegments, p_OutQuads);

            // Unify all triangles.
            for (var i = 0; i < p_OutTriangles.Count; ++i)
            {
                var s_Triangle = p_OutTriangles[i];
                if (TriangleArea(p_OutVertices[s_Triangle.I0].Pos, p_OutVertices[s_Triangle.I1].Pos, p_OutVertices[s_Triangle.I2].Pos) > 0.0f)
                {
                    (s_Triangle.I1, s_Triangle.I2) = (s_Triangle.I2, s_Triangle.I1);
                    p_OutTriangles[i] = s_Triangle;
                }
            }
        }

        private static float TriangleArea(Vector2 a, Vector2 b, Vector2 c) =>
            a.X * (c.Y - b.Y) + b.X * (a.Y - c.Y) + c.X * (b.Y - a.Y);

        private static bool VertexEqual(in TesselatorVertex a, in TesselatorVertex b)
        {
            return
                (b.Pos - a.Pos).LengthSquared() <= (0.001f * 0.001f) &&
                MathF.Abs(b.Level - a.Level) <= 0.01f &&
                MathF.Abs(b.Gradient - a.Gradient) <= 0.001f &&
                (b.Masks - a.Masks).LengthSquared() <= 0.001f &&
                (b.Uv - a.Uv).LengthSquared() <= (0.01f * 0.01f);
        }

        private static int AddUnique(List<TesselatorVertex> p_Out, in TesselatorVertex p_Item)
        {
            for (var i = 0; i < p_Out.Count; ++i)
            {
                if (VertexEqual(p_Out[i], p_Item))
                    return i;
            }
            p_Out.Add(p_Item);
            return p_Out.Count - 1;
        }

        private static void CalculateUnmappedTesselatorVertices(
            float t,
            in TesselatorVertex lcp0, in TesselatorVertex lcp1,
            in TesselatorVertex rcp0, in TesselatorVertex rcp1,
            in TesselatorVertex lt0, in TesselatorVertex lt1,
            in TesselatorVertex rt0, in TesselatorVertex rt1,
            out TesselatorVertex outLeft, out TesselatorVertex outCenter, out TesselatorVertex outRight)
        {
            var t2 = t * t;
            var t3 = t2 * t;

            var h2 = 3.0f * t2 - t3 - t3;
            var h1 = 1.0f - h2;
            var h4 = t3 - t2;
            var h3 = h4 - t2 + t;

            outLeft = default;
            outLeft.Pos = h1 * lcp0.Pos + h2 * lcp1.Pos + h3 * lt0.Pos + h4 * lt1.Pos;
            outLeft.Masks = h1 * lcp0.Masks + h2 * lcp1.Masks + h3 * lt0.Masks + h4 * lt1.Masks;
            outLeft.Level = h1 * lcp0.Level + h2 * lcp1.Level + h3 * lt0.Level + h4 * lt1.Level;
            outLeft.Gradient = t;
            outLeft.Uv = new Vector2(0.0f, 0.0f);

            outRight = default;
            outRight.Pos = h1 * rcp0.Pos + h2 * rcp1.Pos + h3 * rt0.Pos + h4 * rt1.Pos;
            outRight.Masks = h1 * rcp0.Masks + h2 * rcp1.Masks + h3 * rt0.Masks + h4 * rt1.Masks;
            outRight.Level = h1 * rcp0.Level + h2 * rcp1.Level + h3 * rt0.Level + h4 * rt1.Level;
            outRight.Gradient = t;
            outRight.Uv = new Vector2(1.0f, 0.0f);

            outCenter = default;
            outCenter.Pos = (outLeft.Pos + outRight.Pos) / 2.0f;
            outCenter.Masks = (outLeft.Masks + outRight.Masks) / 2.0f;
            outCenter.Level = (outLeft.Level + outRight.Level) / 2.0f;
            outCenter.Gradient = t;
        }

        private static float DistanceToLine(Vector2 pt, Vector2 p1, Vector2 p2)
        {
            var s_Denom = (p2 - p1).Length();
            if (s_Denom == 0.0f)
                return 0.0f;

            var s_Divend = MathF.Abs((p2.X - p1.X) * (p1.Y - pt.Y) - (p1.X - pt.X) * (p2.Y - p1.Y));
            return s_Divend / s_Denom;
        }

        private static void FreezeThin(
            Settings p_Settings,
            List<ControlPoint> p_Points,
            List<ControlSpline> p_Splines,
            List<TesselatorVertex> p_OutVertices,
            List<TesselatorTriangle> p_OutTriangles,
            List<TesselatorSegment> p_OutSegments,
            List<TesselatorQuad>? p_OutQuads)
        {
            // Collect all thin spline edges.
            var s_ThinEdges = new List<ControlEdgeWithOwner>();
            foreach (var s_Spline in p_Splines)
            {
                if (s_Spline.Type != ControlSpline.SplineType.CtThin)
                    continue;
                foreach (var s_Edge in s_Spline.Edges)
                    s_ThinEdges.Add(new ControlEdgeWithOwner { Start = s_Edge.Start, End = s_Edge.End, Spline = s_Spline });
            }

            // Create silouettes from thin splines.
            var s_SilouetteEdges = new List<ThinSilouetteEdge>();
            foreach (var s_Edge in s_ThinEdges)
            {
                var p = new TesselatorVertex[4];

                GetSilouettePoints(p_Points, s_ThinEdges, s_Edge.Start, s_Edge.End, out p[0].Pos, out p[1].Pos);
                p[0].Level = p[1].Level = p_Points[s_Edge.Start].Level;
                p[0].Gradient = p[1].Gradient = 0.0f;

                GetSilouettePoints(p_Points, s_ThinEdges, s_Edge.End, s_Edge.Start, out p[3].Pos, out p[2].Pos);
                p[2].Level = p[3].Level = p_Points[s_Edge.End].Level;
                p[2].Gradient = p[3].Gradient = 0.0f;

                p[0].Uv = new Vector2(0.0f, 0.0f);
                p[2].Uv = new Vector2(0.0f, 0.0f);
                p[1].Uv = new Vector2(1.0f, 0.0f);
                p[3].Uv = new Vector2(1.0f, 0.0f);

                p[0].Masks = p_Points[s_Edge.Start].MasksLeft;
                p[2].Masks = p_Points[s_Edge.End].MasksLeft;
                p[1].Masks = p_Points[s_Edge.Start].MasksRight;
                p[3].Masks = p_Points[s_Edge.End].MasksRight;

                var s_Indices = new[]
                {
                    AddUnique(p_OutVertices, p[0]),
                    AddUnique(p_OutVertices, p[1]),
                    AddUnique(p_OutVertices, p[2]),
                    AddUnique(p_OutVertices, p[3]),
                };

                s_SilouetteEdges.Add(new ThinSilouetteEdge { Start = s_Indices[0], End = s_Indices[2], Spline = s_Edge.Spline });
                s_SilouetteEdges.Add(new ThinSilouetteEdge { Start = s_Indices[3], End = s_Indices[1], Spline = s_Edge.Spline });
            }

            // Join thin spline silouette edges.
            foreach (var i in s_SilouetteEdges)
            {
                foreach (var j in s_SilouetteEdges)
                {
                    if (i.Start == j.End)
                        i.Prev = j;
                    if (i.End == j.Start)
                        i.Next = j;
                }
            }

            // Calculate thin spline triangles.
            var s_TotalDistance = 0.0f;
            for (var s_EdgeIt = 0; s_EdgeIt < s_SilouetteEdges.Count;)
            {
                var s_Left = s_SilouetteEdges[s_EdgeIt++];
                var s_Right = s_SilouetteEdges[s_EdgeIt++];

                var s_ErrorTolerance = MathF.Min(s_Left.Spline.ErrorTolerance, s_Right.Spline.ErrorTolerance);

                var lcpp = p_OutVertices[s_Left.Prev != null ? s_Left.Prev.Start : s_Left.Start];
                var lcp0 = p_OutVertices[s_Left.Start];
                var lcp1 = p_OutVertices[s_Left.End];
                var lcpn = p_OutVertices[s_Left.Next != null ? s_Left.Next.End : s_Left.End];

                var rcpn = p_OutVertices[s_Right.Prev != null ? s_Right.Prev.Start : s_Right.Start];
                var rcp1 = p_OutVertices[s_Right.Start];
                var rcp0 = p_OutVertices[s_Right.End];
                var rcpp = p_OutVertices[s_Right.Next != null ? s_Right.Next.End : s_Right.End];

                var s_Stiffness = p_Settings.StiffnessThin;

                var lt0 = new TesselatorVertex
                {
                    Pos = s_Stiffness * (lcp1.Pos - lcpp.Pos),
                    Masks = s_Stiffness * (lcp1.Masks - lcpp.Masks),
                    Level = s_Stiffness * (lcp1.Level - lcpp.Level),
                };
                var lt1 = new TesselatorVertex
                {
                    Pos = s_Stiffness * (lcpn.Pos - lcp0.Pos),
                    Masks = s_Stiffness * (lcpn.Masks - lcp0.Masks),
                    Level = s_Stiffness * (lcpn.Level - lcp0.Level),
                };
                var rt0 = new TesselatorVertex
                {
                    Pos = s_Stiffness * (rcp1.Pos - rcpp.Pos),
                    Masks = s_Stiffness * (rcp1.Masks - rcpp.Masks),
                    Level = s_Stiffness * (rcp1.Level - rcpp.Level),
                };
                var rt1 = new TesselatorVertex
                {
                    Pos = s_Stiffness * (rcpn.Pos - rcp0.Pos),
                    Masks = s_Stiffness * (rcpn.Masks - rcp0.Masks),
                    Level = s_Stiffness * (rcpn.Level - rcp0.Level),
                };

                var s_EdgeLength = (lcp1.Pos + rcp1.Pos - lcp0.Pos - rcp0.Pos).Length() / 2.0f;

                var s_Tiles = s_EdgeLength * p_Settings.TilesPerLength;
                if (s_Tiles - (int)s_Tiles >= 0.5f)
                    s_Tiles = MathF.Ceiling(s_Tiles);
                else
                    s_Tiles = MathF.Floor(s_Tiles);
                if (s_Tiles <= 0)
                    s_Tiles = 1;

                var s_Tesselated = new List<TesselatorVertex>();

                for (float t = 0.0f, dT = 0.5f; t <= 1.0f;)
                {
                    CalculateUnmappedTesselatorVertices(t, lcp0, lcp1, rcp0, rcp1, lt0, lt1, rt0, rt1, out var lf0, out var cf0, out var rf0);
                    CalculateUnmappedTesselatorVertices(t + dT / 2.0f, lcp0, lcp1, rcp0, rcp1, lt0, lt1, rt0, rt1, out _, out var cf1, out _);
                    CalculateUnmappedTesselatorVertices(t + dT, lcp0, lcp1, rcp0, rcp1, lt0, lt1, rt0, rt1, out _, out var cf2, out _);

                    if (dT > p_Settings.MinStepDistance)
                    {
                        var s_ErrorDistance = DistanceToLine(cf1.Pos, cf0.Pos, cf2.Pos);
                        if (s_ErrorDistance > s_ErrorTolerance)
                        {
                            dT /= 2.0f;
                            continue;
                        }
                    }

                    switch (p_Settings.UvMapMethod)
                    {
                        case UvMapMethod.UmmTiled:
                            lf0.Uv = new Vector2(0.0f, -t * s_Tiles);
                            rf0.Uv = new Vector2(1.0f, -t * s_Tiles);
                            cf0.Uv = (lf0.Uv + rf0.Uv) / 2.0f;
                            break;

                        case UvMapMethod.UmmContinuous:
                            lf0.Uv = new Vector2(0.0f, -s_TotalDistance * p_Settings.TilesPerLength);
                            rf0.Uv = new Vector2(1.0f, -s_TotalDistance * p_Settings.TilesPerLength);
                            cf0.Uv = (lf0.Uv + rf0.Uv) / 2.0f;
                            break;
                    }

                    s_Tesselated.Add(lf0);
                    s_Tesselated.Add(cf0);
                    s_Tesselated.Add(rf0);

                    if (t >= 1.0f)
                        break;

                    t = MathF.Min(1.0f, t + dT);

                    dT = 0.5f;

                    s_TotalDistance += (cf2.Pos - cf0.Pos).Length();
                }

                var s_Segment = new TesselatorSegment
                {
                    Type = TesselatorType.WtThin,
                    Length = s_EdgeLength,
                    TriangleOffset = p_OutTriangles.Count,
                    TriangleCount = 0,
                };

                int[] s_TriangleIndices = { 0, 1, 3, 1, 4, 3, 1, 2, 4, 2, 5, 4 };
                int[] s_QuadIndices = { 0, 1, 4, 3, 1, 2, 5, 4 };

                for (var j = 0; j < s_Tesselated.Count - 3; j += 3)
                {
                    var s_OutIndices = new int[6];
                    for (var k = 0; k < 6; ++k)
                        s_OutIndices[k] = AddUnique(p_OutVertices, s_Tesselated[j + k]);

                    for (var k = 0; k < s_TriangleIndices.Length; k += 3)
                    {
                        p_OutTriangles.Add(new TesselatorTriangle
                        {
                            I0 = s_OutIndices[s_TriangleIndices[k]],
                            I1 = s_OutIndices[s_TriangleIndices[k + 1]],
                            I2 = s_OutIndices[s_TriangleIndices[k + 2]],
                            Segment = p_OutSegments.Count,
                        });
                    }

                    if (p_OutQuads != null)
                    {
                        for (var k = 0; k < s_QuadIndices.Length; k += 4)
                        {
                            p_OutQuads.Add(new TesselatorQuad
                            {
                                I0 = s_OutIndices[s_QuadIndices[k]],
                                I1 = s_OutIndices[s_QuadIndices[k + 1]],
                                I2 = s_OutIndices[s_QuadIndices[k + 2]],
                                I3 = s_OutIndices[s_QuadIndices[k + 3]],
                                Segment = p_OutSegments.Count,
                            });
                        }
                    }
                }

                s_Segment.TriangleCount = p_OutTriangles.Count - s_Segment.TriangleOffset;
                p_OutSegments.Add(s_Segment);
            }
        }

        // Frostbite's 2d perpendicular, as the editor also computes it: (y, -x).
        private static Vector2 Perpendicular(Vector2 v) => new(v.Y, -v.X);

        private static Vector2 Normal(Vector2 v) => v / v.Length();

        private static void GetConnectedControlPoints(List<ControlEdgeWithOwner> p_Edges, int p_Index, List<int> p_OutPoints)
        {
            foreach (var s_Edge in p_Edges)
            {
                if (s_Edge.Start == p_Index)
                    p_OutPoints.Add(s_Edge.End);
                if (s_Edge.End == p_Index)
                    p_OutPoints.Add(s_Edge.Start);
            }
        }

        private static bool GetSilouettePoints(List<ControlPoint> p_Points, List<ControlEdgeWithOwner> p_Edges, int p_Start, int p_End, out Vector2 p_OutP1, out Vector2 p_OutP2)
        {
            var s_Peers = new List<int>();
            GetConnectedControlPoints(p_Edges, p_Start, s_Peers);

            var O = p_Points[p_Start];
            var E = p_Points[p_End];

            if (s_Peers.Count == 1)
            {
                var a = p_Points[s_Peers[0]].Pos;

                var Oa = -Normal(a - O.Pos);
                var p = Perpendicular(Oa);

                p_OutP1 = O.Pos + p * O.Left;
                p_OutP2 = O.Pos + p * O.Right;
            }
            else if (s_Peers.Count == 2)
            {
                var a = p_Points[s_Peers[0]].Pos;
                var b = p_Points[s_Peers[1]].Pos;

                var Oa = -Normal(a - O.Pos);
                var Ob = Normal(b - O.Pos);

                var p = Normal(Perpendicular(Oa) + Perpendicular(Ob));
                p_OutP1 = O.Pos + p * O.Left;
                p_OutP2 = O.Pos + p * O.Right;
            }
            else // > 2
            {
                // Sort radially: descending angle around the start point.
                double RefAngle(int p_Index)
                {
                    var s_Dir = Normal(p_Points[p_Index].Pos - O.Pos);
                    return RimeLib.Math.StableMath.Atan2(s_Dir.Y, s_Dir.X) + System.Math.PI;
                }
                s_Peers.Sort((a, b) => RefAngle(b).CompareTo(RefAngle(a)));

                var ii = s_Peers.IndexOf(p_End);
                if (ii < 0) ii = s_Peers.Count;
                var pp = ii > 0 ? ii - 1 : s_Peers.Count - 1;
                var nn = ii < s_Peers.Count - 1 ? ii + 1 : 0;

                Vector2 v1, v2;
                {
                    var a = p_Points[s_Peers[nn]].Pos;
                    var b = p_Points[p_End].Pos;

                    var Oa = -Perpendicular(Normal(a - O.Pos));
                    var Ob = Perpendicular(Normal(b - O.Pos));

                    var p = Normal(Oa + Ob);
                    v1 = p * O.Left;
                }
                {
                    var a = p_Points[s_Peers[pp]].Pos;
                    var b = p_Points[p_End].Pos;

                    var Oa = -Perpendicular(Normal(a - O.Pos));
                    var Ob = Perpendicular(Normal(b - O.Pos));

                    var p = Normal(Oa + Ob);
                    v2 = p * O.Right;
                }

                p_OutP1 = O.Pos + v1;
                p_OutP2 = O.Pos + v2;
            }

            if (Vector2.Dot(Perpendicular(E.Pos - O.Pos), p_OutP1 - O.Pos) < 0)
                (p_OutP1, p_OutP2) = (p_OutP2, p_OutP1);

            return s_Peers.Count == 1;
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Plane mesh splitting specialised for DecalTessellator.DecalVertex
    // ---------------------------------------------------------------------------------------------

    internal readonly struct Plane
    {
        public readonly Vector3 Normal;
        public readonly float D;

        public Plane(Vector3 p_Normal, Vector3 p_Point)
        {
            Normal = p_Normal;
            D = -Vector3.Dot(p_Normal, p_Point);
        }

        public float Distance(Vector3 p_Point) => Vector3.Dot(Normal, p_Point) + D;
    }

    internal static class DecalMeshSplitter
    {
        // Fuzzy epsilon used by the engine for plane side tests.
        public const float FuzzyEpsilon = 0.000001f;

        private enum PointSideness { Front, Back, InPlane }

        private static Vector3 GetPosition(in DecalTessellator.DecalVertex v) => new(v.Pos.X, 0.0f, v.Pos.Y);

        private static void SetPosition(ref DecalTessellator.DecalVertex v, Vector3 p)
        {
            v.Pos.X = p.X;
            v.Pos.Y = p.Z;
        }

        private static void InterpolateVertex(ref DecalTessellator.DecalVertex split, in DecalTessellator.DecalVertex v0, in DecalTessellator.DecalVertex v1, in DecalTessellator.DecalVertex v2, float s, float t)
        {
            split.TexCoord = v0.TexCoord * (1.0f - s - t) + v1.TexCoord * s + v2.TexCoord * t;
            split.Elevation = v0.Elevation * (1.0f - s - t) + v1.Elevation * s + v2.Elevation * t;

            var m0 = v0.UserMasksFloat();
            var m1 = v1.UserMasksFloat();
            var m2 = v2.UserMasksFloat();
            split.SetUserMasks(m0 * (1.0f - s - t) + m1 * s + m2 * t);
        }

        public static void SplitFaces(
            Plane[] p_Planes,
            List<DecalTessellator.DecalVertex> p_Vertices, int p_Begin, int p_End,
            List<DecalTessellator.DecalVertex> p_OutVertices,
            int p_VerticesPerFace, bool p_KeepCulledPoints, float p_PlaneSpacing, bool p_AlternatingDiagonals)
        {
            var s_InPoints = new Vector3[p_VerticesPerFace];

            for (var s_Face = p_Begin; s_Face != p_End; s_Face += p_VerticesPerFace)
            {
                for (var i = 0; i < p_VerticesPerFace; i++)
                    s_InPoints[i] = GetPosition(p_Vertices[s_Face + i]);

                SplitPolygonMultiplePlanes(p_Planes, s_InPoints, out var s_OutPoints, out var s_OutVertexCount, p_KeepCulledPoints);

                var s_OutTriangles = new List<Vector3>();
                TriangulateFace(s_OutPoints, s_OutVertexCount, s_OutTriangles, p_PlaneSpacing, p_AlternatingDiagonals);

                foreach (var s_Point in s_OutTriangles)
                {
                    var s_Split = new DecalTessellator.DecalVertex();
                    SetPosition(ref s_Split, s_Point);

                    if (GetBarycentricCoordinates(s_Point, s_InPoints[0], s_InPoints[1], s_InPoints[2], out var s, out var t))
                    {
                        InterpolateVertex(ref s_Split, p_Vertices[s_Face], p_Vertices[s_Face + 1], p_Vertices[s_Face + 2], s, t);
                    }
                    else if (p_VerticesPerFace == 4 && GetBarycentricCoordinates(s_Point, s_InPoints[0], s_InPoints[2], s_InPoints[3], out s, out t))
                    {
                        InterpolateVertex(ref s_Split, p_Vertices[s_Face], p_Vertices[s_Face + 2], p_Vertices[s_Face + 3], s, t);
                    }
                    else
                    {
                        // Degenerate (zero-area) face: hard-coded center.
                        InterpolateVertex(ref s_Split, p_Vertices[s_Face], p_Vertices[s_Face + 1], p_Vertices[s_Face + 2], 1 / 3.0f, 1 / 3.0f);
                    }

                    p_OutVertices.Add(s_Split);
                }
            }
        }

        private static PointSideness GetPointSideness(in Plane p_Plane, Vector3 p_Point, out float p_Dist)
        {
            p_Dist = p_Plane.Distance(p_Point);

            if (p_Dist > FuzzyEpsilon)
                return PointSideness.Front;
            if (p_Dist < -FuzzyEpsilon)
                return PointSideness.Back;
            return PointSideness.InPlane;
        }

        private static void SplitPolygonSinglePlane(in Plane p_Plane, List<Vector3> p_InPoints, List<Vector3> p_GoodPoints, List<Vector3> p_CullPoints)
        {
            var s_Count = p_InPoints.Count;
            var s_Sideness = new PointSideness[s_Count];
            var s_Distance = new float[s_Count];

            for (var i = 0; i < s_Count; ++i)
                s_Sideness[i] = GetPointSideness(p_Plane, p_InPoints[i], out s_Distance[i]);

            for (var s_Edge = 0; s_Edge < s_Count; ++s_Edge)
            {
                var p0 = s_Edge;
                var p1 = (s_Edge + 1) % s_Count;

                if (s_Sideness[p0] == PointSideness.Front || s_Sideness[p0] == PointSideness.InPlane)
                    p_GoodPoints.Add(p_InPoints[p0]);

                if (s_Sideness[p0] == PointSideness.Back || s_Sideness[p0] == PointSideness.InPlane)
                    p_CullPoints.Add(p_InPoints[p0]);

                if (s_Sideness[p0] != s_Sideness[p1] && s_Sideness[p0] != PointSideness.InPlane && s_Sideness[p1] != PointSideness.InPlane)
                {
                    var s_SplitPos = p_InPoints[p0] + (p_InPoints[p1] - p_InPoints[p0]) * s_Distance[p0] / (s_Distance[p0] - s_Distance[p1]);
                    p_GoodPoints.Add(s_SplitPos);
                    p_CullPoints.Add(s_SplitPos);
                }
            }

            if (p_GoodPoints.Count < 3) p_GoodPoints.Clear();
            if (p_CullPoints.Count < 3) p_CullPoints.Clear();
        }

        private static void SplitPolygonMultiplePlanes(Plane[] p_Planes, Vector3[] p_InPoints, out List<Vector3> p_OutPoints, out List<int> p_OutVertexCount, bool p_KeepCulledPoints)
        {
            var s_InPoints = new List<Vector3>(p_InPoints);
            var s_VertexCount = new List<int> { p_InPoints.Length };

            foreach (var s_Plane in p_Planes)
            {
                var s_OutPoints = new List<Vector3>();
                var s_OutVertexCount = new List<int>();
                var s_TotalVertices = 0;

                foreach (var s_FaceCount in s_VertexCount)
                {
                    var s_Face = s_InPoints.GetRange(s_TotalVertices, s_FaceCount);
                    s_TotalVertices += s_FaceCount;

                    var s_Good = new List<Vector3>();
                    var s_Cull = new List<Vector3>();
                    SplitPolygonSinglePlane(s_Plane, s_Face, s_Good, s_Cull);

                    if (s_Good.Count > 0)
                    {
                        s_OutPoints.AddRange(s_Good);
                        s_OutVertexCount.Add(s_Good.Count);
                    }

                    if (s_Cull.Count > 0 && p_KeepCulledPoints)
                    {
                        s_OutPoints.AddRange(s_Cull);
                        s_OutVertexCount.Add(s_Cull.Count);
                    }
                }

                s_InPoints = s_OutPoints;
                s_VertexCount = s_OutVertexCount;
            }

            p_OutPoints = s_InPoints;
            p_OutVertexCount = s_VertexCount;
        }

        private static void TriangulateFace(List<Vector3> p_InPoints, List<int> p_InVertexCount, List<Vector3> p_OutPoints, float p_PlaneSpacing, bool p_AlternatingDiagonals)
        {
            var s_TotalVertices = 0;
            foreach (var s_Count in p_InVertexCount)
            {
                for (var v = 0; v < s_Count - 2; v++)
                {
                    // Flip diagonals to match Frostbite terrain tessellation
                    var s_FlipDiagonal = true;
                    if (p_AlternatingDiagonals)
                    {
                        var s_Min = new Vector2(1e10f, 1e10f);
                        for (var i = 0; i < s_Count; i++)
                            s_Min = Vector2.Min(s_Min, new Vector2(p_InPoints[s_TotalVertices + i].X, p_InPoints[s_TotalVertices + i].Z));
                        if ((((int)(s_Min.X / p_PlaneSpacing) + (int)(s_Min.Y / p_PlaneSpacing)) & 0x01) != 0)
                            s_FlipDiagonal = !s_FlipDiagonal;
                    }

                    if (s_FlipDiagonal)
                    {
                        p_OutPoints.Add(p_InPoints[s_TotalVertices + s_Count - 1]);
                        p_OutPoints.Add(p_InPoints[s_TotalVertices + v]);
                        p_OutPoints.Add(p_InPoints[s_TotalVertices + v + 1]);
                    }
                    else
                    {
                        p_OutPoints.Add(p_InPoints[s_TotalVertices]);
                        p_OutPoints.Add(p_InPoints[s_TotalVertices + v + 1]);
                        p_OutPoints.Add(p_InPoints[s_TotalVertices + v + 2]);
                    }
                }
                s_TotalVertices += s_Count;
            }
        }

        private static bool GetBarycentricCoordinates(Vector3 p, Vector3 p0, Vector3 p1, Vector3 p2, out float s, out float t)
        {
            const float c_BarycentricEpsilon = 0.001f;
            s = 0.0f;
            t = 0.0f;

            var n = Vector3.Cross(p1 - p2, p0 - p1);
            var s_Length = n.Length();
            if (s_Length > FuzzyEpsilon)
            {
                n *= 1 / s_Length;
                var s_Orig = p - n;
                var e1 = p1 - p0;
                var e2 = p2 - p0;
                var s_PVec = Vector3.Cross(n, e2);
                var s_Det = Vector3.Dot(e1, s_PVec);
                var s_TVec = s_Orig - p0;
                var s_InvDet = 1.0f / s_Det;
                var s_QVec = Vector3.Cross(s_TVec, e1);

                s = Vector3.Dot(s_TVec, s_PVec) * s_InvDet;
                t = Vector3.Dot(n, s_QVec) * s_InvDet;

                if (s >= -c_BarycentricEpsilon && t >= -c_BarycentricEpsilon && s + t <= 1.0f + c_BarycentricEpsilon)
                    return true;
            }

            return false;
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Terrain decal tessellation plus the pieces that drive the decal build
    // ---------------------------------------------------------------------------------------------

    internal static class DecalTessellator
    {
        public const int Bucket2d = 0;
        public const int Bucket3d = 1;

        /// <summary>Reserved value used to tag elevations that have not been ground clamped yet.</summary>
        public const float GroundClampMarker = -12345.0f;

        // Shader slot order as the engine numbers them.
        public const int ShaderType2d = 0;
        public const int ShaderType2dMeshScatteringMask = 1;
        public const int ShaderType2dSingleLayerMask = 2;
        public const int ShaderType3d = 3;
        public const int ShaderType3dZOnly = 4;
        public const int ShaderTypeWater = 5;
        public const int ShaderType2dDisplacement = 6;
        public const int ShaderTypeCount = 7;

        public struct DecalVertex
        {
            public Vector2 Pos;
            public Vector2 TexCoord;
            public Half M0, M1, M2, M3;
            public float Elevation;
            public float TessellationTriangleSize;

            public Vector4 UserMasksFloat() => new((float)M0, (float)M1, (float)M2, (float)M3);

            public void SetUserMasks(Vector4 p_Masks)
            {
                M0 = (Half)p_Masks.X;
                M1 = (Half)p_Masks.Y;
                M2 = (Half)p_Masks.Z;
                M3 = (Half)p_Masks.W;
            }
        }

        public sealed class RawDecalGeometry
        {
            public List<DecalVertex> TriVertices = new();
            public List<DecalVertex> QuadVertices = new();
        }

        public sealed class DecalMaterial
        {
            public uint DrawOrderIndex;
            public string[] ShaderNames = Enumerable.Repeat("", ShaderTypeCount).ToArray();
            public bool TangentSpaceEnable;
            public bool SplitToMatchHeightfield;
            public bool StickToTerrain;
        }

        /// <summary>Material ordering as the engine sorts it (no per-decal identifier: geometries are merged).</summary>
        public sealed class DecalMaterialComparer : IComparer<DecalMaterial>
        {
            public static readonly DecalMaterialComparer Instance = new();

            public int Compare(DecalMaterial? a, DecalMaterial? b)
            {
                if (ReferenceEquals(a, b)) return 0;
                if (a == null) return -1;
                if (b == null) return 1;

                if (a.DrawOrderIndex != b.DrawOrderIndex) return a.DrawOrderIndex < b.DrawOrderIndex ? -1 : 1;
                if (a.TangentSpaceEnable != b.TangentSpaceEnable) return a.TangentSpaceEnable ? 1 : -1;
                if (a.SplitToMatchHeightfield != b.SplitToMatchHeightfield) return a.SplitToMatchHeightfield ? 1 : -1;
                if (a.StickToTerrain != b.StickToTerrain) return a.StickToTerrain ? 1 : -1;
                for (var i = 0; i < ShaderTypeCount; ++i)
                {
                    var s_Compare = string.CompareOrdinal(a.ShaderNames[i], b.ShaderNames[i]);
                    if (s_Compare != 0) return s_Compare < 0 ? -1 : 1;
                }
                return 0;
            }
        }

        public sealed class DecalGeometry
        {
            public Vector3 TightMin, TightMax;
            public Vector3 AlignedMin, AlignedMax;
            public List<DecalVertex> Vertices = new();
            public List<uint> Indices = new();
            public bool IsClampedToGround;
        }

        public sealed class Heightfield
        {
            public float MinX, MinZ, MaxX, MaxZ; // world area covered
            public bool HasData;
            public Func<float, float, float> HeightAt = null!;
            public List<int> ChildIndices = new();
        }

        private struct Box2
        {
            public Vector2 Min, Max;

            public static Box2 BeginExpand() => new() { Min = new Vector2(float.MaxValue), Max = new Vector2(-float.MaxValue) };

            public void Expand(Vector2 p)
            {
                Min = Vector2.Min(Min, p);
                Max = Vector2.Max(Max, p);
            }
        }

        // Two 2d boxes overlap: strict overlap of the interiors.
        private static bool InnerOverlap(float aMinX, float aMinZ, float aMaxX, float aMaxZ, in Box2 b) =>
            aMinX < b.Max.X && b.Min.X < aMaxX && aMinZ < b.Max.Y && b.Min.Y < aMaxZ;

        /// <summary>
        /// Flattens a quadtree of the terrain extent into a list of heightfields: node 0 is the
        /// root, children listed after their parent, leaves no wider than the tile size.
        /// </summary>
        public static List<Heightfield> FlattenHeightfield(float p_MinX, float p_MinZ, float p_MaxX, float p_MaxZ, float p_TileSize, Func<float, float, float> p_HeightAt)
        {
            var s_Out = new List<Heightfield>();

            void Recurse(float minX, float minZ, float maxX, float maxZ, int parent)
            {
                var s_Index = s_Out.Count;
                var s_Node = new Heightfield { MinX = minX, MinZ = minZ, MaxX = maxX, MaxZ = maxZ, HasData = true, HeightAt = p_HeightAt };
                if (parent != -1)
                    s_Out[parent].ChildIndices.Add(s_Index);
                s_Out.Add(s_Node);

                var s_Side = MathF.Max(maxX - minX, maxZ - minZ);
                if (s_Side > p_TileSize * 1.0001f)
                {
                    var midX = (minX + maxX) * 0.5f;
                    var midZ = (minZ + maxZ) * 0.5f;
                    Recurse(minX, minZ, midX, midZ, s_Index);
                    Recurse(midX, minZ, maxX, midZ, s_Index);
                    Recurse(minX, midZ, midX, maxZ, s_Index);
                    Recurse(midX, midZ, maxX, maxZ, s_Index);
                }
            }

            Recurse(p_MinX, p_MinZ, p_MaxX, p_MaxZ, -1);
            return s_Out;
        }

        /// <summary>Tessellates one road (RoadData) into raw decal geometry, grouped by material.</summary>
        public static void GatherRoadGeometry(RoadInput p_Road, SortedDictionary<DecalMaterial, RawDecalGeometry> p_OutGeometryPerMaterial)
        {
            var s_ShaderNames = Enumerable.Repeat("", ShaderTypeCount).ToArray();
            var s_TessTriSize = p_Road.TessellationTriangleSize;
            var s_PointCount = p_Road.Points.Count;

            if (s_PointCount < 2 || (string.IsNullOrEmpty(p_Road.Shader3d) && string.IsNullOrEmpty(p_Road.Shader2d)))
                return;

            s_ShaderNames[ShaderType3d] = p_Road.Shader3d ?? "";
            s_ShaderNames[ShaderType3dZOnly] = p_Road.Shader3dZOnly ?? "";
            s_ShaderNames[ShaderType2d] = p_Road.Shader2d ?? "";
            s_ShaderNames[ShaderType2dMeshScatteringMask] = p_Road.Shader2dMeshScatteringMask ?? "";
            const ControlSpline.SplineType c_SplineType = ControlSpline.SplineType.CtThin;
            var s_StickToTerrain = p_Road.StickToTerrain;
            var s_TangentSpaceEnable = p_Road.TangentSpaceEnable;
            // BF4's VisualVectorShapeData has no SplitToMatchHeightfield: geometry is split to the leaves.
            const bool c_SplitToMatchHeightfield = true;
            var s_IsClosed = p_Road.IsClosed;

            // The editor does not always fill the ribbon points to the expected length when values are default.
            var s_RibbonPoints = new List<RoadRibbonPoint>(p_Road.RibbonPoints);
            while (s_RibbonPoints.Count < s_PointCount)
                s_RibbonPoints.Add(new RoadRibbonPoint());

            // Textures of 1:1 aspect ratio always tile reasonably.
            var s_Width = 0.0f;
            foreach (var s_RibbonPoint in s_RibbonPoints)
                s_Width += s_RibbonPoint.Left - s_RibbonPoint.Right;
            var s_UvTilesPerLength = 1 / (s_Width / s_PointCount);
            s_UvTilesPerLength /= p_Road.UvTileFactor;

            var s_ControlPoints = new List<ControlPoint>();
            var s_ControlSpline = new List<ControlSpline> { new() };
            ConvertToSplineTessellatorInput(p_Road.Points, s_RibbonPoints, s_ControlPoints, s_ControlSpline[0], c_SplineType, p_Road.ErrorTolerance, s_StickToTerrain, s_IsClosed);

            var s_Settings = new SplineTesselator.Settings
            {
                TilesPerLength = s_UvTilesPerLength,
                StiffnessThin = p_Road.Tension,
                StiffnessFill = p_Road.Tension,
                UvMapMethod = SplineTesselator.UvMapMethod.UmmContinuous,
            };

            var s_Vertices = new List<TesselatorVertex>();
            var s_Triangles = new List<TesselatorTriangle>();
            var s_Segments = new List<TesselatorSegment>();
            var s_Quads = new List<TesselatorQuad>();
            SplineTesselator.Freeze(s_Settings, s_ControlPoints, s_ControlSpline, s_Vertices, s_Triangles, s_Segments, s_Quads);
            if (s_Quads.Count == 0)
                throw new InvalidOperationException("TerrainDecalBuilder: a thin spline produced no quads.");

            var s_Material = new DecalMaterial
            {
                DrawOrderIndex = p_Road.DrawOrderIndex,
                ShaderNames = s_ShaderNames,
                TangentSpaceEnable = s_TangentSpaceEnable,
                SplitToMatchHeightfield = c_SplitToMatchHeightfield,
                StickToTerrain = s_StickToTerrain,
            };
            if (!p_OutGeometryPerMaterial.TryGetValue(s_Material, out var s_Geometry))
            {
                s_Geometry = new RawDecalGeometry();
                p_OutGeometryPerMaterial.Add(s_Material, s_Geometry);
            }

            for (var s_QuadIt = 0; s_QuadIt < s_Quads.Count; s_QuadIt += 2)
            {
                var wv = new[]
                {
                    s_Vertices[s_Quads[s_QuadIt + 1][1]],
                    s_Vertices[s_Quads[s_QuadIt + 1][2]],
                    s_Vertices[s_Quads[s_QuadIt + 0][3]],
                    s_Vertices[s_Quads[s_QuadIt + 0][0]],
                };

                for (var i = 0; i < 4; i++)
                {
                    var v = new DecalVertex
                    {
                        Pos = wv[i].Pos,
                        Elevation = wv[i].Level,
                        TexCoord = wv[i].Uv,
                        TessellationTriangleSize = s_TessTriSize,
                    };
                    v.SetUserMasks(wv[i].Masks);
                    s_Geometry.QuadVertices.Add(v);
                }
            }
        }

        private static void ConvertToSplineTessellatorInput(
            List<Vector3> p_Points, List<RoadRibbonPoint> p_RibbonPoints,
            List<ControlPoint> p_OutControlPoints, ControlSpline p_OutControlSpline,
            ControlSpline.SplineType p_Type, float p_ErrorTolerance, bool p_GroundClamp, bool p_Close)
        {
            for (var i = 0; i < p_Points.Count; ++i)
            {
                var s_Point = p_Points[i];
                var s_Ribbon = p_RibbonPoints[i];
                p_OutControlPoints.Add(new ControlPoint
                {
                    Pos = new Vector2(s_Point.X, s_Point.Z),
                    Left = s_Ribbon.Left,
                    Right = s_Ribbon.Right,
                    Masks = new Vector4(1.0f, 1.0f, 1.0f, 1.0f),
                    MasksLeft = s_Ribbon.UserMaskLeft,
                    MasksRight = s_Ribbon.UserMaskRight,
                    Level = p_GroundClamp ? GroundClampMarker : s_Point.Y,
                });
            }

            if (p_OutControlPoints.Count < 2)
                throw new InvalidOperationException("Terrain spline has only a single control point, at least 2 are required.");

            p_OutControlSpline.Type = p_Type;
            p_OutControlSpline.ErrorTolerance = p_ErrorTolerance;
            p_OutControlSpline.Inner = null;

            for (var i = 0; i < p_OutControlPoints.Count - 1; ++i)
                p_OutControlSpline.Edges.Add(new ControlEdge { Start = i, End = i + 1 });

            if (p_Close)
                p_OutControlSpline.Edges.Add(new ControlEdge { Start = p_OutControlPoints.Count - 1, End = 0 });
        }

        private static Box2 BoxFace(List<DecalVertex> p_Vertices, int p_Begin, int p_Count)
        {
            var s_Box = Box2.BeginExpand();
            for (var i = 0; i < p_Count; i++)
                s_Box.Expand(p_Vertices[p_Begin + i].Pos);
            return s_Box;
        }

        /// <summary>Keeps the triangles and quads whose bounds overlap the heightfield's coverage.</summary>
        private static RawDecalGeometry CullDecals(Heightfield p_Coverage, RawDecalGeometry p_Geometry)
        {
            var s_Out = new RawDecalGeometry();

            for (var i = 0; i < p_Geometry.TriVertices.Count; i += 3)
            {
                if (!InnerOverlap(p_Coverage.MinX, p_Coverage.MinZ, p_Coverage.MaxX, p_Coverage.MaxZ, BoxFace(p_Geometry.TriVertices, i, 3)))
                    continue;
                s_Out.TriVertices.AddRange(p_Geometry.TriVertices.GetRange(i, 3));
            }

            for (var i = 0; i < p_Geometry.QuadVertices.Count; i += 4)
            {
                if (!InnerOverlap(p_Coverage.MinX, p_Coverage.MinZ, p_Coverage.MaxX, p_Coverage.MaxZ, BoxFace(p_Geometry.QuadVertices, i, 4)))
                    continue;
                s_Out.QuadVertices.AddRange(p_Geometry.QuadVertices.GetRange(i, 4));
            }

            return s_Out;
        }

        // The 2d box's four sides as planes, facing inwards (the kept side).
        private static Plane[] BuildPlanes(float minX, float minZ, float maxX, float maxZ) => new[]
        {
            new Plane(new Vector3(1.0f, 0.0f, 0.0f), new Vector3(minX, 0.0f, 0.0f)),
            new Plane(new Vector3(-1.0f, 0.0f, 0.0f), new Vector3(maxX, 0.0f, 0.0f)),
            new Plane(new Vector3(0.0f, 0.0f, 1.0f), new Vector3(0.0f, 0.0f, minZ)),
            new Plane(new Vector3(0.0f, 0.0f, -1.0f), new Vector3(0.0f, 0.0f, maxZ)),
        };

        /// <summary>Splits geometry to the heightfield's cells (subdivision count squared) and triangulates it.</summary>
        private static void TessellateDecalGeometry(RawDecalGeometry p_In, List<DecalGeometry> p_Out, Heightfield p_Coverage, bool p_UsePerFaceTriangleSize, uint p_PatchSubdivisionCount)
        {
            var s_Splits = new List<(float MinX, float MinZ, float MaxX, float MaxZ)>();
            var s_SplitCount = p_PatchSubdivisionCount;
            var s_XSize = (p_Coverage.MaxX - p_Coverage.MinX) / s_SplitCount;
            var s_ZSize = (p_Coverage.MaxZ - p_Coverage.MinZ) / s_SplitCount;
            for (var x = 0u; x < s_SplitCount; x++)
            {
                for (var z = 0u; z < s_SplitCount; z++)
                {
                    var s_MinX = p_Coverage.MinX + x * s_XSize;
                    var s_MinZ = p_Coverage.MinZ + z * s_ZSize;
                    s_Splits.Add((s_MinX, s_MinZ, s_MinX + s_XSize, s_MinZ + s_ZSize));
                }
            }

            foreach (var s_Split in s_Splits)
            {
                var s_Vertices = new List<DecalVertex>();

                for (var i = 0; i < p_In.TriVertices.Count; i += 3)
                {
                    if (!InnerOverlap(s_Split.MinX, s_Split.MinZ, s_Split.MaxX, s_Split.MaxZ, BoxFace(p_In.TriVertices, i, 3)))
                        continue;
                    s_Vertices.AddRange(p_In.TriVertices.GetRange(i, 3));
                }

                for (var i = 0; i < p_In.QuadVertices.Count; i += 4)
                {
                    if (!InnerOverlap(s_Split.MinX, s_Split.MinZ, s_Split.MaxX, s_Split.MaxZ, BoxFace(p_In.QuadVertices, i, 4)))
                        continue;
                    TriangulateDecalQuads(p_In.QuadVertices, i, i + 4, s_Vertices, p_UsePerFaceTriangleSize);
                }

                if (s_Vertices.Count == 0)
                    continue;

                var s_Planes = BuildPlanes(s_Split.MinX, s_Split.MinZ, s_Split.MaxX, s_Split.MaxZ);

                var s_Final = new DecalGeometry();
                DecalMeshSplitter.SplitFaces(s_Planes, s_Vertices, 0, s_Vertices.Count, s_Final.Vertices, 3, false, 1.0f, false);

                if (s_Final.Vertices.Count == 0)
                    continue;

                var s_Coverage = Box2.BeginExpand();
                var s_HeightMin = 1e20f;
                var s_HeightMax = -1e20f;
                foreach (var v in s_Final.Vertices)
                {
                    s_Coverage.Expand(v.Pos);
                    if (v.Elevation > GroundClampMarker + 10.0f)
                    {
                        s_HeightMin = MathF.Min(s_HeightMin, v.Elevation);
                        s_HeightMax = MathF.Max(s_HeightMax, v.Elevation);
                    }
                }

                s_Final.TightMin = new Vector3(s_Coverage.Min.X, s_HeightMin, s_Coverage.Min.Y);
                s_Final.TightMax = new Vector3(s_Coverage.Max.X, s_HeightMax, s_Coverage.Max.Y);
                s_Final.AlignedMin = new Vector3(s_Split.MinX, s_HeightMin, s_Split.MinZ);
                s_Final.AlignedMax = new Vector3(s_Split.MaxX, s_HeightMax, s_Split.MaxZ);

                for (var i = 0u; i < s_Final.Vertices.Count; ++i)
                    s_Final.Indices.Add(i);

                p_Out.Add(s_Final);
            }
        }

        /// <summary>Triangulates decal quads into triangles.</summary>
        private static void TriangulateDecalQuads(List<DecalVertex> p_Quads, int p_Begin, int p_End, List<DecalVertex> p_OutTriangles, bool p_UsePerFaceTriangleSize)
        {
            if (!p_UsePerFaceTriangleSize)
            {
                for (var q = p_Begin; q != p_End; q += 4)
                {
                    p_OutTriangles.Add(p_Quads[q]);
                    p_OutTriangles.Add(p_Quads[q + 1]);
                    p_OutTriangles.Add(p_Quads[q + 2]);
                    p_OutTriangles.Add(p_Quads[q + 2]);
                    p_OutTriangles.Add(p_Quads[q + 3]);
                    p_OutTriangles.Add(p_Quads[q + 0]);
                }
                return;
            }

            var s_Planes = new List<Plane>();
            for (var q = p_Begin; q != p_End; q += 4)
            {
                var s_MinX = float.MaxValue; var s_MinZ = float.MaxValue;
                var s_MaxX = -float.MaxValue; var s_MaxZ = -float.MaxValue;
                var s_TriangleSize = 4.0f;
                for (var v = q; v != q + 4; ++v)
                {
                    s_MinX = MathF.Min(s_MinX, p_Quads[v].Pos.X);
                    s_MinZ = MathF.Min(s_MinZ, p_Quads[v].Pos.Y);
                    s_MaxX = MathF.Max(s_MaxX, p_Quads[v].Pos.X);
                    s_MaxZ = MathF.Max(s_MaxZ, p_Quads[v].Pos.Y);
                    s_TriangleSize = p_Quads[v].TessellationTriangleSize;
                }

                s_TriangleSize = MathF.Max(s_TriangleSize, 0.0625f); // sanity check

                // Horizontal and vertical split planes aligned with the tessellation grid.
                s_Planes.Clear();
                var minx = MathF.Ceiling(s_MinX / s_TriangleSize) * s_TriangleSize;
                var minz = MathF.Ceiling(s_MinZ / s_TriangleSize) * s_TriangleSize;
                var maxx = MathF.Floor(s_MaxX / s_TriangleSize) * s_TriangleSize;
                var maxz = MathF.Floor(s_MaxZ / s_TriangleSize) * s_TriangleSize;
                for (var z = minz; z <= maxz; z += s_TriangleSize)
                    s_Planes.Add(new Plane(new Vector3(0.0f, 0.0f, 1.0f), new Vector3(0.0f, 0.0f, z)));
                for (var x = minx; x <= maxx; x += s_TriangleSize)
                    s_Planes.Add(new Plane(new Vector3(1.0f, 0.0f, 0.0f), new Vector3(x, 0.0f, 0.0f)));

                DecalMeshSplitter.SplitFaces(s_Planes.ToArray(), p_Quads, q, q + 4, p_OutTriangles, 4, true, s_TriangleSize, false);
            }
        }

        /// <summary>Welds duplicate vertices so each is indexed once.</summary>
        private static void WeldDecalVertices(DecalGeometry p_Geometry)
        {
            // "Merge" duplicated vertices by only indexing one of the duplicates.
            var s_IndexHashMap = new Dictionary<ulong, uint>();
            for (var i = 0; i < p_Geometry.Indices.Count; ++i)
            {
                var s_Index = p_Geometry.Indices[i];
                var s_Vertex = p_Geometry.Vertices[(int)s_Index];
                var a = 8192.0f + s_Vertex.Pos.X * 1000.0f;
                var b = 8192.0f + s_Vertex.Pos.Y * 1000.0f;
                if (s_Vertex.Elevation > GroundClampMarker + 10.0f)
                    b += s_Vertex.Elevation * 1000;
                var s_Key = (ulong)BitConverter.SingleToUInt32Bits(a) | ((ulong)BitConverter.SingleToUInt32Bits(b) << 32);

                if (!s_IndexHashMap.TryGetValue(s_Key, out var s_Existing))
                {
                    s_IndexHashMap[s_Key] = s_Index;
                    continue;
                }

                // Only re-index an old vertex if it has the same tex coords and masks.
                var v0 = p_Geometry.Vertices[(int)s_Index];
                var v1 = p_Geometry.Vertices[(int)s_Existing];
                if (MathF.Abs(v0.TexCoord.X - v1.TexCoord.X) > 0.001f || MathF.Abs(v0.TexCoord.Y - v1.TexCoord.Y) > 0.001f)
                    continue;
                var m0 = v0.UserMasksFloat();
                var m1 = v1.UserMasksFloat();
                if (MathF.Abs(m0.X - m1.X) > 0.001f ||
                    MathF.Abs(m0.Y - m1.Y) > 0.001f ||
                    MathF.Abs(m0.Z - m1.Z) > 0.001f ||
                    MathF.Abs(m0.W - m1.W) > 0.001f)
                    continue;

                p_Geometry.Indices[i] = s_Existing;
            }

            // Remove unused vertices: map each used vertex (in vertex order) to its index slots.
            var s_IndexMap = new SortedDictionary<uint, List<int>>();
            for (var i = 0; i < p_Geometry.Indices.Count; ++i)
            {
                if (!s_IndexMap.TryGetValue(p_Geometry.Indices[i], out var s_Slots))
                    s_IndexMap[p_Geometry.Indices[i]] = s_Slots = new List<int>();
                s_Slots.Add(i);
            }

            var s_NewVertices = new List<DecalVertex>(s_IndexMap.Count);
            var s_NewIndex = 0u;
            foreach (var s_Pair in s_IndexMap)
            {
                foreach (var s_Slot in s_Pair.Value)
                    p_Geometry.Indices[s_Slot] = s_NewIndex;
                s_NewVertices.Add(p_Geometry.Vertices[(int)s_Pair.Key]);
                ++s_NewIndex;
            }

            p_Geometry.Vertices = s_NewVertices;
        }

        /// <summary>Clamps unclamped vertices to the terrain height (sampled through the caller's function).</summary>
        private static void GroundClampDecalVertices(Heightfield p_Heightfield, DecalGeometry p_Geometry)
        {
            var s_HeightMin = 1e20f;
            var s_HeightMax = -1e20f;
            for (var i = 0; i < p_Geometry.Vertices.Count; ++i)
            {
                var v = p_Geometry.Vertices[i];
                if (v.Elevation <= GroundClampMarker + 10.0f)
                {
                    var s_Elevation = p_Heightfield.HeightAt(v.Pos.X, v.Pos.Y);
                    v.Elevation = s_Elevation;
                    p_Geometry.Vertices[i] = v;
                    s_HeightMin = MathF.Min(s_HeightMin, s_Elevation);
                    s_HeightMax = MathF.Max(s_HeightMax, s_Elevation);
                }
            }

            if (s_HeightMin != 1e20f)
            {
                p_Geometry.TightMin.Y = s_HeightMin;
                p_Geometry.TightMax.Y = s_HeightMax;
                p_Geometry.AlignedMin.Y = s_HeightMin;
                p_Geometry.AlignedMax.Y = s_HeightMax;
            }
        }

        /// <summary>
        /// Decal vertex size in bytes for BF4's vertex declarations (Terrain/Decal2d 24,
        /// Decal2d with tangent space 40, Decal3d 28, Decal3d with tangent space 44; normals and tangents half4).
        /// </summary>
        public static int GetVertexSize(int p_Bucket, bool p_TangentSpaceEnable) => p_Bucket switch
        {
            Bucket2d => p_TangentSpaceEnable ? 40 : 24,
            Bucket3d => p_TangentSpaceEnable ? 44 : 28,
            _ => throw new ArgumentOutOfRangeException(nameof(p_Bucket)),
        };

        /// <summary>Culls, splits, welds and clamps a material's geometry per heightfield leaf for one bucket.</summary>
        public static void BuildDecalGeometryList(
            DecalMaterial p_Material, RawDecalGeometry p_Geometry, int p_Bucket,
            List<Heightfield> p_Heightfields, uint p_DecalCellsPerHeightfieldCellSide, bool p_ReducedTessellationQuality,
            List<(DecalMaterial Material, List<DecalGeometry> Geometries)> p_OutDecalGeometries,
            ref uint p_OutVertexBytes, ref uint p_OutIndexCount)
        {
            var s_HasShaderForGeometry = p_Bucket switch
            {
                Bucket2d => p_Material.ShaderNames[ShaderType2d].Length != 0 || p_Material.ShaderNames[ShaderType2dMeshScatteringMask].Length != 0 ||
                            p_Material.ShaderNames[ShaderType2dDisplacement].Length != 0 || p_Material.ShaderNames[ShaderType2dSingleLayerMask].Length != 0,
                Bucket3d => p_Material.ShaderNames[ShaderType3d].Length != 0 || p_Material.ShaderNames[ShaderType3dZOnly].Length != 0,
                _ => false,
            };
            if (!s_HasShaderForGeometry)
                return;

            var s_SplitGeometry = new List<DecalGeometry>();
            p_OutDecalGeometries.Add((p_Material, s_SplitGeometry));

            var s_PatchSubdivisionCount = p_DecalCellsPerHeightfieldCellSide;

            uint s_VertexBytes = 0;
            uint s_IndexCount = 0;
            var s_VertexSize = (uint)GetVertexSize(p_Bucket, p_Material.TangentSpaceEnable);

            void Recurse(Heightfield p_Heightfield)
            {
                // Cull decals to the current patch; all triangles and quads that overlap are included.
                var s_Culled = CullDecals(p_Heightfield, p_Geometry);
                if (s_Culled.TriVertices.Count == 0 && s_Culled.QuadVertices.Count == 0)
                    return;

                if (p_Heightfield.ChildIndices.Count != 0)
                {
                    foreach (var s_Child in p_Heightfield.ChildIndices)
                        Recurse(p_Heightfields[s_Child]);
                    return;
                }

                var s_OldCount = s_SplitGeometry.Count;
                switch (p_Bucket)
                {
                    case Bucket2d:
                        TessellateDecalGeometry(s_Culled, s_SplitGeometry, p_Heightfield, false, s_PatchSubdivisionCount);
                        break;
                    case Bucket3d:
                        TessellateDecalGeometry(s_Culled, s_SplitGeometry, p_Heightfield, !p_ReducedTessellationQuality, s_PatchSubdivisionCount);
                        break;
                }

                for (var i = s_OldCount; i < s_SplitGeometry.Count; ++i)
                {
                    var s_Split = s_SplitGeometry[i];
                    WeldDecalVertices(s_Split);

                    if (((p_Bucket == Bucket2d && p_Material.TangentSpaceEnable) || p_Bucket == Bucket3d) && p_Heightfield.HasData)
                    {
                        GroundClampDecalVertices(p_Heightfield, s_Split);
                        s_Split.IsClampedToGround = true;
                    }

                    s_VertexBytes += (uint)s_Split.Vertices.Count * s_VertexSize;
                    s_IndexCount += (uint)s_Split.Indices.Count;
                }
            }

            Recurse(p_Heightfields[0]);

            if (s_VertexBytes == 0)
            {
                p_OutDecalGeometries.RemoveAt(p_OutDecalGeometries.Count - 1);
            }
            else
            {
                p_OutVertexBytes += s_VertexBytes;
                p_OutIndexCount += s_IndexCount;
            }
        }

        /// <summary>Per-vertex normals and tangents (positions are (x, 0, z)), unpacked half4 output.</summary>
        private static void CalculateTangentSpace(List<DecalVertex> p_Vertices, List<uint> p_Indices, Vector3[] p_OutNormals, Vector3[] p_OutTangents)
        {
            var s_NormalAcc = new Vector3[p_Vertices.Count];
            var s_TangentAcc = new Vector3[p_Vertices.Count];

            for (var i = 0; i + 2 < p_Indices.Count; i += 3)
            {
                var idx0 = (int)p_Indices[i];
                var idx1 = (int)p_Indices[i + 1];
                var idx2 = (int)p_Indices[i + 2];
                var v0 = p_Vertices[idx0];
                var v1 = p_Vertices[idx1];
                var v2 = p_Vertices[idx2];

                var p0 = new Vector3(v0.Pos.X, 0.0f, v0.Pos.Y);
                var p1 = new Vector3(v1.Pos.X, 0.0f, v1.Pos.Y);
                var p2 = new Vector3(v2.Pos.X, 0.0f, v2.Pos.Y);

                var e1 = p0 - p1;
                var e2 = p2 - p1;
                var uv1y = v0.TexCoord.Y - v1.TexCoord.Y;
                var uv2y = v2.TexCoord.Y - v1.TexCoord.Y;

                var s_Tmp = Vector3.Cross(e2, e1);
                var s_TriNormal = s_Tmp.Length() < DecalMeshSplitter.FuzzyEpsilon ? new Vector3(0, 1, 0) : Vector3.Normalize(s_Tmp);
                s_NormalAcc[idx0] += s_TriNormal;
                s_NormalAcc[idx1] += s_TriNormal;
                s_NormalAcc[idx2] += s_TriNormal;

                var s_TriTangent = e2 * uv1y - e1 * uv2y;
                var s_TangentLength = s_TriTangent.Length();
                if (s_TangentLength < DecalMeshSplitter.FuzzyEpsilon)
                    s_TriTangent = new Vector3(0, 0, -1);
                else
                    s_TriTangent /= s_TangentLength;
                s_TangentAcc[idx0] += s_TriTangent;
                s_TangentAcc[idx1] += s_TriTangent;
                s_TangentAcc[idx2] += s_TriTangent;
            }

            for (var i = 0; i < p_Vertices.Count; ++i)
            {
                var n = s_NormalAcc[i];
                var s_NNorm = n.Length();
                s_NNorm = s_NNorm >= DecalMeshSplitter.FuzzyEpsilon ? s_NNorm : 1.0f;
                p_OutNormals[i] = n / s_NNorm;

                var t = s_TangentAcc[i];
                var s_TNorm = t.Length();
                s_TNorm = s_TNorm >= DecalMeshSplitter.FuzzyEpsilon ? s_TNorm : 1.0f;
                p_OutTangents[i] = t / s_TNorm;
            }
        }

        private static void WriteHalf(byte[] p_Buffer, ref int p_Offset, Half p_Value)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(p_Buffer.AsSpan(p_Offset), BitConverter.HalfToUInt16Bits(p_Value));
            p_Offset += 2;
        }

        private static void WriteFloat(byte[] p_Buffer, ref int p_Offset, float p_Value)
        {
            BinaryPrimitives.WriteSingleLittleEndian(p_Buffer.AsSpan(p_Offset), p_Value);
            p_Offset += 4;
        }

        /// <summary>
        /// Builds the merged output geometry and writes it as the runtime expects:
        /// one block per split geometry, vertex ranges as byte offset/size, indices per block from zero.
        /// </summary>
        public static void BuildOutputGeometry(List<(DecalMaterial Material, List<DecalGeometry> Geometries)> p_DecalGeometries, int p_Bucket, Resources.DecalGeometry p_Out)
        {
            var s_VertexBufferSize = 0;
            foreach (var (s_Material, s_Splits) in p_DecalGeometries)
                foreach (var s_Split in s_Splits)
                    s_VertexBufferSize += s_Split.Vertices.Count * GetVertexSize(p_Bucket, s_Material.TangentSpaceEnable);

            var s_VertexBuffer = new byte[s_VertexBufferSize];
            var s_Indices = new List<uint>();
            var s_Merged = 0;

            foreach (var (s_Material, s_Splits) in p_DecalGeometries)
            {
                foreach (var s_Split in s_Splits)
                {
                    if (s_Split.Vertices.Count == 0)
                        continue;

                    var s_VertexSize = GetVertexSize(p_Bucket, s_Material.TangentSpaceEnable);

                    Vector3[]? s_Normals = null, s_Tangents = null;
                    if (s_Material.TangentSpaceEnable)
                    {
                        s_Normals = new Vector3[s_Split.Vertices.Count];
                        s_Tangents = new Vector3[s_Split.Vertices.Count];
                        CalculateTangentSpace(s_Split.Vertices, s_Split.Indices, s_Normals, s_Tangents);
                    }

                    var s_Offset = s_Merged;
                    for (var i = 0; i < s_Split.Vertices.Count; ++i)
                    {
                        var v = s_Split.Vertices[i];
                        WriteFloat(s_VertexBuffer, ref s_Offset, v.Pos.X);
                        if (p_Bucket == Bucket3d)
                            WriteFloat(s_VertexBuffer, ref s_Offset, v.Elevation);
                        WriteFloat(s_VertexBuffer, ref s_Offset, v.Pos.Y);

                        if (s_Normals != null)
                        {
                            var n = s_Normals[i];
                            var t = s_Tangents![i];
                            WriteHalf(s_VertexBuffer, ref s_Offset, (Half)n.X);
                            WriteHalf(s_VertexBuffer, ref s_Offset, (Half)n.Y);
                            WriteHalf(s_VertexBuffer, ref s_Offset, (Half)n.Z);
                            WriteHalf(s_VertexBuffer, ref s_Offset, (Half)0.0f);
                            WriteHalf(s_VertexBuffer, ref s_Offset, (Half)t.X);
                            WriteHalf(s_VertexBuffer, ref s_Offset, (Half)t.Y);
                            WriteHalf(s_VertexBuffer, ref s_Offset, (Half)t.Z);
                            WriteHalf(s_VertexBuffer, ref s_Offset, (Half)0.0f);
                        }

                        WriteFloat(s_VertexBuffer, ref s_Offset, v.TexCoord.X);
                        WriteFloat(s_VertexBuffer, ref s_Offset, v.TexCoord.Y);
                        WriteHalf(s_VertexBuffer, ref s_Offset, v.M0);
                        WriteHalf(s_VertexBuffer, ref s_Offset, v.M1);
                        WriteHalf(s_VertexBuffer, ref s_Offset, v.M2);
                        WriteHalf(s_VertexBuffer, ref s_Offset, v.M3);
                    }

                    s_Indices.AddRange(s_Split.Indices);

                    var s_Block = new DecalBlock
                    {
                        SurfaceShaderName = s_Material.ShaderNames[p_Bucket == Bucket2d ? ShaderType2d : ShaderType3d],
                        ZOnlySurfaceShaderName = p_Bucket == Bucket3d ? s_Material.ShaderNames[ShaderType3dZOnly] : "",
                        MeshScatteringMaskSurfaceShaderName = p_Bucket == Bucket2d ? s_Material.ShaderNames[ShaderType2dMeshScatteringMask] : "",
                        StartIndex = (uint)(s_Indices.Count - s_Split.Indices.Count),
                        PrimitiveCount = (uint)(s_Split.Indices.Count / 3),
                        BoundingBox = new[] { s_Split.TightMin.X, s_Split.TightMin.Y, s_Split.TightMin.Z, s_Split.TightMax.X, s_Split.TightMax.Y, s_Split.TightMax.Z },
                        BoundingBox2 = new[] { s_Split.AlignedMin.X, s_Split.AlignedMin.Y, s_Split.AlignedMin.Z, s_Split.AlignedMax.X, s_Split.AlignedMax.Y, s_Split.AlignedMax.Z },
                        // Draw distance as the engine derives it from the draw order index.
                        DrawDistance = 1.0f / (1.0f + s_Material.DrawOrderIndex),
                        VertexBegin = (uint)s_Merged,
                        VertexEnd = (uint)(s_VertexSize * s_Split.Vertices.Count),
                        TangentSpaceEnable = s_Material.TangentSpaceEnable,
                    };
                    p_Out.Blocks.Add(s_Block);

                    s_Merged += s_VertexSize * s_Split.Vertices.Count;
                }
            }

            p_Out.BlockCount = (uint)p_Out.Blocks.Count;
            p_Out.VertexData = s_VertexBuffer;
            p_Out.Indices = s_Indices;
        }
    }
}
