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

    /// <summary>Paint on ground whose lowest layer covers all of it.</summary>
    /// <param name="p_Ground">The masks of that ground.</param>
    /// <param name="p_Paint">The paint dabs of each other layer.</param>
    /// <param name="p_Combinations">The layers that can be drawn together, the lowest layer among them. The first that holds the layers of a place is taken.</param>
    /// <param name="p_Spacing">Metres between two samples of the painted ground.</param>
    TerrainMaskLayers PaintGround(TerrainMaskLayers p_Ground, IReadOnlyDictionary<int, List<TerrainDab>> p_Paint, IEnumerable<IReadOnlyList<int>> p_Combinations, double p_Spacing);
}
