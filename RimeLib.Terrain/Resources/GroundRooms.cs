using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// Finds the rooms and tunnels a level has below its ground. Frostbite 2 takes all below the ground's surface as solid and
/// throws out what stands there; its own levels have the ground below their tunnels. A soldier gets into a room through a hole in
/// the ground, or spawns in it, and goes on over the floors he can step, climb or drop to.
/// </summary>
public sealed class GroundRooms
{
    /// <summary>The side of the cells the floors are looked for in: a door is two wide.</summary>
    private const float c_Cell = 0.5f;

    /// <summary>The side of the tiles the triangles are sorted into, in cells.</summary>
    private const int c_Tile = 16;

    /// <summary>What a soldier needs above him to stand, and at least to crouch.</summary>
    private const float c_Standing = 1.8f, c_Crouched = 1.2f;

    /// <summary>Half as wide as a soldier is.</summary>
    private const float c_Radius = 0.4f;

    /// <summary>How far he gets up at once, and how far up or down a ladder or a shaft takes him.</summary>
    private const float c_Step = 1.3f, c_Shaft = 12;

    /// <summary>How far below a floor the ground is put.</summary>
    private const float c_Below = 1;

    /// <summary>A floor, on which one can stand, and what is above it.</summary>
    private readonly record struct Floor(float Y, float Ceiling);

    private readonly TerrainHeightmap m_Ground;
    private readonly Dictionary<(int, int), List<(Vector3 A, Vector3 B, Vector3 C)>> m_Triangles = [];
    private readonly Dictionary<(int, int), List<Floor>[]> m_Floors = [];

    /// <summary>The rooms' floors that were reached, by cell.</summary>
    private readonly Dictionary<(int X, int Z), List<float>> m_Reached = [];

    /// <summary>The samples that go down, by their index, with the height they get.</summary>
    public Dictionary<int, float> Lowered { get; } = [];

    /// <summary>How many separate areas of the ground are lowered.</summary>
    public int Count
    {
        get
        {
            var s_Left = Lowered.Keys.ToHashSet();
            var s_Count = 0;
            var s_Next = new Stack<int>();
            while (s_Left.Count > 0)
            {
                ++s_Count;
                s_Next.Push(s_Left.First());
                s_Left.Remove(s_Next.Peek());
                while (s_Next.TryPop(out var s_At))
                {
                    foreach (var s_Beside in new[] { s_At - 1, s_At + 1, s_At - m_Ground.Width, s_At + m_Ground.Width }.Where(s_Left.Remove))
                        s_Next.Push(s_Beside);
                }
            }
            return s_Count;
        }
    }

    /// <summary>How many square metres of floor were reached.</summary>
    public float Area => m_Reached.Sum(p_C => p_C.Value.Count) * c_Cell * c_Cell;

    /// <param name="p_Ground">The ground, of which a sample at zero is a hole.</param>
    /// <param name="p_Triangles">What the level collides with, seen from outside with their corners counterclockwise.</param>
    /// <param name="p_Spawns">Where soldiers stand from the start.</param>
    public GroundRooms(TerrainHeightmap p_Ground, IEnumerable<(Vector3 A, Vector3 B, Vector3 C)> p_Triangles, IEnumerable<Vector3> p_Spawns)
    {
        m_Ground = p_Ground;
        var s_Highest = Highest();
        foreach (var s_Triangle in p_Triangles)
            if (IsUnder(s_Triangle, s_Highest))
                Add(s_Triangle);

        var s_Next = new Queue<((int X, int Z) Cell, Floor Floor)>();
        foreach (var s_Spawn in p_Spawns)
        {
            var (x, z) = Cell(s_Spawn.X, s_Spawn.Z);
            var s_Near = (from i in Enumerable.Range(-1, 3) from j in Enumerable.Range(-1, 3) select (x + i, z + j))
                .SelectMany(p_C => Floors(p_C).Select(p_F => (Cell: p_C, Floor: p_F)))
                .Where(p_F => IsRoom(p_F.Cell, p_F.Floor) && MathF.Abs(p_F.Floor.Y - s_Spawn.Y) < c_Step).ToList();
            if (s_Near.Count > 0)
                Reach(s_Near.MinBy(p_F => MathF.Abs(p_F.Floor.Y - s_Spawn.Y)));
        }

        foreach (var s_Cell in HoleCells())
            foreach (var s_Floor in Floors(s_Cell))
                Reach((s_Cell, s_Floor));

        while (s_Next.TryDequeue(out var s_At))
            foreach (var s_Way in Ways(s_At.Cell, s_At.Floor))
                Reach(s_Way);

        Lower();

        void Reach(((int X, int Z) Cell, Floor Floor) p_At)
        {
            if (!m_Reached.TryGetValue(p_At.Cell, out var s_Known))
                m_Reached[p_At.Cell] = s_Known = [];
            if (s_Known.Contains(p_At.Floor.Y))
                return;

            s_Known.Add(p_At.Floor.Y);
            s_Next.Enqueue(p_At);
        }
    }

