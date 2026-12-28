using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2_0.Building;

public class StreamedChunks : IStreamedChunks
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public int Separate(SuperbundleBuilder p_Superbundle)
    {
        var s_Moved = new HashSet<GUID>();
        foreach (var s_Bundle in p_Superbundle.GetBundles().Values)
        {
            foreach (var s_Owners in s_Bundle.Resources.Values.Where(p_R => p_R.GetResourceType() == ResourceType.DxTexture)
                         .Select(TextureChunks.ReadTail).OfType<TextureChunks.Tail>().GroupBy(p_T => p_T.Chunk).ToList())
            {
                // The game's own chunks are slices already. Textures that share a chunk have to share its slice.
                var s_Tail = s_Owners.First();
                if (s_Owners.Any(p_T => p_T != s_Tail) || !s_Bundle.Chunks.TryGetValue(s_Tail.Chunk, out var s_Chunk) || s_Chunk is not MemoryChunk || s_Chunk.GetSize() != s_Tail.End)
                    continue;

                // A cas bundle holds an uncompressed slice behind as many zeroes as the mips before it have (see CasBundleManifestBuilder).
                if (p_Superbundle.Cas() && !s_Tail.Chunk.HasCompressionFlag())
                    continue;

                s_Bundle.Chunks[s_Tail.Chunk] = new TailChunk(s_Chunk, s_Tail, s_Tail.Chunk.HasCompressionFlag());
                p_Superbundle.WithChunk(s_Tail.Chunk, s_Chunk);
                s_Moved.Add(s_Tail.Chunk);
            }
        }

        return s_Moved.Count;
    }

    public IEnumerable<StoredChunk> Store(IEnumerable<KeyValuePair<GUID, IChunkObject>> p_Chunks)
    {
        var s_Stored = new List<StoredChunk>();
        BundleManifestBuilder.CompressChunks(p_Chunks, (p_Chunk, p_Segments) =>
        {
            if (p_Segments == null)
            {
                using var s_Reader = p_Chunk.Value.GetReader();
                var s_Size = s_Reader.BaseStream is ZlibRimeReader s_Compressed ? s_Compressed.GetRawBytes().LongLength : s_Reader.Length - s_Reader.Position;
                s_Stored.Add(new StoredChunk(p_Chunk.Key, p_Chunk.Value, s_Size));
                return;
            }

            using var s_Data = new MemoryStream();
            using var s_Writer = new RimeWriter(s_Data);
            BundleManifestBuilder.WriteCompressed(s_Writer, p_Segments);
            s_Writer.Flush();
            s_Stored.Add(new StoredChunk(p_Chunk.Key, new CompressedChunk(p_Chunk.Value, s_Data.ToArray()), s_Data.Length));
        });
        return s_Stored;
    }

    /// <summary>The mips of a texture's chunk from its first resident one on.</summary>
    private sealed class TailChunk(IChunkObject p_Whole, TextureChunks.Tail p_Tail, bool p_Compressed) : IChunkObject
    {
        public RimeReader GetReader()
        {
            using var s_Reader = p_Whole.GetReader();
            s_Reader.Seek(p_Tail.Start, SeekOrigin.Begin);
            return new RimeReader(new MemoryStream(s_Reader.ReadBytes((int)GetSize()), false));
        }

        public long GetSize() => p_Tail.End - p_Tail.Start;

        public bool TryGetMeta([NotNullWhen(true)] out DbObject? p_Meta)
        {
            p_Meta = new ChunkMetaWriter().Create(p_Tail.NameHash, p_Tail.FirstMip);
            return true;
        }

        // The range is in positions of the stored bytes. The engine places compressed ones by the logical offset alone.
        public uint GetRangeStart() => p_Compressed ? 0 : p_Tail.Start;

        public uint GetRangeEnd() => p_Compressed ? (uint)GetSize() : p_Tail.End;

        public uint GetLogicalOffset() => p_Tail.Start;

        public uint GetLogicalSize() => (uint)GetSize();

        public int? GetAssetNameHash() => p_Tail.NameHash;
    }

    /// <summary>A chunk that is compressed already.</summary>
    private sealed class CompressedChunk(IChunkObject p_Raw, byte[] p_Data) : IChunkObject
    {
        private readonly SpooledBytes m_Data = new(p_Data);
        private readonly long m_Size = p_Raw.GetSize();

        public RimeReader GetReader() => new InlineReadable(m_Data.ToArray(), new Sha1(), true).GetReader();

        public long GetSize() => m_Size;

        public bool TryGetMeta([NotNullWhen(true)] out DbObject? p_Meta) => p_Raw.TryGetMeta(out p_Meta);

        public uint GetRangeStart() => 0;

        public uint GetRangeEnd() => (uint)m_Data.Length;

        public uint GetLogicalOffset() => 0;

        public uint GetLogicalSize() => (uint)m_Size;

        public int? GetAssetNameHash() => p_Raw.GetAssetNameHash();
    }
}
