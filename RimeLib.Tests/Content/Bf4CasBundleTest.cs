using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2013_2.Building;
using RimeLib.Content.Frostbite2013_2.Frostbite.Bundles;
using RimeLib.Content.Frostbite2013_2.Frostbite.Chunks;
using RimeLib.Content.Frostbite2013_2.Frostbite.Sb;
using RimeLib.Content.Frostbite2013_2.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Codec;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using Xunit;

namespace RimeLib.Tests.Content;

/// <summary>What the manifest of a BF4 cas bundle says about content that the game's catalogs hold.</summary>
public sealed class Bf4CasBundleTest : IDisposable
{
    private const uint c_BlockSize = CodecSettings.MaxBlockSize;
    private static readonly GUID s_Id = new("0d439316-d698-f3af-cf2c-efa8dfd16f8b");

    private readonly string m_Path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
    private readonly Catalogs m_Catalogs = new();

    // Three blocks, the last one partial.
    private readonly byte[] m_Data = Noise(2 * CodecSettings.MaxBlockSize + 1000);

    public void Dispose() => File.Delete(m_Path + ".sb");

    [Theory]
    [InlineData(2 * c_BlockSize, 2)]
    [InlineData(2 * c_BlockSize + 100, 2)]
    [InlineData(c_BlockSize, 1)]
    [InlineData(500, 0)]
    public void ReferenceToASlice_HasTheRangeOfItsBlocks(uint p_LogicalOffset, int p_FirstBlock)
    {
        var s_Stored = Pack(m_Data);
        m_Catalogs.Add(s_Stored);

        // The meta beside a chunk of a non-cas bundle can be another chunk's, here one without a first mip.
        var s_Chunk = Build(Slice(s_Stored, p_LogicalOffset, (uint)m_Data.Length - p_LogicalOffset, null));

        Assert.Null(s_Chunk.InlineData);
        Assert.Equal(Sha1.FromData(s_Stored), s_Chunk.Hash);
        Assert.Equal(s_Stored.Length, s_Chunk.Size);
        Assert.Equal(BlockStart(s_Stored, p_FirstBlock), s_Chunk.RangeStart);
        Assert.Equal((uint)s_Stored.Length, s_Chunk.RangeEnd);
        Assert.Equal(p_LogicalOffset, s_Chunk.LogicalOffset);
        Assert.Equal((uint)m_Data.Length - p_LogicalOffset, s_Chunk.LogicalSize);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    public void ReferenceToAWholeChunk_HasARangeOnlyForATexture(int? p_FirstMip)
    {
        var s_Stored = Pack(m_Data);
        m_Catalogs.Add(s_Stored);

        var s_Chunk = Build(Slice(s_Stored, 0, (uint)m_Data.Length, p_FirstMip));

        Assert.Null(s_Chunk.InlineData);
        Assert.Equal(p_FirstMip == null ? null : 0u, s_Chunk.RangeStart);
        Assert.Equal(p_FirstMip == null ? null : (uint)s_Stored.Length, s_Chunk.RangeEnd);
    }

    [Fact]
    public void SliceThatEndsBeforeItsChunk_IsInline()
    {
        m_Catalogs.Add(Pack(m_Data));
        var s_Slice = m_Data[(int)c_BlockSize..(2 * (int)c_BlockSize)];
        File.WriteAllBytes(m_Path + ".sb", Pack(s_Slice));

        var s_Chunk = Build(Slice(Pack(m_Data), c_BlockSize, c_BlockSize, null));

        Assert.Equal(s_Slice, Unpack(s_Chunk.InlineData!));
        AssertWholeRange(s_Chunk);
        Assert.Equal(c_BlockSize, s_Chunk.LogicalOffset);
        Assert.Equal(c_BlockSize, s_Chunk.LogicalSize);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    public void WholeInlineChunk_HasARangeOnlyForATexture(int? p_FirstMip)
    {
        var s_Chunk = Build(new MemoryChunk(m_Data, DbObjectConverter.ToDbObject(Meta(p_FirstMip)), null));

        Assert.Equal(m_Data, Unpack(s_Chunk.InlineData!));
        if (p_FirstMip == null)
        {
            Assert.Null(s_Chunk.RangeStart);
            Assert.Null(s_Chunk.RangeEnd);
        }
        else
        {
            AssertWholeRange(s_Chunk);
        }
    }

    private static void AssertWholeRange(CasBundle.Chunk p_Chunk)
    {
        Assert.Equal(0u, p_Chunk.RangeStart);
        Assert.Equal((uint)p_Chunk.InlineData!.Length, p_Chunk.RangeEnd);
        Assert.Equal(p_Chunk.InlineData.Length, p_Chunk.Size);
        Assert.Equal(Sha1.FromData(p_Chunk.InlineData), p_Chunk.Hash);
    }

    private CasBundle.Chunk Build(IChunkObject p_Chunk) => Assert.Single(Build(p_B => p_B.WithChunk(s_Id, p_Chunk)).ChunkEntries!);

    private CasBundle Build(Action<BundleBuilder> p_Add)
    {
        var s_Builder = BundleBuilder.Create("win32/test");
        p_Add(s_Builder);
        return new CasBundleManifestBuilder(s_Builder.Build(), m_Catalogs).GetBundle();
    }

    /// <summary>A chunk as mounted from a non-cas bundle, which names it by the hash of the whole stored chunk.</summary>
    private ChunkVariant Slice(byte[] p_Stored, uint p_LogicalOffset, uint p_LogicalSize, int? p_FirstMip)
    {
        var s_Superbundle = new SuperbundleEntry("win32/test", m_Path, new TableOfContents<SuperbundleLayout>(new SuperbundleLayout()));
        var s_Bundle = (BundleManifest)RuntimeHelpers.GetUninitializedObject(typeof(BundleManifest));
        s_Bundle.ContainedBundle = new BundleInfo { Size = p_Stored.Length };
        var s_Entry = new BundleManifest.ChunkEntry(s_Id) { LogicalOffset = p_LogicalOffset, LogicalSize = p_LogicalSize };
        var s_Meta = Meta(p_FirstMip);
        return new ChunkVariant(new BundleChunkEntry(Sha1.FromData(p_Stored), s_Entry, 0, s_Superbundle, s_Bundle, s_Meta),
            p_LogicalOffset, p_LogicalSize, s_Meta, "win32/test", "win32/test");
    }

    private static ChunkEntry.ChunkMetaEntry Meta(int? p_FirstMip) =>
        new() { AssetNameHash = 1, Payload = new ChunkEntry.ChunkMetaPayload { FirstMip = p_FirstMip } };

    private static uint BlockStart(byte[] p_Stored, int p_Block)
    {
        using var s_Reader = new RimeReader(new MemoryStream(p_Stored, false));
        for (var i = 0; i < p_Block; i++)
            s_Reader.Seek(new CodecHeader(s_Reader).PackedSize, SeekOrigin.Current);
        return (uint)s_Reader.Position;
    }

    private static byte[] Noise(int p_Size)
    {
        var s_Data = new byte[p_Size];
        new Random(p_Size).NextBytes(s_Data);
        return s_Data;
    }

    private static byte[] Pack(byte[] p_Data)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new CodecRimeWriter(s_Stream, CodecSettings.Zlib))
            s_Writer.Write(p_Data);
        return s_Stream.ToArray();
    }

    private static byte[] Unpack(byte[] p_Stored)
    {
        using var s_Reader = new CodecRimeReader(new RimeReader(new MemoryStream(p_Stored, false)));
        return s_Reader.ReadBytes((int)s_Reader.Length);
    }

    private sealed class Catalogs : ICatalogReader
    {
        private readonly Dictionary<Sha1, byte[]> m_Entries = new();

        public void Add(byte[] p_Stored) => m_Entries[Sha1.FromData(p_Stored)] = p_Stored;

        public bool TryOpenCatalogEntry(Sha1 p_Hash, [NotNullWhen(true)] out RimeReader? p_Reader)
        {
            p_Reader = m_Entries.TryGetValue(p_Hash, out var s_Stored) ? new RimeReader(new MemoryStream(s_Stored, false)) : null;
            return p_Reader != null;
        }
    }
}