    /// <summary>Whether a floor is one of the rooms that were found.</summary>
    public bool IsReached(Vector3 p_Position) => m_Reached.TryGetValue(Cell(p_Position.X, p_Position.Z), out var s_Floors) && s_Floors.Exists(p_Y => MathF.Abs(p_Y - p_Position.Y) < c_Step);

    /// <summary>
    /// The surface over the rooms as it was, for a collision mesh in its place: the two triangles of each square between four samples of which one goes down,
    /// divided as Frostbite 2 divides it, but of none with a hole. With the square's lower corner, to look its material up.
    /// </summary>
    public IEnumerable<(Vector3 A, Vector3 B, Vector3 C, int Sample)> Surface()
    {
        var s_Squares = Lowered.Keys.SelectMany(p_S => new[] { p_S, p_S - 1, p_S - m_Ground.Width, p_S - m_Ground.Width - 1 }).ToHashSet();
        foreach (var s_Square in s_Squares.Order())
        {
            var (x, z) = (s_Square % m_Ground.Width, s_Square / m_Ground.Width);
            if (s_Square < 0 || x >= m_Ground.Width - 1 || z >= m_Ground.Height - 1)
                continue;

            var (s_00, s_10, s_01, s_11) = (Point(x, z), Point(x + 1, z), Point(x, z + 1), Point(x + 1, z + 1));
            if (s_00.Y == 0 || s_10.Y == 0 || s_01.Y == 0 || s_11.Y == 0)
                continue;

            yield return (s_00, s_01, s_11, s_Square);
            yield return (s_00, s_11, s_10, s_Square);
        }
    }

    /// <summary>The height the ground gets where a sample stands for the square from it to the next ones, a distance away; null where it stays.</summary>
    public float? HeightAt(double p_X, double p_Z, double p_Step)
    {
        float? s_Lowest = null;
        var (x, z) = ((int)System.Math.Round((p_X - m_Ground.MinX) / m_Ground.Spacing), (int)System.Math.Round((p_Z - m_Ground.MinZ) / m_Ground.Spacing));
        var s_Wide = System.Math.Max(1, (int)System.Math.Round(p_Step / m_Ground.Spacing));
        for (var i = System.Math.Max(z, 0); i < System.Math.Min(z + s_Wide, m_Ground.Height); ++i)
            for (var j = System.Math.Max(x, 0); j < System.Math.Min(x + s_Wide, m_Ground.Width); ++j)
                if (Lowered.TryGetValue(i * m_Ground.Width + j, out var s_Height) && !(s_Lowest <= s_Height))
                    s_Lowest = s_Height;
        return s_Lowest;
    }

    private Vector3 Point(int p_X, int p_Z) => new((float)(m_Ground.MinX + p_X * m_Ground.Spacing), m_Ground.Samples[p_Z * m_Ground.Width + p_X] * m_Ground.HeightScale,
        (float)(m_Ground.MinZ + p_Z * m_Ground.Spacing));

    private static (int X, int Z) Cell(float p_X, float p_Z) => ((int)MathF.Floor(p_X / c_Cell), (int)MathF.Floor(p_Z / c_Cell));
    private static Vector2 Middle((int X, int Z) p_Cell) => new((p_Cell.X + 0.5f) * c_Cell, (p_Cell.Z + 0.5f) * c_Cell);
    private static (int, int) Tile((int X, int Z) p_Cell) => (p_Cell.X >> 4, p_Cell.Z >> 4);

