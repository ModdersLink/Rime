using System;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Terrain.Resources;

/// <summary>Reads a terrain streaming tree and its chunks into <see cref="TerrainLayers"/>.</summary>
public interface ITerrainCodec : IEngineInterface
{
    /// <summary>
    /// The tree's layers. <paramref name="p_ReadChunk"/> gives a chunk the tree names, or null when it is not mounted.
    /// Throws <see cref="System.IO.InvalidDataException"/> when a chunk is missing or does not fit the tree.
    /// </summary>
    TerrainLayers Decode(byte[] p_Tree, Func<GUID, byte[]?> p_ReadChunk);
}
