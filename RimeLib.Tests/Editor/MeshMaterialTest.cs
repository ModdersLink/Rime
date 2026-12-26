using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using RimeLib.Editor.AssetData;
using RimeLib.Editor.Engine;
using RimeLib.Frostbite;
using RimeLib.Mesh.Sets;
using RimeLib.Texture.Images;
using Xunit;

namespace RimeLib.Tests.Editor;

public sealed class MeshMaterialTest
{
    // ---- Textures for drawing ----

    /// <summary>A square texture with every mip level from <paramref name="p_Size"/> down to 1, each filled with its level.</summary>
    private static TextureData Texture(TexturePixelFormat p_Format, int p_Size)
    {
        var s_Surfaces = new List<TextureSurface>();
        for (var m = 0; p_Size >> m >= 1; ++m)
        {
            var s_Side = p_Size >> m;
            var s_Bytes = new byte[p_Format.SurfaceSize(s_Side, s_Side)];
            System.Array.Fill(s_Bytes, (byte)m);
            s_Surfaces.Add(new TextureSurface(m, s_Side, s_Side, 1, s_Bytes));
        }

        return new TextureData
        {
            Name = "t",
            Engine = EngineType.Frostbite2_0,
            Format = p_Format,
            Width = p_Size,
            Height = p_Size,
            MipCount = s_Surfaces.Count,
            Layers = [s_Surfaces],
            Source = new TextureImage(),
        };
    }

    [Fact]
    public void ToImage_StartsAtTheLargestMipWithinTheLimit()
    {
        var s_Image = MeshMaterialResolver.ToImage(Texture(TexturePixelFormat.Dxt1, 2048), 1024)!;

        Assert.Equal(MeshTextureFormat.Bc1, s_Image.Format);
        Assert.Equal(1024, s_Image.Width);
        Assert.Equal(11, s_Image.Mips.Count); // 1024 … 1
        Assert.Equal(1, s_Image.Mips[0][0]); // the source's mip 1
        Assert.Equal(1024 / 4 * (1024 / 4) * 8, s_Image.Mips[0].Length);
        Assert.False(s_Image.HasAlpha);
    }

    [Theory]
    [InlineData(TexturePixelFormat.Dxt5, MeshTextureFormat.Bc3, true, NormalEncoding.RedGreen)]
    [InlineData(TexturePixelFormat.Dxt1A, MeshTextureFormat.Bc1, true, NormalEncoding.RedGreen)]
    [InlineData(TexturePixelFormat.NormalDxn, MeshTextureFormat.Bc5, false, NormalEncoding.RedGreen)]
    [InlineData(TexturePixelFormat.NormalDxt5, MeshTextureFormat.Bc3, false, NormalEncoding.AlphaGreen)]
    [InlineData(TexturePixelFormat.Dxt5A, MeshTextureFormat.Bc4, false, NormalEncoding.RedGreen)]
    public void ToImage_KeepsBlockCompression(TexturePixelFormat p_Format, MeshTextureFormat p_Expected, bool p_Alpha, NormalEncoding p_Encoding)
    {
        var s_Image = MeshMaterialResolver.ToImage(Texture(p_Format, 64), 1024)!;

        Assert.Equal(p_Expected, s_Image.Format);
        Assert.Equal(p_Alpha, s_Image.HasAlpha);
        Assert.Equal(p_Encoding, s_Image.NormalEncoding);
        Assert.Equal(7, s_Image.Mips.Count);
    }

    [Fact]
    public void ToImage_DecodesOtherFormatsToRgba()
    {
        var s_Image = MeshMaterialResolver.ToImage(Texture(TexturePixelFormat.Argb8888, 8), 1024)!;

        Assert.Equal(MeshTextureFormat.Rgba8, s_Image.Format);
        Assert.True(s_Image.HasAlpha);
        Assert.Equal(8 * 8 * 4, s_Image.Mips[0].Length);
        Assert.Equal(4, s_Image.Mips.Count);
    }

    [Fact]
    public void ToImage_NoTexels_IsNull()
    {
        var s_Data = new TextureData
        {
            Name = "t", Engine = EngineType.Frostbite2_0, Format = TexturePixelFormat.Dxt1, Width = 4, Height = 4,
            Layers = [], Source = new TextureImage(),
        };

        Assert.Null(MeshMaterialResolver.ToImage(s_Data, 1024));
    }

    // ---- Meshes with materials ----

    private static readonly Vector3[] s_Quad = [new(0, 0, 0), new(1, 0, 0), new(1, 0, 1), new(0, 0, 1)];

    private static MeshSubsetData Subset(uint p_Material, bool p_TexCoords = true, bool p_DepthOnly = false)
    {
        var s_Attributes = new Dictionary<VertexUsage, Vector4[]> { [VertexUsage.Pos] = s_Quad.Select(p_P => new Vector4(p_P, 0)).ToArray() };
        if (p_TexCoords)
            s_Attributes[VertexUsage.TexCoord0] = s_Quad.Select(p_P => new Vector4(p_P.X, p_P.Z, 0, 0)).ToArray();

        return new MeshSubsetData
        {
            MaterialName = "m", MaterialIndex = p_Material, IsDepthOnly = p_DepthOnly, Primitive = MeshPrimitive.TriangleList, VertexCount = 4,
            Attributes = s_Attributes, Indices = [0, 1, 2, 0, 2, 3],
        };
    }

    private static MeshLodData Lod(params MeshSubsetData[] p_Subsets) => new() { Index = 0, Name = "lod", ShortName = "lod", Subsets = p_Subsets };

