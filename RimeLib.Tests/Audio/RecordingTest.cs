using System;
using System.IO;
using System.Linq;
using RimeLib.Audio;
using RimeLib.Audio.EA.Audio;
using RimeLib.Audio.EA.Audio.Format1;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using Xunit;

namespace RimeLib.Tests.Audio;

public class RecordingTest
{
    private static Recording Tone(int p_Channels, int p_Length) =>
        new(p_Channels, 44100, Enumerable.Range(0, p_Channels * p_Length).Select(p_I => (short)(p_I * 37 % 65536 - 32768)).ToArray());

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    public void AWaveFileReadsBackTheSame(int p_Channels, bool p_Loops)
    {
        var s_Recording = Tone(p_Channels, 301) with { Loop = p_Loops ? (100, 200) : null };
        using var s_File = new MemoryStream();
        s_Recording.ToWave(s_File);

        // Other programs go by the size in the file.
        Assert.Equal(s_File.Length - 8, BitConverter.ToUInt32(s_File.ToArray(), 4));

        var s_Read = Recording.FromWave(new MemoryStream(s_File.ToArray()));
        Assert.Equal((s_Recording.Channels, s_Recording.SampleRate, s_Recording.Loop), (s_Read.Channels, s_Read.SampleRate, s_Read.Loop));
        Assert.Equal(s_Recording.Samples, s_Read.Samples);
    }

    [Fact]
    public void DecodesXasByChannelUpToItsLastSample()
    {
        // Two blocks for each channel, of which the second holds two samples. Zero filters and zero steps leave the first
        // two samples of each part, which the block stores as they are.
        var s_Data = Segment(SndPlayerCodec.XaSeekable1, 2, 130, p_Writer =>
        {
            foreach (var s_Value in new short[] { 0x100, 0x200, 0x300, 0x400 })
            {
                for (var i = 0; i < 8; i++)
                {
                    p_Writer.Write((byte)0);
                    p_Writer.Write((byte)(s_Value >> 8));
                }
                p_Writer.Write(new byte[60]);
            }
        });

        var s_Read = SoundSegment.Decode(s_Data);

        Assert.Equal((2, 130), (s_Read.Channels, s_Read.Length));
        short[] s_Start = [0x100, 0x200, 0x100, 0x200, 0, 0];
        Assert.Equal(s_Start, s_Read.Samples[..6]);
        Assert.Equal(s_Start, s_Read.Samples[(32 * 2)..(32 * 2 + 6)]);
        Assert.Equal(new short[] { 0x300, 0x400, 0x300, 0x400 }, s_Read.Samples[(128 * 2)..]);
    }

    [Fact]
    public void NamesACodecItCannotDecode()
    {
        var s_Error = Assert.Throws<InvalidDataException>(() => SoundSegment.Decode(Segment(SndPlayerCodec.EaSpeex, 1, 1, p_Writer => p_Writer.Write(0))));
        Assert.Contains("EaSpeex", s_Error.Message);
    }

    private static byte[] Segment(SndPlayerCodec p_Codec, uint p_Channels, uint p_Samples, Action<RimeWriter> p_Write)
    {
        using var s_Block = new MemoryStream();
        using var s_BlockWriter = new RimeWriter(s_Block);
        p_Write(s_BlockWriter);
        new SndPlayerAssetHeader { Decoder = p_Codec, NumChannels = p_Channels, SampleRate = 48000, NumSamples = p_Samples }.Serialize(out var s_Header);

        using var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream, Endianness.BigEndian);
        new ChunkHeader { Type = ChunkType.Header, TotalSize = (uint)(4 + s_Header!.Length) }.Serialize(s_Writer);
        s_Writer.Write(s_Header);
        new ChunkHeader { Type = ChunkType.Data, TotalSize = (uint)(8 + s_Block.Length) }.Serialize(s_Writer);
        s_Writer.Write(p_Samples);
        s_Writer.Write(s_Block.ToArray());
        new ChunkHeader { Type = ChunkType.End, TotalSize = 4 }.Serialize(s_Writer);
        return s_Stream.ToArray();
    }
}
