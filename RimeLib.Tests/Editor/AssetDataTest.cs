using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Editor.AssetData;
using RimeLib.Frostbite;
using RimeLib.Mesh.Sets;
using RimeLib.Texture.Images;
using Xunit;

namespace RimeLib.Tests.Editor;

public sealed class AssetDataTest
{
    // Pos Float3 @0, TexCoord0 Half2 @12, BoneIndices UByte4 @16, and a Short4 element the decoder can't read @20.
    private static readonly VertexElement[] s_Elements =
    [
        new(VertexUsage.Pos, VertexFormat.Float3, 0, 0),
        new(VertexUsage.TexCoord0, VertexFormat.Half2, 12, 0),
        new(VertexUsage.BoneIndices, VertexFormat.UByte4, 16, 0),
        new(VertexUsage.Misc0, VertexFormat.Short4, 20, 0),
    ];

    private const byte c_Stride = 28;

    private static MeshSubsetModel Subset(string p_Material, uint p_VertexOffset, uint p_StartIndex, ushort[]? p_Bones) => new()
    {
        MaterialName = p_Material,
        PrimitiveCount = 1,
        StartIndex = p_StartIndex,
        VertexOffset = p_VertexOffset,
        VertexCount = 3,
        VertexStride = c_Stride,
        BoneIndices = p_Bones,
        Elements = s_Elements,
        Streams = [new VertexStream(c_Stride, VertexClassification.PerVertex)],
        TexCoordRatios = new float[6],
    };

    private static MeshLodModel Lod(string p_Name) => new()
    {
        Name = p_Name,
        ShortName = p_Name,
        ShaderDebugName = p_Name,
        CategorySubsetIndices = [],
        IndexSize = 2,
        VertexDataSize = 176, // 6 × 28 = 168, padded to 16
        IndexDataSize = 16,   // 6 × 2 = 12, padded to 16
        Bones = [100, 200, 300],
        Subsets = [Subset("first", 0, 0, null), Subset("second", 3 * c_Stride, 3, [2, 0])],
    };

    /// <summary>Two subsets of three vertices; vertex i is at (i, 2i, 3i) with UV (i/8, 1) and bones (i % 2, 0, 0, 0).</summary>
    private static byte[] LodData()
    {
        var s_Stream = new MemoryStream();
        using var s_Writer = new BinaryWriter(s_Stream);
        for (var i = 0; i < 6; ++i)
        {
            s_Writer.Write((float)i);
            s_Writer.Write(2f * i);
            s_Writer.Write(3f * i);
            s_Writer.Write((Half)(i / 8f));
            s_Writer.Write((Half)1f);
            s_Writer.Write([(byte)(i % 2), 0, 0, 0]);
            s_Writer.Write(new byte[8]);
        }

        s_Writer.Write(new byte[176 - 168]);
        foreach (var s_Index in new ushort[] { 0, 1, 2, 2, 1, 0 })
            s_Writer.Write(s_Index);
        s_Writer.Write(new byte[4]);
        return s_Stream.ToArray();
    }

    private static (IReadOnlyList<MeshLodData> Lods, IReadOnlyList<string> Warnings) Decode() =>
        MeshGeometry.Decode(new MeshSetModel { Name = "mesh", Lods = [Lod("lod0"), Lod("lod1")] }, p_Index => p_Index == 0 ? LodData() : null);

    [Fact]
    public void Mesh_DecodesEveryReadableElement_PerSubset()
    {
        var s_Mesh = Decode();
        var s_Second = s_Mesh.Lods[0].Subsets[1];

        Assert.Equal(2, s_Mesh.Lods.Count);
        Assert.Equal("second", s_Second.MaterialName);
        Assert.Equal([new Vector3(3, 6, 9), new Vector3(4, 8, 12), new Vector3(5, 10, 15)], s_Second.Positions);
        Assert.Equal(new Vector2(0.5f, 1), s_Second.TexCoords(0)![1]);
        Assert.Null(s_Second.Normals);
        Assert.False(s_Second.Attributes.ContainsKey(VertexUsage.Misc0));
    }

