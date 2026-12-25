namespace LightBaker;

/// <summary>Which walls change each placement of a scene.</summary>
public sealed class PlacementWalls
{
    /// <summary>No wall.</summary>
    public const int None = -1;
    /// <summary>In place of a wall: all walls but whole buildings.</summary>
    public const int All = -2;

    /// <summary>
    /// For each placement and one more where its walls start in this list, twice, and 1 if it is hidden while they stand. Then the walls that
    /// hide or show it.
    /// </summary>
    public int[] Numbers { get; }

    public PlacementWalls(Scene p_Scene)
    {
        var s_Count = p_Scene.Meshes.Sum(p_Mesh => p_Mesh.Placements.Length);
        var s_Walls = new List<int>[s_Count];
        for (var i = 0; i < s_Count; ++i)
            s_Walls[i] = [];

        foreach (var (i, s_Wall) in p_Scene.Walls.Index())
        {
            // What is in both lists stays
            foreach (var s_Placement in s_Wall.Gone.Except(s_Wall.Shown).Where(p_Placement => !p_Scene.Hidden.Contains(p_Placement)).Concat(s_Wall.Shown.Where(p_Scene.Hidden.Contains)))
            {
                s_Walls[s_Placement].Add(i);
                if (!s_Wall.IsFall)
                    s_Walls[s_Placement].Add(All);
            }
        }

        var s_Starts = new int[s_Count + 1];
        var s_Next = s_Starts.Length;
        for (var i = 0; i < s_Count; ++i)
        {
            s_Starts[i] = s_Next << 1 | (p_Scene.Hidden.Contains(i) ? 1 : 0);
            s_Next += s_Walls[i].Count;
        }

        s_Starts[^1] = s_Next << 1;
        Numbers = [.. s_Starts, .. s_Walls.SelectMany(p_Walls => p_Walls)];
    }

    public bool CanChange(int p_Placement) => Numbers[p_Placement + 1] >> 1 > Numbers[p_Placement] >> 1;
}
