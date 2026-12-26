using System.Numerics;

namespace LightBaker;

/// <summary>A mesh at a place.</summary>
/// <param name="Mesh">Its number.</param>
/// <param name="FirstTriangle">The number of the first triangle of the mesh among those of all meshes.</param>
/// <param name="NeedsCheck">If some rays pass its triangles, or if it is not always there.</param>
/// <param name="IsAbsent">If it is hidden and no wall shows it.</param>
public readonly record struct Placement(int Mesh, Matrix4x4 Matrix, int FirstTriangle, bool NeedsCheck, bool IsAbsent);

/// <summary>The placements of a scene and which walls change them, for all engines.</summary>
public sealed class ScenePlacements
{
    /// <summary>No wall.</summary>
    public const int None = -1;
    /// <summary>In place of a wall: all walls but whole buildings.</summary>
    public const int All = -2;

    /// <summary>By their numbers.</summary>
    public Placement[] List { get; }

    /// <summary>
    /// For each placement and one more where its walls start in this list, twice, and 1 if it is hidden while they stand. Then the walls that
    /// hide or show it.
    /// </summary>
    public int[] Walls { get; }

    public ScenePlacements(Scene p_Scene)
    {
        var s_Walls = new List<int>[p_Scene.Meshes.Sum(p_Mesh => p_Mesh.Placements.Length)];
        for (var i = 0; i < s_Walls.Length; ++i)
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

        List = new Placement[s_Walls.Length];
        var s_Starts = new int[s_Walls.Length + 1];
        var s_Start = s_Starts.Length;
        var s_Number = 0;
        var s_FirstTriangle = 0;
        foreach (var (i, s_Mesh) in p_Scene.Meshes.Index())
        {
            var s_IsPlain = s_Mesh.Materials.Distinct().All(p_Material => p_Scene.Materials[p_Material].IsPlain);
            foreach (var s_Matrix in s_Mesh.Placements)
            {
                var s_IsHidden = p_Scene.Hidden.Contains(s_Number);
                var s_CanChange = s_Walls[s_Number].Count > 0;
                List[s_Number] = new Placement(i, s_Matrix, s_FirstTriangle, !s_IsPlain || s_IsHidden || s_CanChange, s_IsHidden && !s_CanChange);
                s_Starts[s_Number] = s_Start << 1 | (s_IsHidden ? 1 : 0);
                s_Start += s_Walls[s_Number].Count;
                ++s_Number;
            }

            s_FirstTriangle += s_Mesh.Materials.Length;
        }

        s_Starts[^1] = s_Start << 1;
        Walls = [.. s_Starts, .. s_Walls.SelectMany(p_Walls => p_Walls)];
    }
}