    /// <summary>How high the ground is at a place; null outside it, zero where one of the samples around is a hole.</summary>
    private float? GroundAt(Vector2 p_At)
    {
        var (u, v) = ((p_At.X - m_Ground.MinX) / m_Ground.Spacing, (p_At.Y - m_Ground.MinZ) / m_Ground.Spacing);
        var (x, z) = ((int)System.Math.Floor(u), (int)System.Math.Floor(v));
        if (x < 0 || z < 0 || x >= m_Ground.Width - 1 || z >= m_Ground.Height - 1)
            return null;

        var (s_00, s_10, s_01, s_11) = (Point(x, z).Y, Point(x + 1, z).Y, Point(x, z + 1).Y, Point(x + 1, z + 1).Y);
        if (s_00 == 0 || s_10 == 0 || s_01 == 0 || s_11 == 0)
            return 0;

        var (fx, fz) = ((float)(u - x), (float)(v - z));
        return fx > fz ? s_00 + fx * (s_10 - s_00) + fz * (s_11 - s_10) : s_00 + fz * (s_01 - s_00) + fx * (s_11 - s_01);
    }

    /// <summary>Whether a soldier on the floor has the ground above his head, or none around him.</summary>
    private bool IsRoom((int X, int Z) p_Cell, Floor p_Floor) => GroundAt(Middle(p_Cell)) is { } s_Ground && (s_Ground == 0 || s_Ground > p_Floor.Y + c_Standing);

    /// <summary>How high the ground gets in each block of samples, to leave out what is all above it.</summary>
    private float[] Highest()
    {
        var s_Highest = new float[Blocks(m_Ground.Width) * Blocks(m_Ground.Height)];
        for (var i = 0; i < m_Ground.Samples.Length; ++i)
        {
            ref var s_Block = ref s_Highest[i / m_Ground.Width / c_Block * Blocks(m_Ground.Width) + i % m_Ground.Width / c_Block];
            s_Block = MathF.Max(s_Block, m_Ground.Samples[i] * m_Ground.HeightScale);
        }
        return s_Highest;
    }

    /// <summary>How many samples along a side of the blocks have one height to compare with.</summary>
    private const int c_Block = 16;

    private static int Blocks(int p_Samples) => (p_Samples + c_Block - 1) / c_Block;

    private bool IsUnder((Vector3 A, Vector3 B, Vector3 C) p_Triangle, float[] p_Highest)
    {
        var s_Min = Vector3.Min(Vector3.Min(p_Triangle.A, p_Triangle.B), p_Triangle.C);
        var s_Max = Vector3.Max(Vector3.Max(p_Triangle.A, p_Triangle.B), p_Triangle.C);
        if (!float.IsFinite(s_Min.X + s_Min.Y + s_Min.Z + s_Max.X + s_Max.Y + s_Max.Z))
            return false;

        int Block(double p_At, double p_From, int p_Samples) => (int)System.Math.Clamp((p_At - p_From) / m_Ground.Spacing / c_Block, 0, Blocks(p_Samples) - 1);
        for (var z = Block(s_Min.Z, m_Ground.MinZ, m_Ground.Height); z <= Block(s_Max.Z, m_Ground.MinZ, m_Ground.Height); ++z)
            for (var x = Block(s_Min.X, m_Ground.MinX, m_Ground.Width); x <= Block(s_Max.X, m_Ground.MinX, m_Ground.Width); ++x)
                if (p_Highest[z * Blocks(m_Ground.Width) + x] > s_Min.Y)
                    return true;
        return false;
    }

    private void Add((Vector3 A, Vector3 B, Vector3 C) p_Triangle)
    {
        var s_Min = Vector3.Min(Vector3.Min(p_Triangle.A, p_Triangle.B), p_Triangle.C);
        var s_Max = Vector3.Max(Vector3.Max(p_Triangle.A, p_Triangle.B), p_Triangle.C);
        var (s_From, s_To) = (Tile(Cell(s_Min.X - c_Cell, s_Min.Z - c_Cell)), Tile(Cell(s_Max.X + c_Cell, s_Max.Z + c_Cell)));
        for (var x = s_From.Item1; x <= s_To.Item1; ++x)
        {
            for (var z = s_From.Item2; z <= s_To.Item2; ++z)
            {
                if (!m_Triangles.TryGetValue((x, z), out var s_Tile))
                    m_Triangles[(x, z)] = s_Tile = [];
                s_Tile.Add(p_Triangle);
            }
        }
    }

