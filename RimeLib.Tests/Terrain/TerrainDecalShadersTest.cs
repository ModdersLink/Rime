using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Terrain.Frostbite2_0;
using RimeLib.Terrain.Resources;
using Xunit;

namespace RimeLib.Tests.Terrain;

/// <summary>Terrain decals drawn with a template's shaders or with their own.</summary>
public class TerrainDecalShadersTest
{
    private const string c_Road = "Levels/A/Shaders/SS_Road_SingleYellow_01";

    private static DecalBlock Block(string p_Shader) => new() { SurfaceShaderName = p_Shader, BoundingBox2 = [0, 0, 0, 128, 0, 128] };

    /// <summary>A template with one road, drawn far away as a 2d one.</summary>
    private static TerrainDecalsResource Template => new()
    {
        Geometry2d = new DecalGeometry { BlockCount = 1, Blocks = { Block("Levels/T/Shaders/Tarmac_Road_2D") } },
        Geometry3d = new DecalGeometry { BlockCount = 1, Blocks = { Block("Levels/T/Shaders/Tarmac_Road_3D") } },
        GeometryWater = new DecalGeometry(),
    };

    [Fact]
    public void AnOwnShaderIsKeptWithItsZOnlyOneAndHasNoCounterpart()
    {
        var s_Shaders = new TemplateDecalShaders(Template, [("", TemplateDecalShaders.Own)]);

        Assert.True(s_Shaders.KeepsOwn(c_Road));
        Assert.Equal((c_Road, "Z"), s_Shaders.Match(DecalGeometryKind.Decal3d, c_Road, "Z"));
        Assert.Null(s_Shaders.Counterpart2d(c_Road));
    }

    [Fact]
    public void TheFirstPatternThatMatchesChooses()
    {
        var s_Shaders = new TemplateDecalShaders(Template, [("yellow", ""), ("", TemplateDecalShaders.Own)]);

        Assert.False(s_Shaders.KeepsOwn(c_Road));
        Assert.Null(s_Shaders.Match(DecalGeometryKind.Decal3d, c_Road));
        Assert.Equal("Levels/A/Other", s_Shaders.Match(DecalGeometryKind.Decal2d, "Levels/A/Other")?.Shader);
    }

    [Fact]
    public void WithNothingChosenADecalTakesTheTemplatesShader()
    {
        var s_Shaders = new TemplateDecalShaders(Template);

        Assert.False(s_Shaders.KeepsOwn(c_Road));
        Assert.Equal("Levels/T/Shaders/Tarmac_Road_3D", s_Shaders.Match(DecalGeometryKind.Decal3d, c_Road)?.Shader);
        Assert.Equal("Levels/T/Shaders/Tarmac_Road_2D", s_Shaders.Counterpart2d("Levels/T/Shaders/Tarmac_Road_3D")?.Shader);
    }

    [Theory]
    [InlineData(true, new ushort[] { 0, 0, 0x3C00, 0x3800 })] // Which of the texture's lines it draws, and its opacity.
    [InlineData(false, new ushort[] { 0x3800, 0, 0, 0x3800 })] // The opacity where Frostbite 2's shaders read it.
    public void OnlyItsOwnShaderReadsADecalsMasks(bool p_Keeps, ushort[] p_Expected)
    {
        var s_Vertex = new MemoryStream();
        var s_Writer = new BinaryWriter(s_Vertex);
        for (var i = 0; i < 3; ++i)
        {
            for (var j = 0; j < 5; ++j)
                s_Writer.Write((float)j);
            foreach (var s_Mask in new ushort[] { 0, 0, 0x3C00, 0x3800 })
                s_Writer.Write(s_Mask);
        }

        var s_Block = Block(c_Road);
        (s_Block.PrimitiveCount, s_Block.VertexEnd) = (1, (uint)s_Vertex.Length);
        var s_Decals = new TerrainDecalsResource
        {
            Geometry2d = new DecalGeometry(),
            Geometry3d = new DecalGeometry { BlockCount = 1, Blocks = { s_Block }, Indices = new List<uint> { 0, 1, 2 }, VertexData = s_Vertex.ToArray() },
            GeometryWater = new DecalGeometry(),
        };

        var s_Converted = TemplateVisualTerrain.BlockGeometry(new RimeLib.Terrain.Frostbite2013_2.TerrainDecalsConverter(), EngineType.Frostbite2013_2,
            s_Decals.Geometry3d, s_Block, DecalGeometryKind.Decal3d, p_Keeps);

        Assert.Equal(3, s_Converted!.Value.Vertices.Count);
        Assert.All(s_Converted.Value.Vertices, p_V => Assert.Equal(p_Expected, p_V.UserMasks));
    }
}
