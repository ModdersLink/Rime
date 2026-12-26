using System.Linq;
using RimeLib.Texture.Images;
using Xunit;

namespace RimeLib.Tests.Texture;

public class TextureMipsTest
{
    [Fact]
    public void ALargeTextureLosesItsFirstMips()
    {
        var s_Image = new TextureImage { Kind = TextureKind.Texture2D, Format = TexturePixelFormat.Dxt1, Width = 64, Height = 16, MipCount = 7, MipBaseIndex = 2 };
        s_Image.Data = Enumerable.Range(0, (int)s_Image.DataSize()).Select(i => (byte)i).ToArray();

        Assert.Equal(0, s_Image.LargeMips(0));
        Assert.Equal(0, s_Image.LargeMips(64));
        Assert.Equal(1, s_Image.LargeMips(32));
        var s_Small = s_Image.WithoutMips(s_Image.LargeMips(16));

        Assert.Equal((16, 4, 5, 0), (s_Small.Width, s_Small.Height, s_Small.MipCount, s_Small.MipBaseIndex));
        Assert.Equal(s_Small.DataSize(), s_Small.Data.Length);
        Assert.Equal(s_Image.Data[^s_Small.Data.Length..], s_Small.Data);
        Assert.Equal(64, s_Image.Width);
    }
}
