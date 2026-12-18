using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Mounting
{
    /// <summary>A mounter that can tell whether the game's catalogs hold a blob, so a cas build can reference it instead of embedding it.</summary>
    public interface ICatalogProbe
    {
        bool CatalogContainsEntry(Sha1 p_Hash);

        /// <summary>
        /// Whether the game's OWN catalogs (the install's cas.cat and its patch) hold the blob, leaving out
        /// any build-time probe catalog: a ref into one of those resolves only from bytes the mod ships.
        /// </summary>
        bool GameCatalogContainsEntry(Sha1 p_Hash) => CatalogContainsEntry(p_Hash);
    }
}
