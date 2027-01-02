using System.Diagnostics.CodeAnalysis;
using System.IO;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;

namespace RimeLib.Content.Building
{
    /// <summary>A whole chunk whose data is in a store, with the meta and asset name hash it is shipped with.</summary>
    public sealed class StoredChunk(IContentStore p_Store, StoredData p_Data, bool p_Compressed, DbObject? p_Meta, int? p_AssetNameHash) : IChunkObject, IObjectWithHash
    {
        public StoredData Data => p_Data;

        public RimeReader GetReader()
        {
            var s_Reader = new RimeReader(new MemoryStream(p_Store.Read(p_Data.Hash)));
            return p_Compressed ? new LimitedRimeReader(new ZlibRimeReader(s_Reader), p_Data.OriginalSize) : s_Reader;
        }

        public long GetSize() => p_Data.OriginalSize;

        public bool TryGetMeta([NotNullWhen(true)] out DbObject? p_ChunkMeta)
        {
            p_ChunkMeta = p_Meta;
            return p_ChunkMeta != null;
        }

        public uint GetRangeStart() => 0;

        public uint GetRangeEnd() => (uint)p_Data.Size;

        public uint GetLogicalOffset() => 0;

        public uint GetLogicalSize() => (uint)p_Data.OriginalSize;

        public int? GetAssetNameHash() => p_AssetNameHash;

        public Sha1? GetSha1() => p_Compressed ? null : p_Data.Hash;

        public Sha1? GetCompressedHash() => p_Data.Hash;
    }
}
