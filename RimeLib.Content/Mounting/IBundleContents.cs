using System.Collections.Generic;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Mounting
{
    /// <summary>The entries a decoded bundle lists, for the mounter's per-bundle queries.</summary>
    public interface IBundleContents
    {
        IEnumerable<(string Name, ResourceType ResourceType)> ResourceNames { get; }
        IEnumerable<GUID> ChunkIds { get; }
        IEnumerable<(GUID Guid, int AssetNameHash)> ChunkNameHashes { get; }
        IEnumerable<string> PartitionNames { get; }
    }
}
