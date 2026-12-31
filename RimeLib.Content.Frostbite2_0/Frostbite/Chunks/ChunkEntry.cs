using System;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2_0.Frostbite.Chunks
{
    public abstract class ChunkEntry : IReadableObjectWithHash
    {
        public class ChunkMetaPayload : DbObjectSerializable
        {
            [DbObjectField("firstMip")]
            public int? FirstMip { get; set; }
        }

        public class ChunkMetaEntry : DbObjectSerializable
        {
            [DbObjectField("h32")]
            public int AssetNameHash { get; set; }
            
            [DbObjectField("meta")]
            public ChunkMetaPayload Payload { get; set; } = new();
        }

        public class ChunkMetaContainer : DbObjectSerializable
        {
            [DbObjectField("chunkMeta")]
            public ChunkMetaEntry[] ChunkMeta { get; set; } = Array.Empty<ChunkMetaEntry>();
        }

        public GUID Id { get; set; }
        public bool Compressed { get; }

        protected ChunkEntry(GUID p_Id)
        {
            Id = p_Id;
            Compressed = Id.HasCompressionFlag();
        }

        public abstract RimeReader GetReader();

        /// <summary>The chunk as stored, not unpacked.</summary>
        public virtual RimeReader GetStoredReader() => throw new NotSupportedException($"no stored form for {GetType().Name}");

        /// <summary>The payload unpacked, of what is stored in compressed blocks.</summary>
        protected virtual RimeReader Unpack(RimeReader p_Stored) => new ZlibRimeReader(p_Stored);
        public abstract long GetSize();
        public abstract Sha1? GetSha1();
        public virtual Sha1? GetCompressedHash() => null;
    }
}
