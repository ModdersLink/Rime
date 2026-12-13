using RimeLib.Editor.AssetData;
using RimeLib.Texture.Images;
using Xunit;

namespace RimeLib.Tests.Editor;

public sealed class TexelDisplayTest
{
    // One Argb8888 texel stored BGRA: red 200, green 100, blue 50, alpha 128.
    private static DecodedTexels Colour() => TexelDecoder.Decode(TexturePixelFormat.Argb8888, 1, 1, [50, 100, 200, 128]);

    [Fact]
    public void ToBgra_AllChannels_PremultipliesAlpha()
    {
        var s_Pixels = TexelDisplay.ToBgra(Colour(), new TexelDisplayOptions());

        // 128/255 alpha: each channel times ~0.502.
        Assert.Equal(new byte[] { 25, 50, 100, 128 }, s_Pixels);
    }

    [Fact]
    public void ToBgra_Opaque_IgnoresAlpha()
    {
        var s_Pixels = TexelDisplay.ToBgra(Colour(), new TexelDisplayOptions { AlphaMode = TexelAlphaMode.Opaque });
        Assert.Equal(new byte[] { 50, 100, 200, 255 }, s_Pixels);
    }

    [Fact]
    public void ToBgra_UntickedChannels_AreBlack()
    {
        var s_Pixels = TexelDisplay.ToBgra(Colour(), new TexelDisplayOptions { Green = false, Alpha = false });
        Assert.Equal(new byte[] { 50, 0, 200, 255 }, s_Pixels);
    }

    [Fact]
    public void ToBgra_OneChannel_ShowsItAsGrey()
    {
        var s_Green = TexelDisplay.ToBgra(Colour(), new TexelDisplayOptions { Red = false, Blue = false, Alpha = false });
        Assert.Equal(new byte[] { 100, 100, 100, 255 }, s_Green);

        var s_Alpha = TexelDisplay.ToBgra(Colour(), new TexelDisplayOptions { Red = false, Green = false, Blue = false });
        Assert.Equal(new byte[] { 128, 128, 128, 255 }, s_Alpha);
    }

    [Fact]
    public void ToBgra_RedOnlyFormat_IsGrey()
    {
        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.L8, 1, 1, [77]);
        Assert.Equal(new byte[] { 77, 77, 77, 255 }, TexelDisplay.ToBgra(s_Texels, new TexelDisplayOptions()));
    }

    [Fact]
    public void ToBgra_RangeAndExposure_Remap()
    {
        // R32F 4.0 in a 0..8 range is 0.5; one stop of exposure doubles it.
        var s_Texels = TexelDecoder.Decode(TexturePixelFormat.R32F, 1, 1, System.BitConverter.GetBytes(4f));

        Assert.Equal(128, TexelDisplay.ToBgra(s_Texels, new TexelDisplayOptions { Max = 8 })[0]);
        Assert.Equal(255, TexelDisplay.ToBgra(s_Texels, new TexelDisplayOptions { Max = 8, Exposure = 1 })[0]);
    }

    [Fact]
    public void MeasureRange_IgnoresStencilAndNonFinite()
    {
        // D32FS8: depth 0.25 and 0.75, stencil 200.
        byte[] s_Data = [.. System.BitConverter.GetBytes(0.25f), 200, 0, 0, 0, .. System.BitConverter.GetBytes(0.75f), 200, 0, 0, 0];
        Assert.Equal((0.25f, 0.75f), TexelDisplay.MeasureRange(TexelDecoder.Decode(TexturePixelFormat.D32FS8, 2, 1, s_Data)));

        byte[] s_Floats = [.. System.BitConverter.GetBytes(float.PositiveInfinity), .. System.BitConverter.GetBytes(3f)];
        Assert.Equal((3f, 4f), TexelDisplay.MeasureRange(TexelDecoder.Decode(TexturePixelFormat.R32F, 2, 1, s_Floats)));
    }

    [Fact]
    public void DefaultRange_ByValueKind()
    {
        Assert.Equal((0f, 1f), TexelDisplay.DefaultRange(Colour()));
        Assert.Equal((-1f, 1f), TexelDisplay.DefaultRange(TexelDecoder.Decode(TexturePixelFormat.Abgr16Snorm, 1, 1, new byte[8])));
    }
}
