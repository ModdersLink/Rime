using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Editor.Engine;
using RimeLib.Editor.Levels;
using RimeLib.Terrain.Resources;
using Xunit;

namespace RimeLib.Tests.Editor;

public sealed class LevelTerrainTest
{
    // ---- Layers from the VisualTerrain ----

    [Theory]
    [InlineData("Levels/MP_001/Terrain/MP001_Terrain/MP001_Terrain__1MV_2MV__2d__0", new[] { 1, 2 })]
    [InlineData("Levels/MP_001/Terrain/MP001_Terrain/MP001_Terrain__0MD__3d__0", new[] { 0 })]
    [InlineData("levels/mp_001/terrain/mp001_terrain/mp001_terrain__1ms_2m_6ms__maskscale2d__0", new[] { 1, 2, 6 })]
    public void ShaderLayers_ReadsTheLayersFromTheName(string p_Shader, int[] p_Layers) =>
        Assert.Equal(p_Layers, LevelTerrain.ShaderLayers(p_Shader));

    [Theory]
    [InlineData("Levels/MP_001/Terrain/MP001_Terrain/MP001_Terrain/DefaultTerrainSurfaceShader")]
    [InlineData("Levels/X/Terrain__MV__2d__0")]
    public void ShaderLayers_NoneWhenTheNameDoesNotSay(string p_Shader) =>
        Assert.Null(LevelTerrain.ShaderLayers(p_Shader));

    [Fact]
    public void FindLayerTextures_UsesWhatEveryShaderDrawingTheLayerBinds()
    {
        var s_Visual = new VisualTerrainInfo
        {
            Draws =
            [
                new VisualTerrainDraw { Shader = "T__0MV__2d__0", Kind = "2d" },
                new VisualTerrainDraw { Shader = "T__0MD__3d__0", Kind = "3d" },
                new VisualTerrainDraw { Shader = "T__0MV_1MV__2d__0", Kind = "2d" },
                new VisualTerrainDraw { Shader = "T__1MV_2MV__2d__0", Kind = "2d" },
                new VisualTerrainDraw { Shader = "T__9MV__2d__0", Kind = "2d" },
            ],
        };
        var s_Bound = new Dictionary<string, string[]>
        {
            ["T__0MV__2d__0"] = ["asphalt_d"],
            ["T__0MD__3d__0"] = ["asphalt_d", "wet_d"],
            ["T__0MV_1MV__2d__0"] = ["asphalt_d", "sand_d"],
            ["T__1MV_2MV__2d__0"] = ["sand_d", "grass_c"],
            ["T__9MV__2d__0"] = ["far_d"],
        };

        var s_Textures = LevelTerrain.FindLayerTextures(s_Visual, 3, p_S => s_Bound[p_S]);

        // Layer 0 has its own 2d shader; layer 1 is only drawn with 0 or 2, and sand is in both; grass is drawn
        // only where layer 2 is, sand also where it isn't. Layer 9 isn't one of the 3.
        Assert.Equal(["asphalt_d", "sand_d", "grass_c"], s_Textures);
    }

    [Fact]
    public void FindLayerTextures_PassesOverTexturesEveryLayerBinds()
    {
        // As on Alborz Mountain: every layer's shaders also bind the dirt texture.
        var s_Visual = new VisualTerrainInfo
        {
            Draws =
            [
                new VisualTerrainDraw { Shader = "T__0MV__2d__0", Kind = "2d" },
                new VisualTerrainDraw { Shader = "T__0MD__3d__0", Kind = "3d" },
                new VisualTerrainDraw { Shader = "T__1MV__2d__0", Kind = "2d" },
                new VisualTerrainDraw { Shader = "T__1MD__3d__0", Kind = "3d" },
            ],
        };
        var s_Bound = new Dictionary<string, string[]>
        {
            ["T__0MV__2d__0"] = ["dirt_d"],
            ["T__0MD__3d__0"] = ["snow_d", "dirt_d"],
            ["T__1MV__2d__0"] = ["tundra_distance_d", "dirt_d"],
            ["T__1MD__3d__0"] = ["tundra_d", "dirt_d"],
        };

        // Layer 1's flat shader binds the distant version of its texture; its 3d one binds the near one.
        Assert.Equal(["dirt_d", "tundra_d"], LevelTerrain.FindLayerTextures(s_Visual, 2, p_S => s_Bound[p_S]));
    }

