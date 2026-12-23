using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using RimeLib.IO;
using Xunit;

namespace RimeLib.Tests.IO;

public class SpooledBytesTest
{
    private static byte[] Data(int p_Size, int p_Seed)
    {
        var s_Data = new byte[p_Size];
        new Random(p_Seed).NextBytes(s_Data);
        return s_Data;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    [InlineData(32 << 10)]
    [InlineData(1_000_003)]
    [InlineData(70 << 20)]
    public void GivesBackWhatItWasGiven(int p_Size)
    {
        var s_Data = Data(p_Size, p_Size);
        Assert.True(s_Data.AsSpan().SequenceEqual(new SpooledBytes(s_Data).ToArray()));

        using var s_Stream = new MemoryStream(s_Data.Concat(new byte[10]).ToArray());
        var s_FromStream = new SpooledBytes(s_Stream, p_Size);
        Assert.Equal(p_Size, s_FromStream.Length);
        Assert.Equal(p_Size, s_Stream.Position);
        Assert.True(s_Data.AsSpan().SequenceEqual(s_FromStream.ToArray()));
    }

    [Fact]
    public void ReadsPartsOfManyAtOnce()
    {
        var s_All = Enumerable.Range(0, 64).Select(i => Data(200_000 + i, i)).ToArray();
        var s_Kept = new SpooledBytes[s_All.Length];
        Parallel.For(0, s_All.Length, i => s_Kept[i] = new SpooledBytes(s_All[i]));
        GC.Collect();
        GC.WaitForPendingFinalizers();
        Parallel.For(0, s_All.Length, i =>
        {
            using var s_Reader = new RimeReader(s_Kept[i].Open(1000 + i, 150_000));
            Assert.True(s_All[i].AsSpan(1000 + i, 150_000).SequenceEqual(s_Reader.ReadBytes(150_000)));
        });
        Assert.Throws<ArgumentOutOfRangeException>(() => s_Kept[0].Open(100_000, 100_001));
    }

    [Fact]
    public void ReportsAStreamThatEndsEarly() =>
        Assert.Throws<EndOfStreamException>(() => new SpooledBytes(new MemoryStream(new byte[50_000]), 60_000));
}
