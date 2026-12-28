using System.Numerics;

namespace LightBaker;

/// <summary>Finds where the grids of a level need cells and probes, from its surfaces alone.</summary>
/// <param name="p_Covers">Chooses the parts of the level by the middle of a cell.</param>
public sealed class Placer(Scene p_Scene, EmbreeScene p_Rays, int p_Threads, Func<Vector3, bool>? p_Covers = null)
{
    /// <summary>The game reads the light of a surface this far in front of it, in cells.</summary>
    public const float ReadOffset = 0.4f;

    /// <summary>From this size on, a grid covers also the ground without objects.</summary>
    private const float c_SmallestSizeForAll = 8.0f;

    /// <summary>The largest share of rays from a point in the air that end on the back of a surface.</summary>
    private const float c_MostBackFaces = 0.1f;

    private static readonly Cell[] s_Neighbours =
        (from x in Enumerable.Range(-1, 3) from y in Enumerable.Range(-1, 3) from z in Enumerable.Range(-1, 3) select new Cell(x, y, z)).ToArray();

    /// <summary>A cell and the 26 around it.</summary>
    public static IEnumerable<Cell> FindNeighbours(Cell p_Cell) => s_Neighbours.Select(p_Offset => p_Cell + p_Offset);

    /// <param name="p_OnlyRooms">Leaves out the cells under the open sky.</param>
    public ProbeGrid Place(float p_CellSize, bool p_OnlyRooms)
    {
        const float c_OpenSkyOfRoom = 0.25f;
        var s_Surfaces = FindCells(p_CellSize, (p_Mesh, _) => p_Mesh.Name != "terrain_far");
        var s_Used = s_Surfaces;

        if (p_CellSize < c_SmallestSizeForAll)
        {
            var s_AtObjects = FindCells(p_CellSize, (p_Mesh, p_Extent) => !p_Mesh.Name.StartsWith("terrain") && p_Extent >= p_CellSize)
                .SelectMany(FindNeighbours).ToHashSet();
            s_Used = s_Surfaces.Where(s_AtObjects.Contains).ToHashSet();
        }

        var s_Seen = SeeCorners(s_Used, p_CellSize);

        // A cell without any probe is below the ground or in a wall
        bool IsUsed(Cell p_Corner) => s_Seen.TryGetValue(p_Corner, out var s_Corner) && (!p_OnlyRooms || s_Corner.OpenSky < c_OpenSkyOfRoom);

        var s_Grid = new ProbeGrid(p_CellSize)
        {
            Surfaces = s_Surfaces,
            Cells = s_Used.Where(p_Cell => ProbeGrid.Corners.Any(p_Corner => IsUsed(p_Cell + p_Corner))).ToHashSet(),
            Probes = s_Seen.ToDictionary(p_Pair => p_Pair.Key, p_Pair => p_Pair.Value.Probe),
        };
        s_Grid.KeepProbesOfCells();
        return s_Grid;
    }

    /// <summary>
    /// What the corners of cells see, without those in walls or below the ground. Those on a surface move a little in front of it, because
    /// rounding decides on which side a ray starts.
    /// </summary>
    public Dictionary<Cell, (Probe Probe, float BackFaces, float OpenSky)> SeeCorners(IEnumerable<Cell> p_Cells, float p_CellSize)
    {
        const float c_Step = 0.001f;
        return p_Cells.SelectMany(p_Cell => ProbeGrid.Corners.Select(p_Corner => p_Cell + p_Corner)).Distinct().ToArray()
            .AsParallel().WithDegreeOfParallelism(p_Threads)
            .Select(p_Corner =>
            {
                var s_Position = p_Corner.ToVector() * p_CellSize;
                var s_Seen = See(s_Position, p_CellSize, out var s_Normal);
                return (Corner: p_Corner, Seen: s_Normal == Vector3.Zero ? s_Seen : See(s_Position + s_Normal * c_Step, p_CellSize, out _, true));
            })
            .Where(p_Pair => p_Pair.Seen.BackFaces <= c_MostBackFaces && p_Pair.Seen.Probe.Visibility != 0)
            .ToDictionary(p_Pair => p_Pair.Corner, p_Pair => p_Pair.Seen);
    }

    /// <summary>A point in the air before a surface, or null if it is in a wall.</summary>
    public Vector3? FindAir(Vector3 p_Position, Vector3 p_Normal, float p_CellSize)
    {
        const float c_SmallestDistance = 0.1f;
        const float c_LargestDistance = 0.8f;
        var s_Distance = p_Rays.Trace(p_Position + p_Normal * 0.02f, p_Normal, out var s_Hit) ? s_Hit.Distance / 2.0f : c_LargestDistance;
        var s_Air = p_Position + p_Normal * Math.Clamp(s_Distance, c_SmallestDistance, c_LargestDistance);
        return See(s_Air, p_CellSize, out _).BackFaces <= c_MostBackFaces ? s_Air : null;
    }

