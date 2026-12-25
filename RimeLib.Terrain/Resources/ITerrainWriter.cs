using System;
using System.Collections.Generic;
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

    /// <summary>
    /// The streaming tree <paramref name="p_Tree"/> with the edited <paramref name="p_Layers"/>, and the chunks that are
    /// new. A node that the edits do not change keeps its place in the tree and its chunks, which
    /// <paramref name="p_ReadChunk"/> gives. <paramref name="p_Height"/> is the height of the tree without the edits.
    /// </summary>
    (byte[] Tree, IReadOnlyList<TerrainChunk> Chunks) EncodeEdited(TerrainLayers p_Layers, string p_TreeName, byte[] p_Tree,
        TerrainHeightmap p_Height, Func<GUID, byte[]?> p_ReadChunk);
}
