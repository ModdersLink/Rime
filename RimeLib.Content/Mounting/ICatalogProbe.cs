using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Mounting
{
    /// <summary>A mounter that can tell where the game has a blob, so a cas build can reference it instead of embedding it.</summary>
    public interface ICatalogProbe
    {
        bool CatalogContainsEntry(Sha1 p_Hash);

        /// <summary>The chunk that the toc of one of the game's superbundles lists, with the name of the superbundle without <c>Win32/</c>.</summary>
        (string Superbundle, IReadableObject Chunk)? FindTocChunk(GUID p_Id);
    }
}
