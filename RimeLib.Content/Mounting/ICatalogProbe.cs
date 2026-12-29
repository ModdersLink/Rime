using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Mounting
{
    /// <summary>A mounter that can tell where the game has a blob, so a cas build can reference it instead of embedding it.</summary>
    public interface ICatalogProbe
    {
        bool CatalogContainsEntry(Sha1 p_Hash);

        /// <summary>
        /// The whole chunk in one of the game's superbundles outside its catalogs. A chunk that is only in bundles and
        /// too small to be worth a reference is not found.
        /// </summary>
        (ChunkSource Source, IReadableObject Chunk)? FindEmbeddedChunk(GUID p_Id);
    }

    /// <summary>
    /// Where the game has a chunk. The bundle is null when the toc lists the chunk. Both names are without <c>Win32/</c>.
    /// </summary>
    public readonly record struct ChunkSource(string Superbundle, string? Bundle);
}