    /// <summary>The floors in the middle of a cell. What faces up is one where it leaves room to crouch.</summary>
    private List<Floor> Floors((int X, int Z) p_Cell)
    {
        var s_Tile = Tile(p_Cell);
        if (!m_Floors.TryGetValue(s_Tile, out var s_Cells))
            m_Floors[s_Tile] = s_Cells = AllFloors(s_Tile);
        return s_Cells[(p_Cell.Z & 15) * c_Tile + (p_Cell.X & 15)];
    }

    private List<Floor>[] AllFloors((int X, int Z) p_Tile)
    {
        var s_Crossed = Enumerable.Range(0, c_Tile * c_Tile).Select(_ => new List<(float Y, bool Up)>()).ToArray();
        foreach (var (a, b, c) in m_Triangles.GetValueOrDefault(p_Tile) ?? [])
        {
            var s_Normal = Vector3.Cross(b - a, c - a);
            if (s_Normal.Y == 0)
                continue;

            var s_Up = s_Normal.Y > 0.5f * s_Normal.Length();
            var (s_Min, s_Max) = (Cell(MathF.Min(a.X, MathF.Min(b.X, c.X)), MathF.Min(a.Z, MathF.Min(b.Z, c.Z))), Cell(MathF.Max(a.X, MathF.Max(b.X, c.X)), MathF.Max(a.Z, MathF.Max(b.Z, c.Z))));
            for (var z = System.Math.Max(s_Min.Z, p_Tile.Z * c_Tile); z <= System.Math.Min(s_Max.Z, p_Tile.Z * c_Tile + c_Tile - 1); ++z)
            {
                for (var x = System.Math.Max(s_Min.X, p_Tile.X * c_Tile); x <= System.Math.Min(s_Max.X, p_Tile.X * c_Tile + c_Tile - 1); ++x)
                {
                    var s_At = Middle((x, z));
                    if (Inside(a, b, c, s_At) is { } y)
                        s_Crossed[(z & 15) * c_Tile + (x & 15)].Add((y, s_Up));
                }
            }
        }

        return s_Crossed.Select(p_C =>
        {
            p_C.Sort();
            return Enumerable.Range(0, p_C.Count).Where(i => p_C[i].Up).Select(i => new Floor(p_C[i].Y, i + 1 < p_C.Count ? p_C[i + 1].Y : float.MaxValue))
                .Where(p_F => p_F.Ceiling - p_F.Y >= c_Crouched).ToList();
        }).ToArray();
    }

    /// <summary>How high a triangle is over a place, or null beside it.</summary>
    private static float? Inside(Vector3 a, Vector3 b, Vector3 c, Vector2 p_At)
    {
        var s_All = (b.X - a.X) * (c.Z - a.Z) - (c.X - a.X) * (b.Z - a.Z);
        if (s_All == 0)
            return null;

        var u = ((p_At.X - a.X) * (c.Z - a.Z) - (c.X - a.X) * (p_At.Y - a.Z)) / s_All;
        var v = ((b.X - a.X) * (p_At.Y - a.Z) - (p_At.X - a.X) * (b.Z - a.Z)) / s_All;
        return u < 0 || v < 0 || u + v > 1 ? null : a.Y + u * (b.Y - a.Y) + v * (c.Y - a.Y);
    }

    /// <summary>The floors beside a cell one gets to from one of its own.</summary>
    private IEnumerable<((int X, int Z) Cell, Floor Floor)> Ways((int X, int Z) p_Cell, Floor p_From)
    {
        foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
        {
            var s_Cell = (p_Cell.X + dx, p_Cell.Z + dz);
            foreach (var s_To in Floors(s_Cell))
            {
                var (s_Low, s_High) = p_From.Y < s_To.Y ? (p_From, s_To) : (s_To, p_From);
                var s_Rise = s_High.Y - s_Low.Y;
                // Up a ladder or down a shaft, the lower place has to be open as far as the higher one.
                if (s_Rise > c_Shaft || s_Low.Ceiling < s_High.Y + c_Crouched || !IsRoom(s_Cell, s_To))
                    continue;

                if (s_Rise <= c_Step ? !IsBlocked(p_Cell, s_Cell, s_High.Y + 1) : !IsBlocked(p_Cell, s_Cell, s_High.Y + 0.5f) && !IsBlocked(p_Cell, s_Cell, s_High.Y + 1))
                    yield return (s_Cell, s_To);
            }
        }
    }

