using System;
using System.Collections.Generic;
using System.Numerics;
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
    /// <param name="p_Cover">Where other layers are before anything is painted.</param>
    /// <param name="p_Paint">The paint dabs of each other layer.</param>
    /// <param name="p_Combinations">The layers that can be drawn together, the lowest layer among them. The first that holds the layers of a place is taken.</param>
    /// <param name="p_Spacing">Metres between two samples of the painted ground.</param>
    TerrainMaskLayers PaintGround(TerrainMaskLayers p_Ground, IReadOnlyDictionary<int, TerrainImage> p_Cover, IReadOnlyDictionary<int, List<TerrainDab>> p_Paint, IEnumerable<IReadOnlyList<int>> p_Combinations, double p_Spacing);

    /// <summary>A tint of the ground.</summary>
    /// <param name="p_Template">The tint of another terrain, whose format it has.</param>
    /// <param name="p_Coverage">Min x, min z, max x and max z of the terrain.</param>
    /// <param name="p_Area">The same of the part that has the tint in detail. The ground around it has a coarser one.</param>
    /// <param name="p_Spacing">Metres between two samples in that area.</param>
    /// <param name="p_Color">The colour at an x and a z, from 0 to 1.</param>
    TerrainColorLayer PaintColor(TerrainColorLayer p_Template, float[] p_Coverage, float[] p_Area, double p_Spacing, Func<double, double, Vector3> p_Color);
}
