using System;

namespace RimeLib.Terrain.Resources;

/// <summary>For an engine whose terrain resource, which the ground collides by, names a streaming tree of its own beside the one it is drawn from.</summary>
public interface ITerrainPhysics : IEngineInterface
{
    /// <summary>The streaming tree a terrain resource names.</summary>
    string TreeOf(byte[] p_Terrain);

    /// <summary>A terrain resource that names a streaming tree.</summary>
    byte[] Terrain(string p_Tree);

    /// <summary>
    /// A streaming tree with what the ground of another collides by, its samples all in the tree, and nothing it is drawn by. Craters
    /// leave it as it is: the client would dig them only into the ground it draws.
    /// </summary>
    /// <param name="p_Heights">The new height in metres of the sample at an x and a z, which stands for the ground up to the next ones at a distance; null to leave it.</param>
    byte[] Tree(byte[] p_Tree, Func<double, double, double, float?> p_Heights);
}
