using System.Numerics;
using RimeLib.Frostbite;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Frostbite2_0.Authoring;
using Xunit;

namespace RimeLib.Tests.Building;

public class GroundImportTest
{
    [Fact]
    public void ARoadStaysInItsStripAndCoversAsMuchAsInTheSource()
    {
        ImportedDecalVertex Vertex(float p_Across, float p_Opacity) => new(Vector3.Zero, new Vector2(p_Across, 7), p_Opacity);

        var s_Left = GroundImport.OnRoads(Vertex(0, 0.64f), 1, 4);
        var s_Right = GroundImport.OnRoads(Vertex(1.2f, -0.1f), 1, 4);

        Assert.InRange(s_Left.TexCoord.X, 0.25f, 0.27f);
        Assert.InRange(s_Right.TexCoord.X, 0.48f, 0.5f);
        Assert.Equal(7, s_Left.TexCoord.Y);
        // The shader squares it.
        Assert.Equal(0.8f, s_Left.Masks.X, 5);
        Assert.Equal(0, s_Right.Masks.X);
    }

    [Fact]
    public void GrassGetsNoMoreThanTheBrightnessOfTheSource()
    {
        var (s_Drawn, s_Target) = (new Vector3(0.2f, 0.2f, 0.1f), new Vector3(0.05f, 0.1f, 0.05f));

        Assert.Equal(new Vector3(0.25f, 0.5f, 0.5f), GroundImport.GrowthFactor(s_Drawn, s_Target, false));
        var s_Grey = GroundImport.GrowthFactor(s_Drawn, s_Target, true);
        Assert.Equal(s_Grey.X, s_Grey.Z);
        Assert.InRange(s_Grey.Y, 0.25f, 0.5f);
    }

    [Theory]
    [InlineData("Desert_Plant", true, 0.1f, "mp_subway_grass_02_mesh")]
    [InlineData("Desert_Plant", true, 0.8f, "mp_subway_grass_01_mesh")]
    [InlineData("Snow_Grass", true, 0.8f, "mp_subway_grass_01_mesh")]
    [InlineData("Wild_Grass", false, 0.8f, "mp_012_desertgrass_01_mesh")]
    [InlineData("Fern", false, 0.8f, "mp_012_desertbush_01_mesh")]
    [InlineData("Brick_Pile", true, 0.1f, "mp_012_desertrock_03_mesh")]
    [InlineData("Paper", true, 0.1f, null)]
    public void WhatIsGreyInTheSourceTakesTheColourOfTheGround(string p_Name, bool p_IsGroundColored, float p_Height, string? p_Mesh) =>
        Assert.Equal(p_Mesh, GroundImport.For(new ImportedGrowth(p_Name, 1, 0, 1, 1, 1) { IsGroundColored = p_IsGroundColored, Height = p_Height }, Vector3.One)?.Mesh.Split('/')[^1]);

    [Theory]
    // Green grass on green and on red ground, and dry grass.
    [InlineData(0.04f, 0.06f, 0.02f, 0.05f, 0.08f, 0.03f, "mp_subway_grass_01_mesh")]
    [InlineData(0.04f, 0.06f, 0.02f, 0.2f, 0.05f, 0.03f, "mp_012_desertgrass_01_mesh")]
    [InlineData(0.25f, 0.21f, 0.13f, 0.05f, 0.08f, 0.03f, "mp_012_desertgrass_01_mesh")]
    public void GrassIsOfTheKindWithTheNearerHue(float p_Red, float p_Green, float p_Blue, float p_GroundRed, float p_GroundGreen, float p_GroundBlue, string p_Mesh) =>
        Assert.EndsWith(p_Mesh, GroundImport.For(new ImportedGrowth("Wild_Grass", 1, 0, 1, 1, 1) { Color = new Vector3(p_Red, p_Green, p_Blue) }, new Vector3(p_GroundRed, p_GroundGreen, p_GroundBlue))!.Mesh);

    [Fact]
    public void ALayerWithPlantsOfItsOwnGetsAKindThatIsFree()
    {
        const GroundKind c_Base = GroundKind.Base, c_Loose = GroundKind.Loose, c_Grass = GroundKind.Grass, c_Rock = GroundKind.Rock;
        float[] s_Grass = [1, 0], s_Leaves = [0, 1], s_None = [0, 0];

        // Dirt without plants, the forest whose leaves would be nowhere, and a smaller part of the forest.
        Assert.Equal([c_Base, c_Loose, c_Grass, c_Grass, c_Rock], GroundImport.Kinds([c_Base, c_Loose, c_Loose, c_Loose, c_Rock], [60, 20, 5, 1, 14], [s_Grass, s_None, s_Leaves, s_Leaves, s_None]));
        // The plants of the most used layer would be on the others too.
        Assert.Equal([c_Base, c_Grass, c_Loose], GroundImport.Kinds([c_Base, c_Loose, c_Loose], [60, 20, 10], [s_None, s_Leaves, s_None]));
        // Nothing is wrong, and no kind is free.
        Assert.Equal([c_Base, c_Loose, c_Loose], GroundImport.Kinds([c_Base, c_Loose, c_Loose], [60, 20, 10], [s_Grass, s_None, s_None]));
        Assert.Equal([c_Base, c_Loose, c_Loose, c_Grass], GroundImport.Kinds([c_Base, c_Loose, c_Loose, c_Grass], [60, 20, 10, 1], [s_None, s_None, s_Leaves, s_Grass]));
    }

    [Fact]
    public void TheLayerOfThePlayedAreaComesBeforeTheOneOfTheHorizon()
    {
        (double, double)[] s_Totals = [(0, 740), (40, 100), (10, 20), (0, 30)];

        Assert.Equal(1, GroundImport.MostUsed(s_Totals, _ => true));
        Assert.Equal(0, GroundImport.MostUsed(s_Totals, i => i is 0 or 3));
        Assert.Equal(-1, GroundImport.MostUsed(s_Totals, _ => false));
    }

    [Fact]
    public void AScaledTextureKeepsItsHolesInEachLevel()
    {
        var s_Image = new TextureImage { Kind = TextureKind.Texture2D, Format = TexturePixelFormat.Argb8888, Width = 8, Height = 8, Data = new byte[8 * 8 * 4] };
        for (var i = 0; i < 64; i++)
            (s_Image.Data[4 * i], s_Image.Data[4 * i + 1], s_Image.Data[4 * i + 2], s_Image.Data[4 * i + 3]) = (200, 100, 40, (byte)(i % 8 < 4 ? 255 : 0));
        ImageImport.GenerateMips(s_Image);

        var s_Scaled = GroundImport.Scaled(s_Image, new Vector3(0.5f, 1, 2));

        Assert.Equal(s_Image.MipCount, s_Scaled.MipCount);
        for (var s_Level = 0; s_Level < s_Image.MipCount; s_Level++)
        {
            var (s_Before, s_After) = (TextureTexels.Decode(s_Image, s_Level)!, TextureTexels.Decode(s_Scaled, s_Level)!);
            Assert.InRange(s_After[0], 92, 108);
            Assert.InRange(s_After[1], 96, 104);
            Assert.InRange(s_After[2], 72, 88);
            Assert.InRange(s_After[3], s_Before[3] - 1, s_Before[3] + 1);
        }
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(0.0061f, 0.2f)]
    [InlineData(5f, 1f)]
    [InlineData(null, 1f)]
    public void WhatIsCutOutIsAsShinyAsInItsSource(float? p_Shine, float p_Scale) => Assert.Equal(p_Scale, LevelImport.SpecularScale(p_Shine), 1e-3f);
}
