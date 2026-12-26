using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2_0.Building
{
    /// <summary>
    /// The engine loads the mips that a bundle delivers for a texture only if the bundle's chunk meta has a row with the
    /// name hash of the texture header. Without it the texture stays black. The header also names the chunk.
    /// </summary>
    internal static class TextureChunks
    {
        private const uint c_Version = 10;

        // Places in a texture header.
        private const int c_FirstMipOffset = 0x1B;
        private const int c_ChunkIdOffset = 0x1C;
        private const int c_MipSizesOffset = 0x2C;
        private const int c_MipSizesEnd = 0x68;
        private const int c_NameHashOffset = 0x6C;
        private const int c_HeaderSize = 0x70;

        /// <summary>
        /// Gives each texture chunk of a game bundle its row of the chunk meta table, which is not in the order of the
        /// chunks. The owners of other chunks are not known here, so they keep none.
        /// </summary>
        public static void PairMeta(BundleManifest p_Bundle)
        {
            var s_Rows = new Dictionary<int, ChunkEntry.ChunkMetaEntry>();
            foreach (var s_Row in p_Bundle.ChunkMeta)
                s_Rows.TryAdd(s_Row.AssetNameHash, s_Row);

            var s_Chunks = p_Bundle.Chunks.ToLookup(p_C => p_C.Id);
            foreach (var s_Resource in p_Bundle.Resources.Where(p_R => (ResourceType)p_R.ResourceType == ResourceType.DxTexture))
            {
                if (ReadHeader(s_Resource) is not var (s_Id, s_Hash, _) || !s_Rows.TryGetValue(s_Hash, out var s_Row))
                    continue;

                foreach (var s_Chunk in s_Chunks[s_Id])
                    s_Chunk.Meta = s_Row;
            }
        }

        /// <summary>
        /// The chunk meta of the textures in the bundle whose chunk has no name hash, made from their headers.
        /// </summary>
        public static Dictionary<GUID, DbObject> MissingMeta(BundleDescriptor p_Bundle)
        {
            var s_Meta = new Dictionary<GUID, DbObject>();
            var s_Unnamed = p_Bundle.Chunks.Where(p_C => !HasNameHash(p_C.Value)).ToDictionary(p_C => p_C.Key, p_C => p_C.Value);
            if (s_Unnamed.Count == 0)
                return s_Meta;

            var s_Owners = new Dictionary<GUID, (string Name, int Hash)>();
            foreach (var (s_Name, s_Resource) in p_Bundle.Resources)
            {
                if (s_Resource.GetResourceType() != ResourceType.DxTexture || ReadHeader(s_Resource) is not var (s_Id, s_Hash, s_FirstMip) ||
                    !s_Unnamed.TryGetValue(s_Id, out var s_Chunk))
                    continue;

                if (!s_Owners.TryAdd(s_Id, (s_Name, s_Hash)) && s_Owners[s_Id].Hash != s_Hash)
                    throw new InvalidDataException($"The textures {s_Owners[s_Id].Name} and {s_Name} of bundle {p_Bundle.BundleName} share " +
                                                   $"the chunk {s_Id}, which can name only one of them. The other would be black.");

                // The game names the first mip for a chunk that holds only a part of the mips.
                var s_Partial = s_Chunk.GetRangeStart() != 0 || s_Chunk.GetLogicalOffset() != 0;
                s_Meta[s_Id] = new Mounting.ChunkMetaWriter().Create(s_Hash, s_Partial ? s_FirstMip : null);
            }

            return s_Meta;
        }

        private static (GUID Chunk, int NameHash, int FirstMip)? ReadHeader(IReadableObject p_Texture)
        {
            using var s_Source = p_Texture.GetReader();
            if (s_Source.Length < c_HeaderSize)
                return null;

            using var s_Header = new RimeReader(new MemoryStream(s_Source.ReadBytes(c_HeaderSize)));
            if (s_Header.ReadUInt32() != c_Version)
                return null;

            s_Header.Seek(c_FirstMipOffset, SeekOrigin.Begin);
            var s_FirstMip = s_Header.ReadUByte();
            s_Header.Seek(c_ChunkIdOffset, SeekOrigin.Begin);
            var s_Chunk = new GUID(s_Header);
            s_Header.Seek(c_NameHashOffset, SeekOrigin.Begin);
            return (s_Chunk, s_Header.ReadInt32(), s_FirstMip);
        }

        /// <summary>The part of a texture's chunk that a bundle holds: from the first mip that the engine loads with it.</summary>
        internal sealed record Tail(GUID Chunk, int NameHash, int FirstMip, uint Start, uint End);

        /// <summary>That part of a texture with one chain of mips; null when it is the whole chunk.</summary>
        public static Tail? ReadTail(IReadableObject p_Texture)
        {
            if (ReadHeader(p_Texture) is not var (s_Chunk, s_Hash, s_FirstMip) || s_FirstMip == 0 || s_Chunk == GUID.Empty)
                return null;

            using var s_Source = p_Texture.GetReader();
            using var s_Header = new RimeReader(new MemoryStream(s_Source.ReadBytes(c_HeaderSize)));
            s_Header.Seek(c_MipSizesOffset, SeekOrigin.Begin);
            var s_Sizes = Enumerable.Range(0, (c_MipSizesEnd - c_MipSizesOffset) / 4).Select(_ => s_Header.ReadUInt32()).ToArray();
            var s_Start = (uint)s_Sizes.Take(s_FirstMip).Sum(p_S => p_S);
            var s_End = (uint)s_Sizes.Sum(p_S => p_S);
            return s_Start == s_End ? null : new Tail(s_Chunk, s_Hash, s_FirstMip, s_Start, s_End);
        }

        private static bool HasNameHash(IChunkObject p_Chunk)
        {
            var s_Hash = p_Chunk.TryGetMeta(out DbObject? s_Meta)
                ? DbObjectConverter.FromDbObject<ChunkEntry.ChunkMetaEntry>(s_Meta).AssetNameHash
                : p_Chunk.GetAssetNameHash();
            return s_Hash is not (null or 0);
        }
    }
}
