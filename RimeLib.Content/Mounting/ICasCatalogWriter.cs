using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Building;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Mounting
{
    /// <summary>
    /// Builds and chains cas catalogs for a mounted game, so a build can reference stored frames by
    /// sha1 instead of embedding them.
    /// </summary>
    public interface ICasCatalogWriter : IEngineInterface
    {
        /// <summary>
        /// Writes a cas.cat and its cas files holding the stored frames of the named objects and
        /// chunks that no mounted catalog holds yet. Returns a summary line.
        /// </summary>
        string BuildCatalog(IEngineMounter p_Mounter, IEnumerable<string> p_Names, string p_OutDir, uint p_StartIndex, IEnumerable<GUID> p_ChunkIds);

        /// <summary>Chains an external cas.cat onto the mounted catalogs for builds only. Returns a summary line.</summary>
        string MountExternalCatalog(IEngineMounter p_Mounter, string p_CatPath);

        /// <summary>The catalog at the path, NAME.cat with its files NAME_01.cas and on, or a new one, for a build to add its payloads to. Waits while another build has it.</summary>
        IPayloadStore OpenStore(string p_CatPath);

        /// <summary>Copies the small files of such a catalog together into files of up to this many bytes, or a default for 0. Returns a summary line.</summary>
        string MergeStore(string p_CatPath, long p_Size);

        /// <summary>The chunks a superbundle's toc lists, with their sha1 when they are cas-backed.</summary>
        IEnumerable<(GUID Id, Sha1? Sha1)> GetTocChunks(IEngineMounter p_Mounter, string p_Superbundle);

        /// <summary>
        /// A catalog-backed chunk variant from an id and sha1, with its range and chunk meta given by
        /// the caller. Fails when no mounted catalog holds the hash.
        /// </summary>
        bool TryMakeChunkVariant(IEngineMounter p_Mounter, GUID p_Id, string p_Sha1Hex, [NotNullWhen(true)] out IChunkVariant? p_Variant,
            int? p_AssetNameHash, int? p_FirstMip, uint? p_RangeStart, uint? p_RangeEnd, uint? p_LogicalOffset);
    }
}
