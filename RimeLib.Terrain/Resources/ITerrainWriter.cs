using System;
using System.Collections.Generic;
using System.Numerics;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Terrain.Resources;

/// <summary>A chunk of a streaming tree.</summary>
/// <param name="Replaced">The chunks of the game that held the data of its nodes before an edit.</param>
public sealed record TerrainChunk(GUID Id, SpooledBytes Data, List<GUID> Replaced);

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
    (byte[] Tree, IReadOnlyList<TerrainChunk> Chunks) Encode(TerrainLayers p_Layers, string p_TreeName);

    /// <summary>The masks of ground whose lowest layer covers all of it, with other layers on it.</summary>
    /// <param name="p_Ground">The masks of that ground.</param>
    /// <param name="p_Cover">How much of each other layer there is.</param>
    /// <param name="p_Combinations">The layers that can be drawn together, the lowest layer among them. The first that holds the layers of a place is taken.</param>
    TerrainMaskLayers PaintGround(TerrainMaskLayers p_Ground, IReadOnlyDictionary<int, TerrainImage> p_Cover, IEnumerable<IReadOnlyList<int>> p_Combinations);


    /// <summary>A tint of the ground.</summary>
    /// <param name="p_Template">The tint of another terrain, whose format it has.</param>
    /// <param name="p_Coverage">Min x, min z, max x and max z of the terrain.</param>
    /// <param name="p_Area">The same of the part that has the tint in detail. The ground around it has a coarser one.</param>
    /// <param name="p_Spacing">Metres between two samples in that area.</param>
    /// <param name="p_Color">The colour at an x and a z, from 0 to 1.</param>
    TerrainColorLayer PaintColor(TerrainColorLayer p_Template, float[] p_Coverage, float[] p_Area, double p_Spacing, Func<double, double, Vector3> p_Color);
    /// <summary>
    /// The streaming tree <paramref name="p_Tree"/> with the edited <paramref name="p_Layers"/>, and the chunks that are
    /// new. A node that the edits do not change keeps its place in the tree and its chunks, which
    /// <paramref name="p_ReadChunk"/> gives. <paramref name="p_Height"/> is the height of the tree without the edits.
    /// </summary>
    (byte[] Tree, IReadOnlyList<TerrainChunk> Chunks) EncodeEdited(TerrainLayers p_Layers, string p_TreeName, byte[] p_Tree,
        TerrainHeightmap p_Height, Func<GUID, byte[]?> p_ReadChunk);
}
