using System.Numerics;

namespace LightBaker;

/// <summary>Finds random places in a level at which the light of the grids is checked.</summary>
public sealed class PlaceSampler(Scene p_Scene, EmbreeScene p_Rays, int p_Threads)
{
    private const int c_TrianglesPerPiece = 4096;

    /// <summary>The surfaces of the level in pieces that take about the same time.</summary>
    private readonly (Mesh Mesh, Matrix4x4 Placement, int FirstTriangle)[] m_Pieces =
    [
        .. from s_Mesh in p_Scene.Meshes
           where s_Mesh.Name != "terrain_far"
           from s_Placement in s_Mesh.Placements
           from s_Piece in Enumerable.Range(0, (s_Mesh.Materials.Length + c_TrianglesPerPiece - 1) / c_TrianglesPerPiece)
           select (s_Mesh, s_Placement, s_Piece * c_TrianglesPerPiece),
    ];

    public int PieceCount => m_Pieces.Length;

    /// <summary>Places on surfaces that somebody can see: two for each square metre in rooms and under roofs, a quarter of that elsewhere.</summary>
    public List<(Vector3 Position, Vector3 Normal)> FindOnSurfaces(ProbeGrid p_Rooms)
    {
        const float c_PlacesPerSquareMetre = 2.0f;
        const float c_ShareUnderSky = 0.25f;
        const int c_MostBacks = 1;
        const float c_SmallestSpace = 1.0f;
        var s_Found = new (Vector3, Vector3)[PieceCount][];

        Parallel.For(0, PieceCount, new ParallelOptions { MaxDegreeOfParallelism = p_Threads }, i =>
        {
            s_Found[i] = FindInPiece(i, c_PlacesPerSquareMetre, (_, _) => true, new Random(i)).Where(p_Place =>
            {
                var s_Random = new Random((int)LightPath.Seed(p_Place.Position));
                return (p_Rooms.Cells.Contains(p_Rooms.GetCellOfSurface(p_Place.Position, p_Place.Normal)) || s_Random.NextSingle() < c_ShareUnderSky || IsUnderRoof(p_Place.Position, p_Place.Normal, s_Random)) &&
                       IsVisible(p_Place.Position, p_Place.Normal, c_MostBacks, c_SmallestSpace, s_Random);
            }).ToArray();
        });

        // Without the pool that a collection expression leaves behind
        var s_All = new List<(Vector3, Vector3)>(s_Found.Sum(p_Places => p_Places.Length));
        foreach (var s_Places in s_Found)
            s_All.AddRange(s_Places);

        return s_All;
    }

    /// <summary>Places in the air of rooms with any normal, as the body of a soldier has them.</summary>
    public (Vector3 Position, Vector3 Normal)[] FindInAir(ProbeGrid p_Rooms)
    {
        const int c_PlacesPerCell = 8;
        const int c_RaysPerPlace = 64;
        const float c_SmallestDistance = 0.3f;

        return p_Rooms.Cells.Order().AsParallel().AsOrdered().WithDegreeOfParallelism(p_Threads).SelectMany(p_Cell =>
        {
            var s_Random = new Random((int)LightPath.Seed(p_Cell.ToVector()));
            return Enumerable.Range(0, c_PlacesPerCell)
                .Select(_ => (Position: (p_Cell.ToVector() + new Vector3(s_Random.NextSingle(), s_Random.NextSingle(), s_Random.NextSingle())) * p_Rooms.CellSize, Normal: FindDirection(s_Random)))
                .Where(p_Place => Enumerable.Range(0, c_RaysPerPlace).All(_ =>
                    !p_Rays.Trace(p_Place.Position, FindDirection(s_Random), out var s_Hit) || (s_Hit.Distance > c_SmallestDistance && !s_Hit.IsBackFace)))
                .ToArray();
        }).ToArray();
    }

    /// <summary>The lowest and the highest X of each piece.</summary>
    public (float Low, float High)[] FindExtents()
    {
        var s_Extents = new (float, float)[PieceCount];
        Parallel.For(0, PieceCount, new ParallelOptions { MaxDegreeOfParallelism = p_Threads }, i =>
        {
            var (s_Low, s_High) = (float.MaxValue, float.MinValue);
            foreach (var (a, b, c) in GetTriangles(i))
            {
                s_Low = MathF.Min(s_Low, MathF.Min(a.X, MathF.Min(b.X, c.X)));
                s_High = MathF.Max(s_High, MathF.Max(a.X, MathF.Max(b.X, c.X)));
            }

            s_Extents[i] = (s_Low, s_High);
        });
        return s_Extents;
    }

    /// <summary>Random places on one piece of the surfaces.</summary>
    /// <param name="p_IsUsed">Chooses parts of triangles by the lowest and the highest corner of their box.</param>
    public IEnumerable<(Vector3 Position, Vector3 Normal)> FindInPiece(int p_Piece, float p_Density, Func<Vector3, Vector3, bool> p_IsUsed, Random p_Random)
    {
        var s_Side = MathF.Sign(m_Pieces[p_Piece].Placement.GetDeterminant());

        foreach (var (a, b, c) in GetTriangles(p_Piece))
        {
            foreach (var s_Place in FindOnTriangle(a, b, c, s_Side, p_Density, p_IsUsed, p_Random))
                yield return s_Place;
        }
    }