    /// <param name="p_UsePlacement">Chooses placements by their mesh and the largest side of their box.</param>
    private HashSet<Cell> FindCells(float p_CellSize, Func<Mesh, float, bool> p_UsePlacement)
    {
        var s_Placements = p_Scene.Meshes.SelectMany(p_Mesh => p_Mesh.Placements.Select(p_Placement => (Mesh: p_Mesh, Placement: p_Placement)));
        var s_Cells = new HashSet<Cell>();

        Parallel.ForEach(s_Placements, new ParallelOptions { MaxDegreeOfParallelism = p_Threads }, () => new HashSet<Cell>(),
            (s_Pair, _, s_Found) =>
            {
                var s_Vertices = Array.ConvertAll(s_Pair.Mesh.Vertices, p_Vertex => Vector3.Transform(p_Vertex, s_Pair.Placement));
                var s_Extent = s_Vertices.Aggregate(Vector3.Max) - s_Vertices.Aggregate(Vector3.Min);
                if (p_UsePlacement(s_Pair.Mesh, MathF.Max(s_Extent.X, MathF.Max(s_Extent.Y, s_Extent.Z))))
                    AddSurface(s_Found, s_Vertices, s_Pair.Mesh.Indices, MathF.Sign(s_Pair.Placement.GetDeterminant()), p_CellSize);

                return s_Found;
            },
            s_Found =>
            {
                lock (s_Cells)
                    s_Cells.UnionWith(s_Found);
            });

        s_Cells.RemoveWhere(p_Cell =>
        {
            var s_Middle = (p_Cell.ToVector() + new Vector3(0.5f)) * p_CellSize;
            return s_Middle.X <= p_Scene.Borders.X || s_Middle.Z <= p_Scene.Borders.Y || s_Middle.X >= p_Scene.Borders.Z || s_Middle.Z >= p_Scene.Borders.W || p_Covers?.Invoke(s_Middle) == false;
        });
        s_Cells.TrimExcess();
        return s_Cells;
    }

    private void AddSurface(HashSet<Cell> p_Cells, Vector3[] p_Vertices, int[] p_Indices, int p_Side, float p_CellSize)
    {
        for (var i = 0; i < p_Indices.Length; i += 3)
        {
            var a = p_Vertices[p_Indices[i]] / p_CellSize;
            var b = p_Vertices[p_Indices[i + 1]] / p_CellSize;
            var c = p_Vertices[p_Indices[i + 2]] / p_CellSize;
            // The normal of a mirrored placement points to the back
            var s_Normal = Vector3.Cross(b - a, c - a) * p_Side;
            if (s_Normal.Length() > 1e-9f)
                AddTriangle(p_Cells, a, b, c, Vector3.Normalize(s_Normal) * ReadOffset, p_Scene.Borders / p_CellSize);
        }
    }

    private static void AddTriangle(HashSet<Cell> p_Cells, Vector3 a, Vector3 b, Vector3 c, Vector3 p_Offset, Vector4 p_Box)
    {
        var s_Low = Vector3.Min(a, Vector3.Min(b, c));
        var s_High = Vector3.Max(a, Vector3.Max(b, c));
        if (s_High.X < p_Box.X || s_High.Z < p_Box.Y || s_Low.X > p_Box.Z || s_Low.Z > p_Box.W)
            return;

        var s_Longest = MathF.Max((b - a).Length(), MathF.Max((c - a).Length(), (c - b).Length()));
        if (s_Longest > 64.0f)
        {
            // The box leaves out most parts of a very large triangle
            var ab = (a + b) / 2.0f;
            var bc = (b + c) / 2.0f;
            var ca = (c + a) / 2.0f;
            AddTriangle(p_Cells, a, ab, ca, p_Offset, p_Box);
            AddTriangle(p_Cells, ab, b, bc, p_Offset, p_Box);
            AddTriangle(p_Cells, ca, bc, c, p_Offset, p_Box);
            AddTriangle(p_Cells, ab, bc, ca, p_Offset, p_Box);
            return;
        }

        var s_Steps = (int)MathF.Ceiling(s_Longest * 4.0f);
        for (var u = 0; u <= s_Steps; ++u)
        {
            for (var v = 0; v <= s_Steps - u; ++v)
                p_Cells.Add(Cell.At(a + (b - a) * ((float)u / s_Steps) + (c - a) * ((float)v / s_Steps) + p_Offset));
        }
    }

    /// <summary>What a point sees up to one cell away, the share of backs of surfaces, and the share of open sky above it.</summary>
    /// <param name="p_Normal">The sum of the normals of the surfaces on which the point lies. Two sheets back to back give zero.</param>
    /// <param name="p_IsMoved">If the point is not the corner of the probe.</param>
    private (Probe Probe, float BackFaces, float OpenSky) See(Vector3 p_Point, float p_CellSize, out Vector3 p_Normal, bool p_IsMoved = false)
    {
        const float c_Tolerance = 0.03f;
        const float c_Rounding = 0.0001f;
        var (s_Low, s_High) = (Vector3.Zero, Vector3.Zero);
        var s_Visibility = 0ul;
        var s_BackFaces = 0;
        var s_OpenSky = 0;

        for (var i = 0; i < 64; ++i)
        {
            var s_Offset = (new Vector3(i / 16, i / 4 % 4, i % 4) - new Vector3(1.5f)) * (p_CellSize / 2.0f);
            var s_Distance = s_Offset.Length();
            var s_IsHit = p_Rays.Trace(p_Point, s_Offset / s_Distance, out var s_Hit);

            if (!s_IsHit || s_Hit.Distance > s_Distance - c_Tolerance)
                s_Visibility |= 1ul << i;
            if (s_IsHit && p_Rays.IsBehindSurface(s_Hit, s_Offset / s_Distance))
                ++s_BackFaces;
            if (!s_IsHit && s_Offset.Y > 0.0f)
                ++s_OpenSky;
            if (s_IsHit && !s_Hit.IsBackFace && s_Hit.Distance < c_Rounding)
                (s_Low, s_High) = (Vector3.Min(s_Low, s_Hit.Normal), Vector3.Max(s_High, s_Hit.Normal));
        }

        p_Normal = s_Low + s_High;
        return (new Probe(s_Visibility, null, p_IsMoved ? p_Point : null), s_BackFaces / 64.0f, s_OpenSky / 32.0f);
    }
}