    [Fact]
    public void FindLayerTextures_SharedTexturesStayShared()
    {
        var s_Visual = new VisualTerrainInfo
        {
            Draws = [new VisualTerrainDraw { Shader = "T__0MV__2d__0" }, new VisualTerrainDraw { Shader = "T__1MV__2d__0" }],
        };

        Assert.Equal(["dirt_d", "dirt_d"], LevelTerrain.FindLayerTextures(s_Visual, 2, _ => ["dirt_d"]));
    }

    [Fact]
    public void FindLayerTextures_NoneWithoutAVisualTerrain() =>
        Assert.Equal([null, null], LevelTerrain.FindLayerTextures(null, 2, _ => ["x"]));

    // ---- Meshes ----

    /// <summary>
    /// A surface of 5x5 samples with a border of 1, so 3x3 interior samples and 2x2 cells over the tile's 10 m box,
    /// every sample <paramref name="p_Sample"/> (heights are the sample times 0.5).
    /// </summary>
    private static (TerrainSurface Surface, TerrainSurfaceTile Tile) Flat(ushort p_Sample)
    {
        var s_Tile = new TerrainSurfaceTile { MinX = 0, MinZ = 100, MaxX = 10, MaxZ = 110, Heights = Enumerable.Repeat(p_Sample, 25).ToArray() };
        var s_Surface = new TerrainSurface { SamplesPerSide = 5, BorderWidth = 1, WorldScaleY = 0.5f };
        s_Surface.Tiles.Add(s_Tile);
        return (s_Surface, s_Tile);
    }

    [Fact]
    public void BuildMesh_SpansTheTileWithTheInteriorSamples()
    {
        var (s_Surface, s_Tile) = Flat(8);

        var s_Mesh = LevelTerrain.BuildMesh(s_Surface, s_Tile, 1, null);

        Assert.Equal(9, s_Mesh.Vertices.Length);
        Assert.Equal(4 * 6, s_Mesh.Indices.Length);
        Assert.Equal(new Vector3(0, 4, 100), s_Mesh.Vertices[0].Position);
        Assert.Equal(new Vector3(10, 4, 110), s_Mesh.Vertices[^1].Position);
        Assert.Equal(new Vector3(5, 4, 100), s_Mesh.Vertices[1].Position);
        Assert.Equal(new Vector2(1, 1), s_Mesh.Vertices[^1].TexCoord);
        Assert.All(s_Mesh.Vertices, p_V => Assert.Equal(Vector3.UnitY, p_V.Normal));
    }

    [Fact]
    public void BuildMesh_FacesUp()
    {
        var (s_Surface, s_Tile) = Flat(8);
        var s_Mesh = LevelTerrain.BuildMesh(s_Surface, s_Tile, 1, null);

        for (var t = 0; t < s_Mesh.Indices.Length; t += 3)
        {
            var s_A = s_Mesh.Vertices[s_Mesh.Indices[t]].Position;
            var s_B = s_Mesh.Vertices[s_Mesh.Indices[t + 1]].Position;
            var s_C = s_Mesh.Vertices[s_Mesh.Indices[t + 2]].Position;
            Assert.True(Vector3.Cross(s_B - s_A, s_C - s_A).Y > 0);
        }
    }

    [Fact]
    public void BuildMesh_NormalsLeanAwayFromTheSlope()
    {
        // Rising along +X: each column one sample higher.
        var (s_Surface, s_Tile) = Flat(0);
        s_Tile.Heights = Enumerable.Range(0, 25).Select(p_I => (ushort)(10 + p_I % 5)).ToArray();

        var s_Normal = LevelTerrain.BuildMesh(s_Surface, s_Tile, 1, null).Vertices[4].Normal;

        Assert.True(s_Normal.X < 0);
        Assert.Equal(0, s_Normal.Z, 5);
    }

