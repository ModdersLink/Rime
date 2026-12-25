using System;
using System.IO;
using System.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2013_2.Frostbite.Bundles;
using RimeLib.Content.Frostbite2013_2.Frostbite.Chunks;
using RimeLib.Content.Frostbite2013_2.Frostbite.Sb;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Codec;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using Xunit;

namespace RimeLib.Tests.Serialization;

/// <summary>BF4 keeps every chunk in codec blocks; the compression flag in the guid says whether they are packed.</summary>
public sealed class Bf4ChunkTest : IDisposable
{
    private static readonly GUID s_Packed = new("0d439316-d698-f3af-cf2c-efa8dfd16f8b");
    private static readonly GUID s_Unpacked = new("0d439316-d698-f3af-cf2c-efa8dfd16f8a");

    private readonly string m_Path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    // Three blocks, the last one partial.
    private readonly byte[] m_Data = Enumerable.Range(0, 0x10000 * 2 + 1000).Select(p_I => (byte)(p_I / 7)).ToArray();

    public void Dispose()
    {
        File.Delete(m_Path + ".sb");
        File.Delete(m_Path + ".toc");
    }

    private SuperbundleEntry Build()
    {
        var s_Chunk = new MemoryChunk(m_Data, null, 1);
        var s_Bundle = BundleBuilder.Create("win32/test").WithChunk(s_Packed, s_Chunk).WithChunk(s_Unpacked, s_Chunk).Build();

        using (var s_Sb = File.Create(m_Path + ".sb"))
        using (var s_Toc = File.Create(m_Path + ".toc"))
            SuperbundleBuilder.Create(EngineType.Frostbite2013_2, "win32/test")
                .WithChunk(s_Packed, s_Chunk).WithChunk(s_Unpacked, s_Chunk).WithBundle(s_Bundle).Build(s_Sb, s_Toc);

        using var s_Reader = new RimeReader(File.OpenRead(m_Path + ".toc"));
        return new SuperbundleEntry("win32/test", m_Path, new TableOfContents<SuperbundleLayout>(s_Reader));
    }

    [Fact]
    public void SuperbundleChunk_IsStoredInBlocks_AndReadsBack()
    {
        var s_Sb = Build();
        Assert.Equal(2, s_Sb.Toc.Layout.Chunks!.Length);

        foreach (var s_Info in s_Sb.Toc.Layout.Chunks)
        {
            var s_Chunk = new SbChunkEntry(s_Info.Id, s_Info.Offset!.Value, s_Info.Size!.Value, s_Sb, false);

            using (var s_Stored = s_Chunk.GetStoredReader())
            {
                var s_Header = new CodecHeader(s_Stored);
                Assert.Equal(s_Info.Id.HasCompressionFlag() ? CodecMethod.LZ4 : CodecMethod.None, s_Header.Method);
                Assert.Equal(0x10000u, s_Header.UnpackedSize);
            }

            using var s_Reader = s_Chunk.GetReader();
            Assert.Equal(m_Data, s_Reader.ReadBytes((int)s_Reader.Length));
            Assert.Equal(m_Data.Length, s_Chunk.GetSize());
        }
    }

    [Fact]
    public void BundleChunk_ReadsBack()
    {
        var s_Sb = Build();
        var s_Info = s_Sb.Toc.Layout.Bundles!.Single();

        using var s_File = new RimeReader(File.OpenRead(m_Path + ".sb"), Endianness.BigEndian);
        s_File.Seek(s_Info.Offset, SeekOrigin.Begin);
        var s_Bundle = new BundleManifest(s_File, s_Sb, s_Info, false);

        Assert.Equal(2, s_Bundle.Chunks.Count);
        foreach (var s_Chunk in s_Bundle.Chunks)
        {
            using var s_Reader = s_Chunk.GetReader();
            Assert.Equal(m_Data, s_Reader.ReadBytes((int)s_Reader.Length));
        }
    }
}
