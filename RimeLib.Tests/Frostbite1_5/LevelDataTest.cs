using System;
using System.Buffers.Binary;
using RimeLib.Terrain.Frostbite1_5;
using RimeLib.Terrain.Resources;
using RimeLib.Texture.Frostbite1_5;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;
using Xunit;

namespace RimeLib.Tests.Frostbite1_5;

public class LevelDataTest
{
    /// <summary>A slope along x from 10 to 40 metres, in cells of two metres.</summary>
    private static Heightfield Slope()
    {
        const int c_Side = 4, c_Header = 0x31;
        var s_Data = new byte[c_Header + 2 * c_Side * c_Side];
        float[] s_Bounds = [-4, 10, -4, 4, 40, 4];
        for (var i = 0; i < s_Bounds.Length; i++)
            BinaryPrimitives.WriteSingleLittleEndian(s_Data.AsSpan(4 * i), s_Bounds[i]);
        BinaryPrimitives.WriteInt32LittleEndian(s_Data.AsSpan(24), c_Side);
        for (var i = 0; i < c_Side * c_Side; i++)
            BinaryPrimitives.WriteUInt16LittleEndian(s_Data.AsSpan(c_Header + 2 * i), (ushort)(i % c_Side * (ushort.MaxValue / 3)));
        return new Heightfield(s_Data);
    }

    [Fact]
    public void HeightfieldIsLinearBetweenItsSamples()
    {
        var s_Field = Slope();
        Assert.Equal(2, s_Field.Spacing);
        Assert.Equal(10, s_Field.HeightAt(-4, 0), 3);
        Assert.Equal(15, s_Field.HeightAt(-3, 1), 3);
        Assert.Equal(40, s_Field.HeightAt(100, 0), 3);
    }

    [Fact]
    public void TerrainTakesTheHeightsOfTheSource()
    {
        var s_Map = new TerrainHeightmap { Width = 3, Height = 2, MinX = -4, MinZ = 0, Spacing = 2, HeightScale = 0.5f, Samples = new ushort[6] };
        LevelTerrain.SetHeights(s_Map, Slope().HeightAt);
        Assert.Equal([20, 40, 60, 20, 40, 60], s_Map.Samples);
        LevelTerrain.SetHeights(s_Map, (_, _) => -1);
        Assert.All(s_Map.Samples, p_Sample => Assert.Equal(0, p_Sample));
    }

    [Fact]
    public void RawTexelsHaveRedFirst()
    {
        var s_Data = new byte[0x5C + 4];
        foreach (var (s_Offset, s_Value) in new[] { (0, 3), (8, 9), (0xC, 1), (0x10, 1), (0x14, 1), (0x1C, 1), (0x20, 4) })
            BinaryPrimitives.WriteInt32LittleEndian(s_Data.AsSpan(s_Offset), s_Value);
        byte[] s_BlueFirst = [1, 2, 3, 4];
        s_BlueFirst.CopyTo(s_Data, 0x5C);

        var s_Image = TextureFile.Read("a", s_Data);
        Assert.Equal(TextureOptions.SrgbGamma, s_Image.Options);
        Assert.Equal([3, 2, 1, 4], TextureTexels.Decode(s_Image, 0)!);
    }

    [Fact]
    public void DecodesTheAlphaOfDxt3()
    {
        // A red block whose first two texels have the alphas 1 and 15 of 15.
        var s_Image = new TextureImage { Format = TexturePixelFormat.Dxt3, Width = 4, Height = 4, Data = [0xF1, 0, 0, 0, 0, 0, 0, 0, 0, 0xF8, 0, 0xF8, 0, 0, 0, 0] };
        var s_Texels = TextureTexels.Decode(s_Image, 0)!;
        Assert.Equal([255, 0, 0, 17, 255, 0, 0, 255, 255, 0, 0, 0], s_Texels[..12]);
    }
}
