using System.IO;
using RimeLib.IO;
using RimeLib.Texture.Images;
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

        using var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);
        s_Header.Serialize(s_Writer);
        s_Writer.Write(new byte[p_First + p_Second]);

        var s_Image = ImageImport.DecodeDds(s_Stream.ToArray());
        Xunit.Assert.Equal(p_First, s_Image.MipSize(0));
        Xunit.Assert.Equal(p_Second, s_Image.MipSize(1));
    }
}
