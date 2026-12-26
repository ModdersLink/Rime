using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Terrain.Frostbite2013_2;
using RimeLib.Terrain.Resources;
using Xunit;

namespace RimeLib.Tests.Terrain;

/// <summary>
/// The port of the engine's road decal tessellation: a straight road on flat ground builds 2d and 3d
/// geometries that the 2013.2 converter writes and reads back, with consistent blocks.
/// </summary>
public class TerrainDecalBuilderTest
{
    private const float c_Ground = 10.0f;

    private static TerrainDecalsResource BuildStraightRoad(bool p_TangentSpace)
    {
        var s_Road = new RoadInput
        {
            Points = { new Vector3(100, 0, 100), new Vector3(200, 0, 100), new Vector3(300, 0, 100) },
            Shader2d = "Roads/Road2d",
            Shader3d = "Roads/Road3d",
            Shader3dZOnly = "Roads/Road3dZOnly",
            Shader2dMeshScatteringMask = "Roads/RoadMask",
            TangentSpaceEnable = p_TangentSpace,
        };

        var s_Header = new TerrainDecalsResource
        {
            Decal3dFarDrawDistance = 300,
            Decal2dNearDrawDistance = 100,
            DecalCellsPerHeightfieldTileSide = 4,
        };

        return TerrainDecalBuilder.Build(new[] { s_Road }, (_, _) => c_Ground, 0, 0, 1024, 1024, 256, s_Header);
    }

