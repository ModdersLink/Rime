using System.Diagnostics.CodeAnalysis;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Mounting
{
    /// <summary>A mounter that can read what the game's catalogs hold by its hash, so a cas build can refer to it and knows how it is stored.</summary>
    public interface ICatalogReader
    {
        /// <summary>Opens a payload as the catalog stores it, not unpacked. Its length is the size of the stored payload.</summary>
        bool TryOpenCatalogEntry(Sha1 p_Hash, [NotNullWhen(true)] out RimeReader? p_Reader);
    }
}
