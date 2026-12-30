using RimeLib.Content.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using System;

namespace RimeLib.Content.Frostbite2_0.Frostbite.Bundles
{
    public class CasBundle : DbObjectSerializable
    {
        public interface IEntry
        {
            Sha1 Hash { get; }

            byte[]? InlineData { get; set; }

            /// <summary>The place in <see cref="Sources"/> of the superbundle or bundle that has the data. Only VU reads it.</summary>
            int? From { get; set; }

            bool IsCompressed { get; }
        }

        public class Resource : DbObjectSerializable, IEntry
        {
            [DbObjectField("name")]
            public string Name { get; set => field = Shared.Name(value); } = "";
            
            [DbObjectField("sha1")]
            public Sha1 Hash { get; set => field = Shared.Hash(value); } = new Sha1();

            [DbObjectField("size")]
            public long Size { get; set; }

            [DbObjectField("originalSize")]
            public long? OriginalSize { get; set; }
            
            [DbObjectField("resType")]
            public int ResourceType { get; set; }
            
            [DbObjectField("resMeta")]
            public byte[] Meta { get; set; } = Array.Empty<byte>();
            
            [DbObjectField("idata")]
            public byte[]? InlineData { get; set; } = null;

            [DbObjectField("from")]
            public int? From { get; set; }

            /// <summary>
            /// The compressed <see cref="RimeLib.Content.Building.DataPieces"/> of <see cref="CasBundle.Bases"/> that make up
            /// the data. Hash and size are then those of the data without compression. Only VU reads it.
            /// </summary>
            [DbObjectField("pieces")]
            public byte[]? Pieces { get; set; }

            public bool IsCompressed => OriginalSize != Size;
        }

        public class Dbx : DbObjectSerializable
        {
            [DbObjectField("name")]
            public string Name { get; set => field = Shared.Name(value); } = "";
            
            [DbObjectField("sha1")]
            public Sha1 Hash { get; set => field = Shared.Hash(value); } = new Sha1();
            
            [DbObjectField("size")]
            public long Size { get; set; }
            
            [DbObjectField("originalSize")]
            public long? OriginalSize { get; set; }
            
            [DbObjectField("idata")]
            public byte[]? InlineData { get; set; } = null;
        }

        public class Ebx : DbObjectSerializable, IEntry
        {
            [DbObjectField("name")]
            public string Name { get; set => field = Shared.Name(value); } = "";
            
            [DbObjectField("sha1")]
            public Sha1 Hash { get; set => field = Shared.Hash(value); } = new Sha1();
            
            [DbObjectField("size")]
            public long Size { get; set; }
            
            [DbObjectField("originalSize")]
            public long? OriginalSize { get; set; }
            
            [DbObjectField("idata")]
            public byte[]? InlineData { get; set; } = null;

            [DbObjectField("from")]
            public int? From { get; set; }

            /// <summary>Whether the data is compressed, as in a store. VU reads such a partition, the unmodified game does not.</summary>
            [DbObjectField("packed")]
            public bool? Packed { get; set; }

            public bool IsCompressed => OriginalSize != Size;
        }

        public class Chunk : DbObjectSerializable, IEntry
        {
            [DbObjectField("id")]
            public GUID Id { get; set; } = GUID.Empty;
            
            [DbObjectField("sha1")]
            public Sha1 Hash { get; set => field = Shared.Hash(value); } = new Sha1();

            [DbObjectField("size")]
            public long Size { get; set; }

            [DbObjectField("rangeStart")]
            public int? RangeStart { get; set; }

            [DbObjectField("rangeEnd")]
            public int? RangeEnd { get; set; }

            [DbObjectField("logicalOffset")]
            public int? LogicalOffset { get; set; }

            [DbObjectField("idata")]
            public byte[]? InlineData { get; set; } = null;

            [DbObjectField("from")]
            public int? From { get; set; }

            public bool IsCompressed => Id.HasCompressionFlag();
        }

        /// <summary>Where the game has data that is not in its catalog.</summary>
        public class Source : DbObjectSerializable
        {
            /// <summary>The name without <c>Win32/</c>.</summary>
            [DbObjectField("superbundle")]
            public string Superbundle { get; set; } = "";

            /// <summary>The name without <c>Win32/</c>, or null for the chunks that the toc of the superbundle lists.</summary>
            [DbObjectField("bundle")]
            public string? Bundle { get; set; }
        }

        [DbObjectField("path")]
        public string Path { get; set; } = "";

        [DbObjectField("magicSalt")]
        public int MagicSalt { get; set; } = (int)ManifestType.Fb2;

        [DbObjectField("ebx")]
        public Ebx[] EbxEntries { get; set; } = Array.Empty<Ebx>();

        [DbObjectField("dbx")]
        public Dbx[] DbxEntries { get; set; } = Array.Empty<Dbx>();

        [DbObjectField("res")]
        public Resource[] ResourceEntries { get; set; } = Array.Empty<Resource>();

        [DbObjectField("chunks")]
        public Chunk[]? ChunkEntries { get; set; } = null;

        [DbObjectField("chunkMeta")]
        public ChunkEntry.ChunkMetaEntry[]? ChunkMeta { get; set; } = null;

        [DbObjectField("sources")]
        public Source[]? Sources { get; set; } = null;

        /// <summary>The resources of the game that the entries with <see cref="Resource.Pieces"/> take parts of.</summary>
        [DbObjectField("bases")]
        public Resource[]? Bases { get; set; } = null;

        [DbObjectField("alignMembers", DefaultValue = true)]
        public bool AlignMembers { get; set; } = true;
        
        [DbObjectField("totalSize")]
        public long TotalSize { get; set; }
    }

    public class CasBundleEntry
    {
        public CasBundle Bundle { get; }
        public SuperbundleEntry ContainedSuperbundle { get; }

        public CasBundleEntry(CasBundle p_Bundle, SuperbundleEntry p_Sb)
        {
            Bundle = p_Bundle;
            ContainedSuperbundle = p_Sb;
        }
    }
}
