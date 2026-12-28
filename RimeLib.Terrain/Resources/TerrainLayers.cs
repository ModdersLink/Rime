using System.Collections.Generic;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// A terrain streaming tree's content apart from how one engine stores it: what <see cref="ITerrainCodec"/> decodes
/// from a tree and its chunks and <see cref="ITerrainWriter"/> encodes back. Layers no editor changes (masks, colour, destruction) keep the
/// decoded node layout and bytes, so encoding them again loses nothing.
/// </summary>
public sealed class TerrainLayers
{
    /// <summary>The heights on one grid over the heightfield root square, at the spacing of its finest level.</summary>
    public TerrainHeightmap Height { get; set; } = new();

    /// <summary>
    /// The area [min x, min z, max x, max z] that players see the ground from. The ground may lose the height samples that
    /// nobody misses from there, the more the farther away it is. Without an area it keeps all of them.
    /// </summary>
    public double[]? DetailArea { get; set; }

    /// <summary>Where the ground is cut away, one flag per <see cref="Height"/> sample, or null for none.</summary>
    public bool[]? Holes { get; set; }

    /// <summary>The heightfield nodes the source disables: no heights and no collision under them.</summary>
    public List<TerrainNodeId> Disabled { get; set; } = new();

    /// <summary>
    /// The physical material of each sample over the material tree's root square: an index into its palette, or
    /// <see cref="TerrainImage.Background"/> where no node covers the ground.
    /// </summary>
    public TerrainImage? Material { get; set; }

    public TerrainMaskLayers? Masks { get; set; }

    public TerrainColorLayer? Color { get; set; }

    public TerrainDestructionLayer? Destruction { get; set; }

    public TerrainSettings Settings { get; set; } = new();
}

public sealed record TerrainNodeId(int Level, int IndexX, int IndexY);

/// <summary>The streaming tree and heightfield header values that are settings, not data.</summary>
public sealed class TerrainSettings
{
    public uint UnblurredSamplesPerNodeSidePot { get; set; }
    public bool TrackTextureDetailFalloff { get; set; }
    public float InvisibleDetailReductionFactor { get; set; }
    public float OccludedDetailReductionFactor { get; set; }
    public uint ResourceBlurriness { get; set; }
    public bool FreeStreamingEnabled { get; set; }

    /// <summary>Heightfield node samples per side, the border included, and the border.</summary>
    public uint NodeSamplesPerSide { get; set; }
    public uint NodeBorderWidth { get; set; }

    /// <summary>The height of sample 65535 in metres.</summary>
    public float WorldSizeY { get; set; }

    public uint ResourceAtlasSampleCountX { get; set; }
    public uint ResourceAtlasSampleCountY { get; set; }
    public int ResourceBlurrinessFactorExponent { get; set; }
    public float PhysicsMetersPerSample { get; set; }

    /// <summary>The engine reads this field as an int: -1 is the root's width.</summary>
    public int PhysicsCropWidth { get; set; } = -1;

    public bool Ps3RsxHeightfieldEnable { get; set; }
    public float Ps3RsxHeightfieldCacheFraction { get; set; }

    /// <summary>Samples per side of one material tree node.</summary>
    public int MaterialNodeSamplesPerSide { get; set; }
}

/// <summary>The layer mask tree: its header and every node, depth first.</summary>
public sealed class TerrainMaskLayers
{
    public int TileSamplesPerSide { get; set; }
    public int TilesPerNodeSide { get; set; }
    public uint ResourceAtlasSampleCountX { get; set; }
    public uint ResourceAtlasSampleCountY { get; set; }
    public int BlurrinessFactorExponent { get; set; }

    /// <summary>Min x, min z, max x, max z.</summary>
    public float[] Coverage { get; set; } = new float[4];

    public uint SubtileCount { get; set; }
    public uint PersistentNonTrivialSubtileCount { get; set; }

    public List<TerrainMaskNode> Nodes { get; set; } = new();
}

/// <summary>The colour tree: DXT1 tiles of a tint over the ground.</summary>
public sealed class TerrainColorLayer
{
    /// <summary>The atlas texture format of DXT1 tiles.</summary>
    public const uint Dxt1Format = 0;

    public uint NodeSamplesPerSide { get; set; }
    public uint TileBorderWidth { get; set; }
    public uint ResourceAtlasSampleCountX { get; set; }
    public uint ResourceAtlasSampleCountY { get; set; }
    public int BlurrinessFactorExponent { get; set; }
    public float[] Coverage { get; set; } = new float[4];
    public uint AtlasTextureFormat { get; set; }
    public uint SourceTexturesChannelCount { get; set; }

    /// <summary>Every node, depth first.</summary>
    public List<TerrainColorNode> Nodes { get; set; } = new();
}

/// <summary>A colour node. <see cref="Bc1"/> is its tile, or null when it has no data.</summary>
public sealed record TerrainColorNode(int Level, int IndexX, int IndexY, bool Pruned, bool Persistent, byte[]? Bc1);

/// <summary>The destruction depth tree, its samples still run-length encoded.</summary>
public sealed class TerrainDestructionLayer
{
    public uint NodeSamplesPerSide { get; set; }
    public int BlurrinessFactorExponent { get; set; }
    public float[] Coverage { get; set; } = new float[4];
    public uint LevelMax { get; set; }
    public uint NodeBorderWidth { get; set; }

    /// <summary>Every node, depth first.</summary>
    public List<TerrainDestructionNode> Nodes { get; set; } = new();
}

/// <summary>A destruction node. <see cref="Rle"/> is empty when the tree keeps no samples for it.</summary>
public sealed record TerrainDestructionNode(int Level, int IndexX, int IndexY, bool HasData, bool Persistent, byte[] Rle, ushort[] LineSizes);
