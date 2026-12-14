using System.Linq;
using RimeLib.Texture.DDS;

namespace RimeLib.Tests.Texture;

/// <summary>The bytes of an uncompressed DDS's mipmaps, by the bit count it describes itself with.</summary>
public class DdsMipMapSizeTest
{
    [Xunit.Theory]
    [Xunit.InlineData(DDSFormatFlags.Luminance, 8u, 16u, 4u)]
    [Xunit.InlineData(DDSFormatFlags.Luminance, 16u, 32u, 8u)]
    [Xunit.InlineData(DDSFormatFlags.Rgb, 32u, 64u, 16u)]
    public void UncompressedSizesFollowTheBitCount(DDSFormatFlags p_Flags, uint p_Bits, uint p_First, uint p_Second)
    {
        var s_Header = new DDSHeader { Width = 4, Height = 4, MipMapCount = 2 };
        s_Header.PixelFormat.Flags = p_Flags;
        s_Header.PixelFormat.RGBBitCount = p_Bits;
        Xunit.Assert.Equal([p_First, p_Second], DDSUtils.CalculateMipMapSizes(s_Header).Take(2));
    }
}
