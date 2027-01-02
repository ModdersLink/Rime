using System.Collections.Generic;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Mounting
{
    /// <summary>A mounter that can tell where the game has a blob, so a cas build can reference it instead of embedding it.</summary>
    public interface ICatalogProbe
    {
        bool CatalogContainsEntry(Sha1 p_Hash);

        /// <summary>
        /// The bundles outside the game's catalogs that have the data with these hashes, as few bundles as possible. Data
        /// that no bundle has is not in the result.
        /// </summary>
        IReadOnlyDictionary<Sha1, DataSource> FindSources(IEnumerable<Sha1> p_Hashes);

        /// <summary>The chunk that the toc of one of the game's superbundles lists. The game has no hash for it.</summary>
        (DataSource Source, IReadableObject Chunk)? FindTocChunk(GUID p_Id);

        /// <summary>The mounted resources of the game with this type, each contents once and always in the same order.</summary>
        IReadOnlyList<GameResource> FindResources(ResourceType p_Type);
    }

    /// <summary>A resource of the game. The hash and the size are those of the stored bytes.</summary>
    public record GameResource(string Name, Sha1 Hash, long Size, long OriginalSize, IReadableObject Data);

    /// <summary>
    /// Where the game has data. The bundle is null when the toc lists the chunk. Both names are without <c>Win32/</c>.
    /// </summary>
    public readonly record struct DataSource(string Superbundle, string? Bundle);
}