    private IEnumerable<(Vector3, Vector3, Vector3)> GetTriangles(int p_Piece)
    {
        var (s_Mesh, s_Placement, s_First) = m_Pieces[p_Piece];
        var s_End = Math.Min(s_First + c_TrianglesPerPiece, s_Mesh.Materials.Length) * 3;

        for (var i = s_First * 3; i < s_End; i += 3)
        {
            yield return (Vector3.Transform(s_Mesh.Vertices[s_Mesh.Indices[i]], s_Placement),
                Vector3.Transform(s_Mesh.Vertices[s_Mesh.Indices[i + 1]], s_Placement),
                Vector3.Transform(s_Mesh.Vertices[s_Mesh.Indices[i + 2]], s_Placement));
        }
    }

    private IEnumerable<(Vector3 Position, Vector3 Normal)> FindOnTriangle(
        Vector3 a, Vector3 b, Vector3 c, int p_Side, float p_Density, Func<Vector3, Vector3, bool> p_IsUsed, Random p_Random)
    {
        const float c_LargestSide = 4.0f;
        var s_Low = Vector3.Min(a, Vector3.Min(b, c));
        var s_High = Vector3.Max(a, Vector3.Max(b, c));
        if (s_High.X <= p_Scene.Borders.X || s_High.Z <= p_Scene.Borders.Y || s_Low.X >= p_Scene.Borders.Z || s_Low.Z >= p_Scene.Borders.W)
            yield break;

        var s_Size = s_High - s_Low;
        if (MathF.Max(s_Size.X, MathF.Max(s_Size.Y, s_Size.Z)) > c_LargestSide)
        {
            // The box leaves out most parts of a very large triangle
            var ab = (a + b) / 2.0f;
            var bc = (b + c) / 2.0f;
            var ca = (c + a) / 2.0f;
            foreach (var (p, q, r) in new[] { (a, ab, ca), (ab, b, bc), (ca, bc, c), (ab, bc, ca) })
            {
                foreach (var s_Place in FindOnTriangle(p, q, r, p_Side, p_Density, p_IsUsed, p_Random))
                    yield return s_Place;
            }

            yield break;
        }

        if (!p_IsUsed(s_Low, s_High))
            yield break;

        var s_Normal = Vector3.Cross(b - a, c - a) * p_Side;
        var s_DoubleArea = s_Normal.Length();
        var s_Count = (int)(s_DoubleArea / 2.0f * p_Density + p_Random.NextSingle());

        for (var k = 0; k < s_Count; ++k)
        {
            var (u, v) = (p_Random.NextSingle(), p_Random.NextSingle());
            if (u + v > 1.0f)
                (u, v) = (1.0f - u, 1.0f - v);

            var s_Position = a + (b - a) * u + (c - a) * v;
            if (s_Position.X > p_Scene.Borders.X && s_Position.Z > p_Scene.Borders.Y && s_Position.X < p_Scene.Borders.Z && s_Position.Z < p_Scene.Borders.W)
                yield return (s_Position, s_Normal / s_DoubleArea);
        }
    }

    private bool IsUnderRoof(Vector3 p_Position, Vector3 p_Normal, Random p_Random)
    {
        const int c_Rays = 16;
        const int c_HitsOfRoof = 12;
        var s_Hits = 0;

        for (var i = 0; i < c_Rays; ++i)
        {
            var s_Direction = FindDirection(p_Random);
            if (p_Rays.Trace(p_Position + p_Normal * 0.1f, s_Direction with { Y = MathF.Abs(s_Direction.Y) }, out _))
                ++s_Hits;
        }

        return s_Hits > c_HitsOfRoof;
    }

    /// <summary>If a surface is neither within a wall nor in a narrow gap.</summary>
    /// <param name="p_MostBacks">Of 16 rays.</param>
    public bool IsVisible(Vector3 p_Position, Vector3 p_Normal, int p_MostBacks, float p_SmallestSpace, Random p_Random)
    {
        const int c_Rays = 16;
        var s_Backs = 0;
        var s_Near = 0;

        for (var i = 0; i < c_Rays; ++i)
        {
            var s_Direction = Vector3.Normalize(p_Normal * 1.01f + FindDirection(p_Random));
            if (!p_Rays.Trace(p_Position + p_Normal * 0.02f, s_Direction, out var s_Hit))
                continue;

            if (p_Rays.IsBehindSurface(s_Hit, s_Direction))
                ++s_Backs;
            if (s_Hit.Distance < p_SmallestSpace)
                ++s_Near;
        }

        return s_Backs <= p_MostBacks && s_Near < c_Rays / 2;
    }

    public static Vector3 FindDirection(Random p_Random)
    {
        var s_Height = p_Random.NextSingle() * 2.0f - 1.0f;
        var (s_Sin, s_Cos) = LightPath.SinCos(p_Random.NextSingle());
        var s_Radius = MathF.Sqrt(1.0f - s_Height * s_Height);
        return new Vector3(s_Cos * s_Radius, s_Height, s_Sin * s_Radius);
    }
}
