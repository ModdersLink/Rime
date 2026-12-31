using System.IO;
using System.IO.Compression;
using System.Linq;
using RimeLib.Frostbite.Codec;
using RimeLib.IO;
using Xunit;

namespace RimeLib.Tests.IO;

public class CodecRimeReaderTest
{
    [Fact]
    public void ZstandardBlocks_AreUnpacked()
    {
        var s_First = Enumerable.Range(0, 0x10000).Select(p_Index => (byte)(p_Index / 7)).ToArray();
        var s_Second = Enumerable.Range(0, 500).Select(p_Index => (byte)(p_Index / 100)).ToArray();

        using var s_Reader = new CodecRimeReader(new RimeReader(new MemoryStream([.. Block(s_First), .. Block(s_Second)], false)));

        Assert.Equal(s_First.Length + s_Second.Length, s_Reader.Length);
        Assert.Equal([.. s_First, .. s_Second], s_Reader.ReadBytes((int)s_Reader.Length));
    }

    [Fact]
    public void AZstandardBlockOfAnotherSize_IsAnError()
    {
        var s_Block = Block(new byte[500]);
        s_Block[3]--;

        using var s_Reader = new CodecRimeReader(new RimeReader(new MemoryStream(s_Block, false)));

        Assert.Throws<InvalidDataException>(() => s_Reader.ReadBytes((int)s_Reader.Length));
    }

    private static byte[] Block(byte[] p_Data)
    {
        var s_Packed = new byte[p_Data.Length + 0x100];
        Assert.True(ZstandardEncoder.TryCompress(p_Data, s_Packed, out var s_Size));

        Assert.True(new CodecHeader((uint)s_Size, (uint)p_Data.Length, CodecMethod.Zstd).Serialize(out var s_Header));
        return [.. s_Header, .. s_Packed[..s_Size]];
    }
}
