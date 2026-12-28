using System;
using System.IO;
using System.Linq;
using RimeLib.Content.Frostbite2013_2.Frostbite.Patch;
using RimeLib.Content.Frostbite2013_2.IO;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Codec;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using Xunit;

namespace RimeLib.Tests.IO;

/// <summary>A bundle of Battlefield 4 read with its patch applied.</summary>
public class PatchedBundleTest
{
    private static readonly byte[] s_Kept = Block(1), s_Removed = Block(2), s_Last = Block(3), s_New = Block(4), s_Mixed = Block(5), s_Edited = Block(6), s_Part = Block(7)[..700];

    /// <summary>A reader that knows from an earlier one where the patch puts what reads the same anywhere in the bundle.</summary>
    [Fact]
    public void AReaderWithAnIndexReadsTheSame()
    {
        var s_Base = Stream(p_Writer => p_Writer.Write(4u), [9, 9, 9, 9], Stored(s_Kept), Stored(s_Removed), Stored(s_Mixed), Stored(s_Edited), Stored(s_Last));
        var s_Entries = Join(Operation(PatchEntryOpType.None, 1), Operation(PatchEntryOpType.Remove, 1), Operation(PatchEntryOpType.New, 1), Stored(s_New),
            // 700 bytes in the place of 200, and three in the place of two, twice.
            Operation(PatchEntryOpType.CompressedSegment, 1), Data(new PatchCompressedSegment { UncompressedOffset = 100, UncompressedSize = 200 }), Stored(s_Part),
            Operation(PatchEntryOpType.DecompressedSegment, 14), [1001 >> 8, 1001 & 255], [0, 10, 2, 3, 1, 2, 3], [3, 0, 2, 3, 4, 5, 6]);
        var s_Manifest = Stream(p_Writer => p_Writer.Write(3u), Data(new PatchManifestOperation { OperationOpType = PatchManifestOpType.Insert, OperationLength = 3 }), [5, 6, 7]);
        var s_Patch = Join(Data(new PatchManifest { Version = 1, ManifestPatchSize = (uint)s_Manifest.Length, EntryPatchSize = (uint)s_Entries.Length }), s_Manifest, s_Entries);
        RimePatchReader Open(RimePatchReader.Index? p_Index) => new(new RimeReader(new MemoryStream(s_Base), Endianness.BigEndian), new RimeReader(new MemoryStream(s_Patch), Endianness.BigEndian), Endianness.BigEndian, p_Index);

        // What nothing says anything of at the end of the bundle stays.
        var s_Expected = Join(s_Kept, s_New, s_Mixed[..100], s_Part, s_Mixed[300..], s_Edited[..10], [1, 2, 3], s_Edited[12..768], [4, 5, 6], s_Edited[770..], s_Last);
        using var s_Whole = Open(null);
        Assert.Equal(7 + s_Expected.Length, s_Whole.Length);
        Assert.Equal(s_Expected, s_Whole.ReadBytes((int)s_Whole.Length)[7..]);

        var s_Index = s_Whole.GetIndex();
        foreach (var s_At in Enumerable.Range(0, s_Expected.Length / 250).Select(p_I => p_I * 250).Reverse())
        {
            using var s_Reader = Open(s_Index);
            Assert.Equal(s_Whole.Length, s_Reader.Length);
            s_Reader.Seek(7 + s_At, SeekOrigin.Begin);
            var s_Count = System.Math.Min(700, s_Expected.Length - s_At);
            Assert.Equal(s_Expected[s_At..(s_At + s_Count)], s_Reader.ReadBytes(s_Count));
        }
    }

    private static byte[] Block(int p_Seed)
    {
        var s_Data = new byte[1000];
        new Random(p_Seed).NextBytes(s_Data);
        Array.Clear(s_Data, 0, 600);
        return s_Data;
    }

    private static byte[] Join(params byte[][] p_Parts) => p_Parts.SelectMany(p_P => p_P).ToArray();

    private static byte[] Stream(Action<RimeWriter> p_Head, params byte[][] p_Parts)
    {
        var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream, Endianness.BigEndian);
        p_Head(s_Writer);
        return Join(s_Stream.ToArray(), Join(p_Parts));
    }

    private static byte[] Stored(byte[] p_Data)
    {
        var s_Stream = new MemoryStream();
        using var s_Writer = new CodecRimeWriter(s_Stream, new CodecSettings { Method = CodecMethod.Zlib, BlockSize = p_Data.Length });
        s_Writer.Write(p_Data);
        s_Writer.Flush();
        return s_Stream.ToArray();
    }

    private static byte[] Operation(PatchEntryOpType p_Type, uint p_Length) => Data(new PatchEntryOperation { OperationType = p_Type, OperationLength = p_Length });

    private static byte[] Data(IFbSerializable p_Object) => p_Object.Serialize(out var s_Data) ? s_Data : throw new InvalidOperationException();
}