    [Fact]
    public void BuildMesh_LeavesOutWhatFinerTilesDraw()
    {
        var (s_Surface, s_Tile) = Flat(8);
        s_Tile.Excluded.Add([0, 100, 5, 105]);

        var s_Mesh = LevelTerrain.BuildMesh(s_Surface, s_Tile, 1, null);

        Assert.Equal(3 * 6, s_Mesh.Indices.Length);
    }

    [Fact]
    public void BuildMesh_ZeroIsAHoleOnlyInGroundAboveIt()
    {
        var (s_Surface, s_Tile) = Flat(8);
        s_Tile.Heights[3 * 5 + 3] = 0; // the last interior sample: a corner of one cell only

        Assert.Equal(3 * 6, LevelTerrain.BuildMesh(s_Surface, s_Tile, 1, null).Indices.Length);

        // At sea level zero is ground.
        var (s_Low, s_LowTile) = Flat(1);
        s_LowTile.Heights[3 * 5 + 3] = 0;
        Assert.Equal(4 * 6, LevelTerrain.BuildMesh(s_Low, s_LowTile, 1, null).Indices.Length);
    }

    [Fact]
    public void BuildMesh_TakesEveryNthSample()
    {
        var (s_Surface, s_Tile) = Flat(8);

        var s_Mesh = LevelTerrain.BuildMesh(s_Surface, s_Tile, 2, null);

        Assert.Equal(4, s_Mesh.Vertices.Length);
        Assert.Equal(6, s_Mesh.Indices.Length);
        Assert.Equal(new Vector3(10, 4, 110), s_Mesh.Vertices[^1].Position);
    }

    [Fact]
    public void Tiles_HaveAGreyAndAPaintedMeshOverTheSameVertices()
    {
        var (s_Surface, _) = Flat(8);
        var s_Library = new MeshTextureLibrary((_, _) => null);

        var s_Terrain = new LevelTerrain("t.streamingtree", s_Surface, [], s_Library.Get, (_, _, _) => null);

        var s_Tile = Assert.Single(s_Terrain.Tiles);
        Assert.False(s_Tile.Grey.HasMaterials);
        Assert.Same(s_Tile.Grey.Vertices, s_Tile.Painted.Vertices);
        var s_Texture = s_Tile.Painted.Parts.Single().Material!.Diffuse!;
        Assert.StartsWith(LevelTerrain.TexturePrefix, s_Texture.Name);
        Assert.Equal(1, s_Terrain.Stride);
        Assert.Equal(512, s_Terrain.TextureSize);

        var s_Image = s_Terrain.Paint(s_Texture.Name, default)!;
        Assert.Equal(512, s_Image.Width);
        Assert.Equal(10, s_Image.Mips.Count);
        Assert.ThrowsAny<Exception>(() => s_Terrain.Paint(LevelTerrain.TexturePrefix + "nope", default));
    }

    // ---- Painting ----

    [Fact]
    public void SampleMask_FullIsOne_SamplesAreCentredOnTheirCells()
    {
        // 4x4 samples with a border of 1: the interior 2x2 cover the box's two halves.
        var s_Mask = new TerrainLayerMask { MinX = 0, MinZ = 0, MaxX = 2, MaxZ = 2, Samples = new byte[16] };
        s_Mask.Samples[1 * 4 + 1] = 255;

        Assert.Equal(1, LevelTerrain.SampleMask(s_Mask, 0.5f, 0.5f, 4, 1), 3);
        Assert.Equal(0.5f, LevelTerrain.SampleMask(s_Mask, 1f, 0.5f, 4, 1), 3);
        Assert.Equal(0, LevelTerrain.SampleMask(s_Mask, 1.5f, 1.5f, 4, 1), 3);
        Assert.Equal(1, LevelTerrain.SampleMask(new TerrainLayerMask(), 7, 7, 4, 1));
    }

    private static TerrainLayerImage Solid(byte p_R, byte p_G, byte p_B) => new(1, 1, [p_R, p_G, p_B, 255]);

    private static TerrainLayerMask Covering(int p_Layer, float p_MinX, float p_MinZ, float p_MaxX, float p_MaxZ, byte? p_Weight = null) => new()
    {
        Layer = p_Layer, MinX = p_MinX, MinZ = p_MinZ, MaxX = p_MaxX, MaxZ = p_MaxZ,
        Samples = p_Weight is { } s_W ? Enumerable.Repeat(s_W, 16).ToArray() : null,
    };

