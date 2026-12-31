using System.Linq;
using RimeLib.Texture.Images;
using Xunit;

namespace RimeLib.Tests.Texture
{
    public class TextureImageTest
    {
        private static TextureImage Image(TexturePixelFormat p_Format, int p_Width, int p_Height, int p_Mips, int p_Slices = 1) => new()
        {
            Kind = p_Slices > 1 ? TextureKind.Texture2DArray : TextureKind.Texture2D,
            Format = p_Format,
            Width = p_Width,
            Height = p_Height,
            Depth = p_Slices,
            SliceCount = p_Slices,
            MipCount = p_Mips,
        };

        [Theory]
        [InlineData(TexturePixelFormat.Dxt1, 256, 256, 32768)]
        [InlineData(TexturePixelFormat.Dxt1, 2, 1, 8)]
        [InlineData(TexturePixelFormat.Dxt5, 4, 4, 16)]
        [InlineData(TexturePixelFormat.Bc7, 1, 1, 16)]
        [InlineData(TexturePixelFormat.Argb8888, 3, 2, 24)]
        [InlineData(TexturePixelFormat.Rgb888, 1, 1, 3)]
        public void SurfacesAreWholeBlocksOrTexels(TexturePixelFormat p_Format, int p_Width, int p_Height, long p_Size)
        {
            Assert.Equal(p_Size, p_Format.SurfaceSize(p_Width, p_Height));
        }

        [Fact]
        public void PaddedRowsRoundUpToTheAlignment()
        {
            Assert.Equal(8, TexturePixelFormat.L8.SurfaceSize(2, 2, 4));
            Assert.Equal(4, TexturePixelFormat.L8.SurfaceSize(2, 1, 4));
            Assert.Equal(16, TexturePixelFormat.L8.SurfaceSize(4, 4, 4));
        }

        [Fact]
        public void ChainIsEveryLevelOfOneSlice()
        {
            var s_Image = Image(TexturePixelFormat.L8, 8, 8, 4, 2);
            Assert.Equal(64 + 16 + 4 + 1, s_Image.ChainSize());
            Assert.Equal(2 * (64 + 16 + 4 + 1), s_Image.DataSize());
            Assert.Equal(2 * (64 + 16 + 8 + 4), s_Image.DataSize(4));
        }

        [Fact]
        public void RealignedRowsComeBackAsTheyWere()
        {
            var s_Image = Image(TexturePixelFormat.L8, 8, 8, 4, 2);
            var s_Tight = Enumerable.Range(0, (int)s_Image.DataSize()).Select(p_I => (byte)p_I).ToArray();

            var s_Padded = s_Image.RealignRows(s_Tight, 1, 4);
            Assert.Equal(s_Image.DataSize(4), s_Padded.Length);

            // The 2x2 level's second row starts after its first row's padding.
            var s_Level2 = 64 + 16;
            Assert.Equal(s_Tight[s_Level2 + 2], s_Padded[s_Level2 + 4]);

            Assert.Equal(s_Tight, s_Image.RealignRows(s_Padded, 4, 1));
        }

        /// <summary>Hardline's header has eight bytes more than Battlefield 4's, which are kept.</summary>
        [Theory]
        [InlineData(128)]
        [InlineData(136)]
        public void AHeaderKeepsItsSize(int p_Size)
        {
            var s_Codec = new RimeLib.Texture.Frostbite2013_2.TextureCodec();
            var s_Header = new byte[p_Size];
            s_Codec.Encode(Image(TexturePixelFormat.Dxt1, 64, 64, 3), "a/texture").Header.CopyTo(s_Header, 0);
            if (p_Size > 128)
                s_Header[134] = 1;

            Assert.Equal(s_Header, s_Codec.Encode(s_Codec.Decode("a/texture", s_Header, []), "a/texture", s_Header).Header);
            Assert.Throws<System.IO.InvalidDataException>(() => { s_Codec.Decode("a/texture", s_Header[..^1], []); });
        }

        /// <summary>Games of one engine number the formats differently, as each adds its own between the others.</summary>
        [Theory]
        [InlineData("Warsaw", TexturePixelFormat.R9G9B9E5F, 42)]
        [InlineData("DAI", TexturePixelFormat.R9G9B9E5F, 54)]
        [InlineData("DAI", TexturePixelFormat.D24S8, 28)]
        [InlineData("Warsaw", TexturePixelFormat.Gr16, 24)]
        [InlineData("Jupiter", TexturePixelFormat.Gr16, 25, 8)]
        public void AFormatHasTheGamesNumber(string p_Game, TexturePixelFormat p_Format, int p_Number, int p_At = 12)
        {
            var s_Codec = new RimeLib.Texture.Frostbite2013_2.TextureCodec();
            s_Codec.UseGame(System.Reflection.Assembly.Load($"RimeLib.Serialization.{p_Game}"));
            var s_Header = s_Codec.Encode(Image(p_Format, 64, 64, 3), "a/texture").Header;
            Assert.Equal(p_Number, System.BitConverter.ToInt32(s_Header, p_At));
            Assert.Equal(p_Format, s_Codec.Decode("a/texture", s_Header, []).Format);
        }

        /// <summary>A name spelled in another way would leave its format out.</summary>
        [Theory]
        [InlineData("Warsaw")]
        [InlineData("Havana")]
        [InlineData("PVZGW1")]
        [InlineData("DAI")]
        public void AGameNamesEveryFormat(string p_Game)
        {
            var s_Codec = new RimeLib.Texture.Frostbite2013_2.TextureCodec();
            s_Codec.UseGame(System.Reflection.Assembly.Load($"RimeLib.Serialization.{p_Game}"));
            Assert.Empty(System.Enum.GetValues<TexturePixelFormat>().Except(s_Codec.Formats));
        }

        /// <summary>Need for Speed Rivals has all but one, and Frostbite 2's header, which starts with its version.</summary>
        [Fact]
        public void RivalsHasTheOlderHeader()
        {
            var s_Codec = new RimeLib.Texture.Frostbite2013_2.TextureCodec();
            s_Codec.UseGame(System.Reflection.Assembly.Load("RimeLib.Serialization.Jupiter"));
            Assert.Equal([TexturePixelFormat.R9G9B9E5F], System.Enum.GetValues<TexturePixelFormat>().Except(s_Codec.Formats));

            var s_Header = s_Codec.Encode(Image(TexturePixelFormat.Dxt1, 512, 256, 3), "a/texture").Header;
            Assert.Equal(128, s_Header.Length);
            Assert.Equal((10, 512, 256), (System.BitConverter.ToInt32(s_Header, 0), System.BitConverter.ToInt16(s_Header, 16), System.BitConverter.ToInt16(s_Header, 18)));
            // A header says itself which it is, whichever game is asked.
            var s_Other = new RimeLib.Texture.Frostbite2013_2.TextureCodec();
            Assert.Equal(s_Header, s_Other.Encode(s_Other.Decode("a/texture", s_Header, []), "a/texture", s_Header).Header);
        }

        [Fact]
        public void AlignedDataIsNotCopied()
        {
            var s_Image = Image(TexturePixelFormat.Dxt1, 64, 64, 3);
            var s_Data = new byte[s_Image.DataSize()];
            Assert.Same(s_Data, s_Image.RealignRows(s_Data, 1, 4));
        }
    }
}
