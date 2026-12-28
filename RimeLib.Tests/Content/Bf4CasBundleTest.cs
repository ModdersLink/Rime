using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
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
    private static readonly Sha1 s_BaseHash = Sha1.FromData([1]);
    private static readonly Sha1 s_DeltaHash = Sha1.FromData([2]);

    private readonly string m_Path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
    private readonly Catalogs m_Catalogs = new();

    // Three blocks, the last one partial.
    private readonly byte[] m_Data = Noise(2 * CodecSettings.MaxBlockSize + 1000);

    public void Dispose()
    {
        CasBundleManifestBuilder.InlinePatched = false;
        File.Delete(m_Path + ".sb");
    }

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

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void PatchedEntry_IsCopiedWithItsPatch(int p_PatchType)
    {
        m_Catalogs.Add(Pack(m_Data));

        var s_Bundle = BuildPatched(p_PatchType);

        IPatchableEntry[] s_Entries = [s_Bundle.EbxEntries.Single(), s_Bundle.ResourceEntries.Single(), s_Bundle.ChunkEntries!.Single()];
        Assert.All(s_Entries, p_Entry =>
        {
            Assert.Equal(p_PatchType, p_Entry.CasPatchType);
            Assert.Equal(s_BaseHash, p_Entry.BaseHash);
            Assert.Equal(s_DeltaHash, p_Entry.DeltaHash);
        });
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(1, false)]
    [InlineData(2, false)]
    public void InlinePatched_RefersToTheResultIfACatalogHasIt(int p_PatchType, bool p_Catalogued)
    {
        var s_Stored = Pack(m_Data);
        if (p_Catalogued)
            m_Catalogs.Add(s_Stored);
        CasBundleManifestBuilder.InlinePatched = true;

        var s_Bundle = BuildPatched(p_PatchType);

        var s_Ebx = s_Bundle.EbxEntries.Single();
        var s_Resource = s_Bundle.ResourceEntries.Single();
        var s_Chunk = s_Bundle.ChunkEntries!.Single();
        Assert.All(new IPatchableEntry[] { s_Ebx, s_Resource, s_Chunk }, p_Entry =>
        {
            Assert.Null(p_Entry.CasPatchType);
            Assert.Null(p_Entry.BaseHash);
            Assert.Null(p_Entry.DeltaIndex);
            Assert.Null(p_Entry.DeltaHash);
        });
        Assert.All(new[] { (s_Ebx.Hash, s_Ebx.Size, s_Ebx.InlineData), (s_Resource.Hash, s_Resource.Size, s_Resource.InlineData), (s_Chunk.Hash, s_Chunk.Size, s_Chunk.InlineData) }, p_Entry =>
        {
            if (p_Catalogued)
            {
                Assert.Null(p_Entry.InlineData);
                Assert.Equal(Sha1.FromData(s_Stored), p_Entry.Hash);
                Assert.Equal(s_Stored.Length, p_Entry.Size);
            }
            else
            {
                Assert.Equal(m_Data, Unpack(p_Entry.InlineData!));
                Assert.Equal(Sha1.FromData(p_Entry.InlineData!), p_Entry.Hash);
            }
        });
        Assert.Equal(m_Data.Length, s_Ebx.OriginalSize);
        Assert.Equal(m_Data.Length, s_Resource.OriginalSize);
        Assert.Equal((uint)m_Data.Length, s_Chunk.LogicalSize);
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

    /// <summary>A bundle with an entry of each kind as mounted from a cas bundle of the patch, named by the hash of the patched result.</summary>
    private CasBundle BuildPatched(int p_PatchType)
    {
        var s_Stored = Pack(m_Data);
        var s_Hash = Sha1.FromData(s_Stored);
        InlineReadable Readable(IPatchableEntry p_Entry) => new(s_Stored, s_Hash, true, p_Entry);

        var s_Ebx = new CasBundle.Ebx { Hash = s_Hash, CasPatchType = p_PatchType, BaseHash = s_BaseHash, DeltaHash = s_DeltaHash };
        var s_Resource = new CasBundle.Resource { Hash = s_Hash, CasPatchType = p_PatchType, BaseHash = s_BaseHash, DeltaHash = s_DeltaHash };
        var s_Chunk = new CasBundle.Chunk { Id = s_Id, Hash = s_Hash, CasPatchType = p_PatchType, BaseHash = s_BaseHash, DeltaHash = s_DeltaHash };
        return Build(p_B => p_B
            .WithPartition("a", new ObjectVariant(Readable(s_Ebx), "win32/test", "win32/test"))
            .WithResource("a", new ResourceVariant(Readable(s_Resource), ResourceType.DxTexture, [], 1ul, "win32/test", "win32/test"))
            .WithChunk(s_Id, new ChunkVariant(Readable(s_Chunk), 0, (uint)m_Data.Length, Meta(null), "win32/test", "win32/test")));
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