    private static byte[] TexelAt(MeshTextureImage p_Image, int p_X, int p_Z) =>
        p_Image.Mips[0].AsSpan((p_Z * p_Image.Width + p_X) * 4, 4).ToArray();

    [Fact]
    public void PaintTile_LaysEachLayerOverTheOnesBelowByItsWeight()
    {
        var (s_Surface, s_Tile) = Flat(8);
        s_Surface.MaskSamplesPerSide = 4;
        var s_Node = new TerrainMaskNode { MinX = 0, MinZ = 100, MaxX = 10, MaxZ = 110 };
        s_Node.Layers.Add(Covering(0, 0, 100, 10, 110));
        s_Node.Layers.Add(Covering(1, 0, 100, 5, 110, 128));
        s_Surface.MaskNodes.Add(s_Node);

        var s_Image = LevelTerrain.PaintTile(s_Surface, s_Tile, 4, p_L => p_L == 0 ? Solid(200, 0, 0) : Solid(0, 0, 200));

        Assert.Equal(new byte[] { 200, 0, 0, 255 }, TexelAt(s_Image, 3, 1));
        Assert.Equal(new byte[] { 100, 0, 100, 255 }, TexelAt(s_Image, 0, 1), new ToleranceComparer(1));
    }

    [Fact]
    public void PaintTile_FinerNodesOverrideOnlyTheLayersTheyCarry()
    {
        var (s_Surface, s_Tile) = Flat(8);
        s_Surface.MaskSamplesPerSide = 4;
        var s_Coarse = new TerrainMaskNode { Level = 0, MinX = 0, MinZ = 100, MaxX = 10, MaxZ = 110 };
        s_Coarse.Layers.Add(Covering(0, 0, 100, 10, 110));
        s_Coarse.Layers.Add(Covering(1, 0, 100, 10, 110));
        // The finer node over the left half carries layer 1 only, and none of it.
        var s_Fine = new TerrainMaskNode { Level = 1, MinX = 0, MinZ = 100, MaxX = 5, MaxZ = 105 };
        s_Fine.Layers.Add(Covering(1, 0, 100, 5, 105, 0));
        s_Surface.MaskNodes.Add(s_Coarse);
        s_Surface.MaskNodes.Add(s_Fine);

        var s_Image = LevelTerrain.PaintTile(s_Surface, s_Tile, 4, p_L => p_L == 0 ? Solid(200, 0, 0) : Solid(0, 0, 200));

        // Under the finer node layer 1 is gone and layer 0 (from the coarse node) shows; elsewhere layer 1 covers it.
        Assert.Equal(new byte[] { 200, 0, 0, 255 }, TexelAt(s_Image, 0, 0));
        Assert.Equal(new byte[] { 0, 0, 200, 255 }, TexelAt(s_Image, 3, 3));
    }

    [Fact]
    public void PaintTile_LayersWithoutATextureStillShow()
    {
        var (s_Surface, s_Tile) = Flat(8);
        s_Surface.MaskSamplesPerSide = 4;
        var s_Node = new TerrainMaskNode { MinX = 0, MinZ = 100, MaxX = 10, MaxZ = 110 };
        s_Node.Layers.Add(Covering(3, 0, 100, 10, 110));
        s_Surface.MaskNodes.Add(s_Node);

        var s_Bare = LevelTerrain.PaintTile(new TerrainSurface { MaskSamplesPerSide = 4 }, s_Tile, 4, _ => null);
        var s_Painted = LevelTerrain.PaintTile(s_Surface, s_Tile, 4, _ => null);

        Assert.NotEqual(TexelAt(s_Bare, 1, 1), TexelAt(s_Painted, 1, 1));
    }

    private sealed class ToleranceComparer(int p_Tolerance) : IEqualityComparer<byte[]>
    {
        public bool Equals(byte[]? p_A, byte[]? p_B) =>
            p_A is not null && p_B is not null && p_A.Length == p_B.Length && p_A.Zip(p_B).All(p_P => System.Math.Abs(p_P.First - p_P.Second) <= p_Tolerance);

        public int GetHashCode(byte[] p_Value) => 0;
    }
}