    private static TerrainDecalsResource RoundTrip(TerrainDecalsResource p_Decals)
    {
        var s_Converter = new TerrainDecalsConverter();
        using var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream, Endianness.LittleEndian, false))
            s_Converter.Write(s_Writer, p_Decals);

        s_Stream.Position = 0;
        using var s_Reader = new RimeReader(s_Stream, Endianness.LittleEndian, false);
        return s_Converter.Read(s_Reader);
    }

    private static void CheckGeometry(DecalGeometry p_Built, DecalGeometry p_Read, DecalGeometryKind p_Kind)
    {
        Assert.True(p_Read.BlockCount > 0);
        Assert.Equal(p_Built.BlockCount, p_Read.BlockCount);
        Assert.Equal(p_Built.VertexData, p_Read.VertexData);
        Assert.Equal(p_Built.Indices, p_Read.Indices);

        uint s_NextVertexByte = 0, s_NextIndex = 0;
        var s_Min = new Vector3(float.MaxValue);
        var s_Max = new Vector3(-float.MaxValue);
        var s_Area = 0.0;

        foreach (var s_Block in p_Read.Blocks)
        {
            var s_Stride = (uint)TerrainDecalBuilder.VertexSize(p_Kind, s_Block.TangentSpaceEnable);

            // Contiguous byte ranges inside the vertex data, a whole number of vertices.
            Assert.Equal(s_NextVertexByte, s_Block.VertexBegin);
            Assert.True(s_Block.VertexBegin + s_Block.VertexEnd <= p_Read.VertexData!.Length);
            Assert.Equal(0u, s_Block.VertexEnd % s_Stride);
            s_NextVertexByte += s_Block.VertexEnd;

            // Contiguous index runs; every index addresses one of the block's own vertices.
            Assert.Equal(s_NextIndex, s_Block.StartIndex);
            var s_VertexCount = s_Block.VertexEnd / s_Stride;
            for (var i = 0u; i < s_Block.PrimitiveCount * 3; ++i)
                Assert.True(p_Read.Indices[(int)(s_Block.StartIndex + i)] < s_VertexCount);
            s_NextIndex += s_Block.PrimitiveCount * 3;

            // The tight box lies inside the cell box (in x/z), the cell box is on the 64 m grid.
            Assert.True(s_Block.BoundingBox[0] >= s_Block.BoundingBox2[0] - 1e-3f && s_Block.BoundingBox[3] <= s_Block.BoundingBox2[3] + 1e-3f);
            Assert.True(s_Block.BoundingBox[2] >= s_Block.BoundingBox2[2] - 1e-3f && s_Block.BoundingBox[5] <= s_Block.BoundingBox2[5] + 1e-3f);
            Assert.Equal(0.0f, s_Block.BoundingBox2[0] % 64.0f);
            Assert.Equal(64.0f, s_Block.BoundingBox2[3] - s_Block.BoundingBox2[0]);

            Assert.Equal(1.0f / 101.0f, s_Block.DrawDistance);
            Assert.Equal(p_Kind == DecalGeometryKind.Decal2d ? "Roads/Road2d" : "Roads/Road3d", s_Block.SurfaceShaderName);
            Assert.Equal(p_Kind == DecalGeometryKind.Decal3d ? "Roads/Road3dZOnly" : "", s_Block.ZOnlySurfaceShaderName);
            Assert.Equal(p_Kind == DecalGeometryKind.Decal2d ? "Roads/RoadMask" : "", s_Block.MeshScatteringMaskSurfaceShaderName);

            s_Min = Vector3.Min(s_Min, new Vector3(s_Block.BoundingBox[0], s_Block.BoundingBox[1], s_Block.BoundingBox[2]));
            s_Max = Vector3.Max(s_Max, new Vector3(s_Block.BoundingBox[3], s_Block.BoundingBox[4], s_Block.BoundingBox[5]));

            var s_Vertices = TerrainDecalsConverter.BlockVertices(p_Read, s_Block, p_Kind);
            Assert.NotNull(s_Vertices);
            for (var i = 0; i < s_Block.PrimitiveCount * 3; i += 3)
            {
                float[] P(int k) => s_Vertices[(int)p_Read.Indices[(int)s_Block.StartIndex + i + k]].Position;
                var a = P(0); var b = P(1); var c = P(2);
                var s_Z = p_Kind == DecalGeometryKind.Decal2d ? 1 : 2;
                s_Area += System.Math.Abs((b[0] - a[0]) * (c[s_Z] - a[s_Z]) - (c[0] - a[0]) * (b[s_Z] - a[s_Z])) / 2.0;
                if (p_Kind == DecalGeometryKind.Decal3d)
                    Assert.All(new[] { a, b, c }, p_V => Assert.Equal(c_Ground, p_V[1]));
            }
        }

        Assert.Equal((uint)p_Read.Indices.Count, s_NextIndex);
        Assert.Equal((uint)p_Read.VertexData!.Length, s_NextVertexByte);

        // The blocks together cover the road: 200 m along x, 5 m either side of z = 100.
        Assert.InRange(s_Min.X, 99.99f, 100.01f);
        Assert.InRange(s_Max.X, 299.99f, 300.01f);
        Assert.InRange(s_Min.Z, 94.99f, 95.01f);
        Assert.InRange(s_Max.Z, 104.99f, 105.01f);
        if (p_Kind == DecalGeometryKind.Decal3d)
        {
            Assert.Equal(c_Ground, s_Min.Y);
            Assert.Equal(c_Ground, s_Max.Y);
        }

        // Without the tangent space too, where the vertices have one.
        Assert.InRange(s_Area, 1999.0, 2001.0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StraightRoadOnFlatGroundRoundTrips(bool p_TangentSpace)
    {
        var s_Built = BuildStraightRoad(p_TangentSpace);
        var s_Read = RoundTrip(s_Built);

        Assert.Equal(4u, s_Read.DecalCellsPerHeightfieldTileSide);
        Assert.Equal(0u, s_Read.GeometryWater.BlockCount);
        CheckGeometry(s_Built.Geometry2d, s_Read.Geometry2d, DecalGeometryKind.Decal2d);
        CheckGeometry(s_Built.Geometry3d, s_Read.Geometry3d, DecalGeometryKind.Decal3d);
        Assert.All(s_Read.Geometry2d.Blocks.Concat(s_Read.Geometry3d.Blocks), p_Block => Assert.Equal(p_TangentSpace, p_Block.TangentSpaceEnable));
    }
}
