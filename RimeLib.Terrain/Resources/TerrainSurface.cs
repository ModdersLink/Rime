using System.Collections.Generic;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// A level's ground as a viewer draws it: the height tiles that cover the map, at the finest level whose
/// heights can be read, and where each terrain layer is painted.
/// </summary>
public sealed class TerrainSurface
{
    /// <summary>Height samples along one side of a tile, its border included.</summary>
    public int SamplesPerSide { get; set; }

    /// <summary>Samples of border around each tile; the interior covers the tile's box.</summary>
    public int BorderWidth { get; set; }

    /// <summary>A sample's height in metres is the sample times this.</summary>
    public float WorldScaleY { get; set; }

    /// <summary>Mask samples along one side of a <see cref="TerrainLayerMask"/>, its border included.</summary>
    public int MaskSamplesPerSide { get; set; }

    /// <summary>Samples of border around each layer mask.</summary>
    public int MaskBorderWidth { get; set; } = 1;

    public List<TerrainSurfaceTile> Tiles { get; } = new();

    /// <summary>The mask tree's nodes whose masks could be read, coarsest first.</summary>
    public List<TerrainMaskNode> MaskNodes { get; } = new();

    /// <summary>Streamed chunks the tree names that aren't mounted; their tiles and masks are left out.</summary>
    public int MissingChunks { get; set; }

    /// <summary>What couldn't be read, for the user.</summary>
    public List<string> Warnings { get; } = new();
}

/// <summary>One square of the ground with its height samples.</summary>
public sealed class TerrainSurfaceTile
{
    public int Level { get; set; }
    public int IndexX { get; set; }
    public int IndexY { get; set; }

    /// <summary>The box the tile's interior samples cover: x and z, and its height range.</summary>
    public float MinX { get; set; }
    public float MinZ { get; set; }
    public float MaxX { get; set; }
    public float MaxZ { get; set; }
    public float MinY { get; set; }
    public float MaxY { get; set; }

    /// <summary>SamplesPerSide² samples, X varying fastest, rows running along Z.</summary>
    public ushort[] Heights { get; set; } = [];

    /// <summary>Parts of the box finer tiles draw instead (min x, min z, max x, max z), not to be drawn twice.</summary>
    public List<float[]> Excluded { get; set; } = new();
}

/// <summary>The layer masks of one node of the mask tree, over the node's box.</summary>
public sealed class TerrainMaskNode
{
    public int Level { get; set; }
    public int IndexX { get; set; }
    public int IndexY { get; set; }

    public float MinX { get; set; }
    public float MinZ { get; set; }
    public float MaxX { get; set; }
    public float MaxZ { get; set; }

    /// <summary>In the order they are painted, lowest layer first.</summary>
    public List<TerrainLayerMask> Layers { get; } = new();

    public bool Pruned { get; set; }

    /// <summary>Whether the tree keeps the node's samples instead of streaming them.</summary>
    public bool Persistent { get; set; }

    public int NonTrivialSubtileCount { get; set; }
    public int NonTrivialPersistentSubtileCountRecursive { get; set; }
}

/// <summary>How much of one layer covers part of a mask node.</summary>
public sealed class TerrainLayerMask
{
    public int Layer { get; set; }

    /// <summary>The part of the node it covers.</summary>
    public float MinX { get; set; }
    public float MinZ { get; set; }
    public float MaxX { get; set; }
    public float MaxZ { get; set; }

    /// <summary>
    /// MaskSamplesPerSide² weights (0 to 255), X varying fastest, rows running along Z; null where the layer
    /// covers the whole part.
    /// </summary>
    public byte[]? Samples { get; set; }

    public bool IsLeaf { get; set; }

    /// <summary>Which cells of the part the layer covers at all, a bit per cell of each grid level, the coarsest level first.</summary>
    public byte[] CoverageGridStack { get; set; } = [];

    public const int CoverageGridLevels = 4;

    /// <summary>The bit of a cell in <see cref="CoverageGridStack"/>. Level l has 2^l cells per side, as TerrainTextureGenerator and TerrainBuildJob read it.</summary>
    public static int CoverageBit(int p_Level, int p_X, int p_Z) => ((1 << (2 * p_Level)) - 1) / 3 + (p_Z << p_Level) + p_X;
}
