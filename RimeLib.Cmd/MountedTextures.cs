using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd
{
    /// <summary>A mounted game's textures, as texture conversion reads them.</summary>
    internal static class MountedTextures
    {
        public static IEnumerable<KeyValuePair<string, IMountedObject<IResourceVariant>>> All(IEngineMounter p_Mounter) =>
            p_Mounter.GetResources()
                .Where(p_R => p_R.Value.FirstVariant.GetResourceType() == ResourceType.DxTexture)
                .OrderBy(p_R => p_R.Key, StringComparer.Ordinal);

        /// <summary>
        /// The flat textures of a bundle that the engine loads with all their detail. It loads the detail of the others only for
        /// a mesh that shows them.
        /// </summary>
        public static IEnumerable<LoadedTexture> Whole(IEngineMounter p_Mounter, ITextureCodec p_Codec, string p_Bundle)
        {
            foreach (var (s_Name, _) in p_Mounter.GetResourcesInBundle(BundleNames.Engine(p_Bundle)).Where(p_R => p_R.ResourceType == ResourceType.DxTexture))
            {
                if (!p_Mounter.TryGetResource(s_Name, out var s_Resource) || s_Resource.FirstVariant == null)
                    continue;

                var s_Texture = p_Codec.Decode(s_Name, s_Resource.FirstVariant.ReadAll(), []);
                if (s_Texture.Kind == TextureKind.Texture2D && !s_Texture.Options.HasFlag(TextureOptions.Streaming))
                    yield return new LoadedTexture(s_Name, s_Texture.Options.HasFlag(TextureOptions.SrgbGamma));
            }
        }

        /// <summary>The streaming groups the game's textures are in.</summary>
        public static HashSet<string> Groups(IEngineMounter p_Mounter, ITextureCodec p_Codec)
        {
            string? Group(string p_Name, IResourceVariant p_Header)
            {
                try
                {
                    return p_Codec.Decode(p_Name, p_Header.ReadAll(), Array.Empty<byte>()).Group;
                }
                catch (InvalidDataException)
                {
                    // A header the codec refuses names no group to convert to.
                    return null;
                }
            }

            return All(p_Mounter).ToList().AsParallel().Select(p_R => Group(p_R.Key, p_R.Value.FirstVariant)).OfType<string>().ToHashSet(StringComparer.Ordinal);
        }

        /// <summary>
        /// The texture as the source reads it and fitted to the target's formats and streaming groups.
        /// Both have the source chunk's texels only where the fit needs them. Without them the source
        /// chunk ships as it is.
        /// </summary>
        /// <param name="p_Largest">The most texels a side of the fitted one may have, whose larger mips it is without; 0 for no limit.</param>
        public static (TextureImage Source, TextureImage Fitted) Fit(IEngineMounter p_Mounter, string p_Name, byte[] p_Header,
            ITextureCodec p_From, ITextureCodec p_To, IReadOnlyCollection<string> p_Groups, int p_Largest = 0)
        {
            var s_Source = p_From.Decode(p_Name, p_Header, Array.Empty<byte>());
            var s_Large = s_Source.LargeMips(p_Largest);
            if (s_Large > 0 || TextureConversion.NeedsData(s_Source, p_From, p_To))
                s_Source = p_From.Decode(p_Name, p_Header, WholeChunk(p_Mounter, s_Source.ChunkId).ReadAll());

            var s_Fitted = TextureConversion.ToFormats(s_Source, p_To.Formats).WithoutMips(s_Large);
            s_Fitted.Group = TextureConversion.ToGroups(s_Source.Group, p_Groups);
            // An on-demand texture streams from a pool the target creates only for its own such textures.
            s_Fitted.Options &= ~TextureOptions.OnDemandLoaded;
            return (s_Source, s_Fitted);
        }

        /// <summary>The whole chunk: the variant read from its start, where others hold a range of it.</summary>
        public static IChunkVariant WholeChunk(IEngineMounter p_Mounter, GUID p_Id)
        {
            if (!p_Mounter.TryGetChunk(p_Id, out var s_Chunk))
                throw new InvalidDataException($"Chunk {p_Id} is not mounted.");
            return s_Chunk.Whole();
        }

        /// <summary>
        /// The chunk of a texture that is written to a bundle, with the meta the engine finds by the texture's name. That
        /// names the first mip as the header does: the engine takes the size of each mip and slice from there, and mixes up
        /// the slices of a volume without it. The meta a mounted chunk came with can be another texture's.
        /// </summary>
        public static MemoryChunk Chunk(EngineType p_Engine, TextureImage p_Image, SpooledBytes p_Data, string p_Name)
        {
            var s_Hash = (int)RimeLib.Frostbite.Utils.HashQuick(p_Name);
            return new MemoryChunk(p_Data, EngineInterfaceRegistry.Create<IChunkMetaWriter>(p_Engine).Create(s_Hash, p_Image.MipBaseIndex), s_Hash);
        }

        /// <summary>The first mip that a chunk's meta names, if it does.</summary>
        public static int? FirstMip(IChunkObject p_Chunk) => p_Chunk.TryGetMeta(out var s_Meta) && s_Meta.TryGetByKey<DbObject>("meta", out var s_Inner)
            && s_Inner!.Value.TryGetByKey<int>("firstMip", out var s_Mip) ? s_Mip!.Value : null;
    }
}
