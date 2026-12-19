using System.Collections.Generic;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;

namespace RimeLib.Content.Building
{
    /// <summary>
    /// Rime descriptor for bundles
    /// </summary>
    public class BundleDescriptor
    {
        /// <summary>
        /// Bundle name
        /// </summary>
        public string BundleName { get; }

        /// <summary>
        /// Resources
        /// </summary>
        public Dictionary<string, IResourceObject> Resources { get; }

        /// <summary>
        /// Chunks
        /// </summary>
        public Dictionary<GUID, IChunkObject> Chunks { get; }

        /// <summary>
        /// The chunkMeta record to write for a chunk whose own object carries none, typically the
        /// game's record for the texture that streams from it (see IEngineMounter.TryGetChunkMeta).
        /// </summary>
        public Dictionary<GUID, DbObject> ChunkMeta { get; }

        /// <summary>
        /// Ebx Partitions
        /// </summary>
        public Dictionary<string, IReadableObject> Partitions { get; }

        /// <summary>The bundle's dbx entries (the editor's text form of its EBX), by name, in bundle order.</summary>
        public Dictionary<string, IReadableObject> Dbx { get; }

        /// <summary>
        /// Dependency Bundles
        /// </summary>
        public List<string> DependencyBundles { get; }

        /// <summary>
        /// Dependency Superbundles
        /// </summary>
        public List<string> DependencySuperbundles { get; }

        /// <summary>
        /// Constructor for creating a new bundle
        /// </summary>
        /// <param name="p_BundleName">Bundle name</param>
        internal BundleDescriptor(string p_BundleName)
        {
            BundleName = p_BundleName;

            Resources = new Dictionary<string, IResourceObject>();
            Chunks = new Dictionary<GUID, IChunkObject>();
            ChunkMeta = new Dictionary<GUID, DbObject>();
            Partitions = new Dictionary<string, IReadableObject>();
            Dbx = new Dictionary<string, IReadableObject>();
            DependencyBundles = new List<string>();
            DependencySuperbundles = new List<string>();
        }
    }
}
