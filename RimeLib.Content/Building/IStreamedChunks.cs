using System.Collections.Generic;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Building;

/// <summary>What the engine loads apart from the bundles, as it is needed.</summary>
public interface IStreamedChunks : IEngineInterface
{
    /// <summary>
    /// Leaves of each new texture's chunk only the mips in the bundles that the engine loads with them, as the game's own
    /// bundles do, and adds the whole chunk to the superbundle's, once for all bundles. Returns how many it moved.
    /// </summary>
    int Separate(SuperbundleBuilder p_Superbundle);

    /// <summary>The chunks as a superbundle without a catalog stores them, compressed where their ids say so, with their sizes in it.</summary>
    IEnumerable<StoredChunk> Store(IEnumerable<KeyValuePair<GUID, IChunkObject>> p_Chunks);
}

/// <param name="Size">The bytes it takes in the superbundle.</param>
public sealed record StoredChunk(GUID Id, IChunkObject Chunk, long Size);