    [Fact]
    public void Combined_KeepsEachSubsetsMaterialAndTexCoords()
    {
        var s_Library = new MeshTextureLibrary((_, _) => null);
        var s_A = new MeshMaterial("a", s_Library.Get("a_d"), null);
        var s_B = new MeshMaterial("b", s_Library.Get("b_d"), s_Library.Get("b_n"));

        var s_Mesh = MeshPreview.Combined(Lod(Subset(0), Subset(1)), Vector3.One, p_I => p_I == 0 ? s_A : s_B)!;

        Assert.Equal(2, s_Mesh.Parts.Count);
        Assert.Equal((0, 6, s_A), (s_Mesh.Parts[0].FirstIndex, s_Mesh.Parts[0].IndexCount, s_Mesh.Parts[0].Material));
        Assert.Equal((6, 6, s_B), (s_Mesh.Parts[1].FirstIndex, s_Mesh.Parts[1].IndexCount, s_Mesh.Parts[1].Material));
        Assert.Equal(new Vector2(1, 1), s_Mesh.Vertices[2].TexCoord);
        Assert.True(s_Mesh.HasMaterials);
    }

    [Fact]
    public void Combined_MergesNeighboursWithTheSameMaterial_AndLeavesSubsetsWithoutTexCoordsGrey()
    {
        var s_Material = new MeshMaterial("a", new MeshTextureLibrary((_, _) => null).Get("a_d"), null);

        var s_Mesh = MeshPreview.Combined(Lod(Subset(0), Subset(0), Subset(0, false)), Vector3.One, _ => s_Material)!;

        Assert.Equal(2, s_Mesh.Parts.Count);
        Assert.Equal((0, 12), (s_Mesh.Parts[0].FirstIndex, s_Mesh.Parts[0].IndexCount));
        Assert.Null(s_Mesh.Parts[1].Material);
    }

    [Fact]
    public void Combined_LeavesOutDepthOnlyCopies()
    {
        var s_Material = new MeshMaterial("a", new MeshTextureLibrary((_, _) => null).Get("a_d"), null);

        var s_Mesh = MeshPreview.Combined(Lod(Subset(0), Subset(0, false, true)), Vector3.One, _ => s_Material)!;

        Assert.Equal(4, s_Mesh.Vertices.Length);
        Assert.Equal(s_Material, Assert.Single(s_Mesh.Parts).Material);
    }

    [Fact]
    public void Combined_OnlyDepthOnlySubsets_StillDrawsThem() =>
        Assert.NotNull(MeshPreview.Combined(Lod(Subset(0, false, true)), Vector3.One));

    [Fact]
    public void Combined_WithoutMaterials_IsOnePlainPart()
    {
        var s_Mesh = MeshPreview.Combined(Lod(Subset(0), Subset(1)), Vector3.One)!;

        Assert.Single(s_Mesh.Parts);
        Assert.False(s_Mesh.HasMaterials);
    }

    // ---- Loading ----

    /// <summary>
    /// Ends when a texture finished loading. For waiting without a thread: the library finishes a load on the test's own
    /// threads, and with each of them held by a waiting test, none is left to do so.
    /// </summary>
    private static Task NextLoad(MeshTextureLibrary p_Library)
    {
        var s_Done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        p_Library.Loaded += (_, _) => s_Done.TrySetResult();
        return s_Done.Task;
    }

    [Fact]
    public async Task Library_SharesTexturesByName_AndLoadsOnRequestOnce()
    {
        var s_Reads = 0;
        var s_Image = new MeshTextureImage(MeshTextureFormat.Rgba8, 1, 1, [[1, 2, 3, 4]]) { HasAlpha = true };
        var s_Library = new MeshTextureLibrary((_, _) =>
        {
            Interlocked.Increment(ref s_Reads);
            return s_Image;
        });
        var s_Done = NextLoad(s_Library);

        var s_Texture = s_Library.Get("x_d");
        Assert.Same(s_Texture, s_Library.Get("X_D"));

        s_Texture.RequestLoad();
        s_Texture.RequestLoad();
        await s_Done;

        Assert.Equal(1, s_Reads);
        Assert.Equal(MeshTextureState.Loaded, s_Texture.State);
        Assert.Same(s_Image, s_Texture.Image);

        // Unloading keeps what the renderer needs to know.
        s_Texture.Unload();
        Assert.Equal(MeshTextureState.NotLoaded, s_Texture.State);
        Assert.Null(s_Texture.Image);
        Assert.True(s_Texture.HasAlpha);
    }

    [Fact]
    public async Task Library_AFailedRead_IsFailed()
    {
        var s_Library = new MeshTextureLibrary((_, _) => throw new System.IO.IOException("gone"));
        var s_Done = NextLoad(s_Library);

        var s_Texture = s_Library.Get("x_d");
        s_Texture.RequestLoad();
        await s_Done;

        Assert.Equal(MeshTextureState.Failed, s_Texture.State);
        Assert.Equal("gone", s_Texture.Error);
    }

    [Fact]
    public async Task Library_ReportsFailures_FromReadingAndFromTheRenderer()
    {
        var s_Library = new MeshTextureLibrary((_, _) => throw new System.IO.IOException("gone"));
        var s_Failed = new List<string>();
        s_Library.Failed += (_, p_T) => { lock (s_Failed) s_Failed.Add($"{p_T.Name}: {p_T.Error}"); };
        var s_Done = NextLoad(s_Library);

        s_Library.Get("x_d").RequestLoad();
        await s_Done;

        var s_Uploaded = s_Library.Get("y_d");
        s_Uploaded.Fail("no BC5");
        s_Uploaded.Fail("again");

        Assert.Equal(["x_d: gone", "y_d: no BC5"], s_Failed);
        Assert.Equal(MeshTextureState.Failed, s_Uploaded.State);
    }
}
