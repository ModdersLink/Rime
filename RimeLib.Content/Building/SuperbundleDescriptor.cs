using System;
using System.Collections.Generic;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Building
{
    public class SuperbundleDescriptor
    {
        public string SuperbundleName { get; }

        // Cas builds only. Answers whether the player's own catalog already holds the payload frame
        // with this sha1, which lets the serializer emit an embedded noncas source as a bare ref
        // instead of an inline copy. Left null, nothing is assumed to be catalog-backed.
        public Func<Sha1, bool>? CatalogProbe { get; set; }

        // Cas builds only: what may happen to game-sourced content (see GameContentMode). Under a
        // refs-only mode CatalogProbe must answer for the game's own catalogs alone.
        public GameContentMode GameContent { get; set; } = GameContentMode.Embed;

        // Filled by the serializer on a refs-only build.
        public GameContentReport GameContentReport { get; set; } = new();

        // Non-cas builds only: the toc's tag. Left null, a new one is made for each build, so two builds of
        // the same content differ; set it (for example from the build's inputs) for byte-identical output.
        public Guid? Tag { get; set; }

        // How the toc names a bundle, by the bundle's key in Bundles, where it isn't the serializer's default (the
        // bundle's name for cas, its lowercase key for non-cas): a regenerated retail level names its bundles as the
        // game's toc does ("Win32/levels/…") while each manifest keeps its own path.
        public Dictionary<string, string> TocIds { get; } = new();

        public Dictionary<GUID, IChunkObject> Chunks { get; }

        // Emitted in the toc chunk list as bare id and sha1 refs, with no payload in the superbundle.
        // This is how a vanilla cas superbundle carries its streaming chunks, such as the terrain, and
        // a level superbundle override that lacks them hangs the game while it loads the terrain.
        public Dictionary<GUID, Sha1> CasTocChunks { get; }

        public Dictionary<string, BundleDescriptor> Bundles { get; }

        public bool Cas { get; }

        internal SuperbundleDescriptor(string p_SbName, bool p_Cas = false)
        {
            SuperbundleName = p_SbName;

            Chunks = new Dictionary<GUID, IChunkObject>();
            CasTocChunks = new Dictionary<GUID, Sha1>();
            Bundles = new Dictionary<string, BundleDescriptor>();
            Cas = p_Cas;
        }
    }
}