    /// <summary>Whether something is between the middles of two cells, at a height.</summary>
    private bool IsBlocked((int X, int Z) p_From, (int X, int Z) p_To, float p_Y)
    {
        var (s_From, s_To) = (Middle(p_From), Middle(p_To));
        var (o, d) = (new Vector3(s_From.X, p_Y, s_From.Y), new Vector3(s_To.X - s_From.X, 0, s_To.Y - s_From.Y));
        foreach (var (a, b, c) in m_Triangles.GetValueOrDefault(Tile(p_From)) ?? [])
        {
            if (MathF.Min(a.Y, MathF.Min(b.Y, c.Y)) > p_Y || MathF.Max(a.Y, MathF.Max(b.Y, c.Y)) < p_Y)
                continue;

            var (e, f) = (b - a, c - a);
            var h = Vector3.Cross(d, f);
            var s_Slope = Vector3.Dot(e, h);
            if (MathF.Abs(s_Slope) < 1e-9f)
                continue;

            var s = o - a;
            var u = Vector3.Dot(s, h) / s_Slope;
            var q = Vector3.Cross(s, e);
            var v = Vector3.Dot(d, q) / s_Slope;
            var t = Vector3.Dot(f, q) / s_Slope;
            if (u >= 0 && v >= 0 && u + v <= 1 && t >= 0 && t <= 1)
                return true;
        }
        return false;
    }

    private IEnumerable<(int X, int Z)> HoleCells()
    {
        var s_Cells = new HashSet<(int, int)>();
        for (var i = 0; i < m_Ground.Samples.Length; ++i)
        {
            if (m_Ground.Samples[i] != 0)
                continue;

            var s_At = Point(i % m_Ground.Width, i / m_Ground.Width);
            var (s_From, s_To) = (Cell(s_At.X - (float)m_Ground.Spacing, s_At.Z - (float)m_Ground.Spacing), Cell(s_At.X + (float)m_Ground.Spacing, s_At.Z + (float)m_Ground.Spacing));
            for (var x = s_From.X; x <= s_To.X; ++x)
                for (var z = s_From.Z; z <= s_To.Z; ++z)
                    if (m_Triangles.ContainsKey(Tile((x, z))) && GroundAt(Middle((x, z))) == 0)
                        s_Cells.Add((x, z));
        }
        return s_Cells;
    }

    /// <summary>
    /// Puts the ground below each floor that was reached, wherever a triangle of it is above a soldier or beside him: all corners of
    /// those his width touches.
    /// </summary>
    private void Lower()
    {
        var s_Reach = c_Radius + c_Cell * 0.71f;
        var s_Spacing = (float)m_Ground.Spacing;
        foreach (var (s_Cell, s_Floors) in m_Reached)
        {
            var s_At = Middle(s_Cell);
            var s_Height = s_Floors.Min() - c_Below;
            var (s_X0, s_X1) = ((int)System.Math.Floor((s_At.X - s_Reach - m_Ground.MinX) / s_Spacing), (int)System.Math.Ceiling((s_At.X + s_Reach - m_Ground.MinX) / s_Spacing));
            var (s_Z0, s_Z1) = ((int)System.Math.Floor((s_At.Y - s_Reach - m_Ground.MinZ) / s_Spacing), (int)System.Math.Ceiling((s_At.Y + s_Reach - m_Ground.MinZ) / s_Spacing));
            for (var z = System.Math.Max(s_Z0, 0); z <= System.Math.Min(s_Z1, m_Ground.Height - 1); ++z)
            {
                for (var x = System.Math.Max(s_X0, 0); x <= System.Math.Min(s_X1, m_Ground.Width - 1); ++x)
                {
                    var s_Sample = z * m_Ground.Width + x;
                    var s_Was = m_Ground.Samples[s_Sample] * m_Ground.HeightScale;
                    // Beside a hole the ground may be the floor itself, as outside a tunnel's mouth.
                    if (s_Was == 0 || s_Was <= s_Floors.Max() + 0.3f)
                        continue;

                    Lowered[s_Sample] = MathF.Min(Lowered.GetValueOrDefault(s_Sample, float.MaxValue), MathF.Max(s_Height, m_Ground.HeightScale));
                }
            }
        }
    }
}
