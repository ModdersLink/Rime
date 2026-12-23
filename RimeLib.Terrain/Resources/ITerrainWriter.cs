using System.Collections.Generic;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// Writes <see cref="TerrainLayers"/> as a terrain streaming tree and its chunks. An engine whose trees are read but
/// not written registers an <see cref="ITerrainCodec"/> only.
/// </summary>
public interface ITerrainWriter : IEngineInterface
{
    /// <summary>
    /// A streaming tree named <paramref name="p_TreeName"/> and the chunks it names. The heights get one level of
    /// nodes everywhere, at the spacing of <see cref="TerrainLayers.Height"/>. Every node with heights is loaded on a
    /// dedicated server.
    /// </summary>
    (byte[] Tree, IReadOnlyList<(GUID Id, SpooledBytes Data)> Chunks) Encode(TerrainLayers p_Layers, string p_TreeName);
}