    [Fact]
    public void Mesh_IndicesCountFromEachSubsetsStart()
    {
        var s_Lod = Decode().Lods[0];

        Assert.Equal([0u, 1, 2], s_Lod.Subsets[0].Indices);
        Assert.Equal([2u, 1, 0], s_Lod.Subsets[1].Indices);
    }

    [Fact]
    public void Mesh_BoneIndices_MapThroughTheSubsetsBoneList()
    {
        var s_Lod = Decode().Lods[0];

        // No list: the vertex's own numbers. Vertex 1 uses bone 1.
        Assert.Equal(1, s_Lod.Subsets[0].BoneIndices![4]);
        // List [2, 0]: vertex 3 uses local 1 → LOD bone 0; vertex 4 local 0 → LOD bone 2.
        Assert.Equal(0, s_Lod.Subsets[1].BoneIndices![0]);
        Assert.Equal(2, s_Lod.Subsets[1].BoneIndices![4]);
    }

    [Fact]
    public void Mesh_WarnsAboutWhatItLeavesOut()
    {
        var s_Mesh = Decode();

        Assert.True(s_Mesh.Lods[1].IsMissing);
        Assert.All(s_Mesh.Lods[1].Subsets, p_S => Assert.Empty(p_S.Indices));
        Assert.Contains(s_Mesh.Warnings, p_W => p_W.StartsWith("LOD 1") && p_W.Contains("isn't available"));
        Assert.Contains(s_Mesh.Warnings, p_W => p_W.Contains("Misc0 in Short4"));
    }

    [Theory]
    [InlineData(MeshPrimitive.TriangleList, 4u, 12)]
    [InlineData(MeshPrimitive.TrianglePatch, 4u, 12)]
    [InlineData(MeshPrimitive.TriangleStrip, 4u, 6)]
    [InlineData(MeshPrimitive.LineList, 4u, 8)]
    [InlineData(MeshPrimitive.TriangleStrip, 0u, 0)]
    public void Mesh_IndexCounts(MeshPrimitive p_Primitive, uint p_Primitives, long p_Indices) =>
        Assert.Equal(p_Indices, MeshBuffers.IndexCount(p_Primitive, p_Primitives));

    [Fact]
    public void Texture_SplitsLayersAndMips()
    {
        // A 2-slice 8×8 Argb8888 array with 2 mips: per slice 256 + 64 bytes.
        var s_Data = new byte[2 * (256 + 64)];
        for (var i = 0; i < s_Data.Length; ++i)
            s_Data[i] = (byte)(i / 64);

        var s_Image = new TextureImage { Kind = TextureKind.Texture2DArray, Format = TexturePixelFormat.Argb8888, Width = 8, Height = 8, SliceCount = 2, MipCount = 2, Data = s_Data };
        var s_Texture = TextureSurfaces.ToData("tex", EngineType.Frostbite2_0, s_Image);

        Assert.Equal(2, s_Texture.Layers.Count);
        Assert.Equal(4, s_Texture.Layers[1][1].Width);
        Assert.Equal(64, s_Texture.Layers[1][1].Data.Length);
        Assert.Equal(9, s_Texture.Layers[1][1].Data.Span[0]); // byte 576 = (256 + 64) + 256
        Assert.Empty(s_Texture.Warnings);
    }

    [Fact]
    public void Texture_ShortData_KeepsWhatFits()
    {
        var s_Image = new TextureImage { Format = TexturePixelFormat.Argb8888, Width = 8, Height = 8, MipCount = 2, Data = new byte[256] };
        var s_Texture = TextureSurfaces.ToData("tex", EngineType.Frostbite2_0, s_Image);

        Assert.Single(s_Texture.Layers[0]);
        Assert.Single(s_Texture.Warnings);
    }

    [Fact]
    public void Texture_WithoutData_HasNoLayers()
    {
        var s_Texture = TextureSurfaces.ToData("tex", EngineType.Frostbite2_0, new TextureImage { Width = 8, Height = 8 });

        Assert.Empty(s_Texture.Layers);
        Assert.Equal(8, s_Texture.Width);
    }
}
