using System.Diagnostics;
using System.Numerics;

namespace LightBaker;

/// <summary>A wall that can break, or a pair of them. The placements that go, and the damaged ones that come.</summary>
/// <param name="Position">The probes near it are baked.</param>
/// <param name="Pair">The places of the walls of a pair.</param>
public sealed record Wall(Vector3 Position, int[] Gone, int[] Shown, params Vector3[] Pair)
{
    private const int c_WholeModel = 0xffff;

    private readonly Vector3[] m_Places = [.. Pair, Position];

    /// <summary>The names by which the game finds the wall: its mesh, the place of the model and the number of the part.</summary>
    public string Mesh { get; init; } = "";
    public Vector3 Place { get; init; }
    public int Part { get; init; }

    /// <summary>A whole building that falls.</summary>
    public bool IsFall => Part == c_WholeModel;

    /// <summary>Both walls, to bake the probes near a place.</summary>
    public Wall With(Wall p_Other, Vector3 p_Place) => new(p_Place, [.. Gone, .. p_Other.Gone], [.. Shown, .. p_Other.Shown], Position, p_Other.Position);

    public bool IsFartherThan(float p_Distance, Wall p_Other)
    {
        foreach (var a in m_Places)
        {
            foreach (var b in p_Other.m_Places)
            {
                if (Vector3.Distance(a, b) <= p_Distance)
                    return false;
            }
        }

        return true;
    }
}

/// <summary>Finds which light changes at which probe when a wall of the level breaks, or two of them.</summary>
public sealed class WallBaker
{
    private const float c_Reach = 20.0f;
    /// <summary>Light that goes from one wall to the probes of another one stays below the limit from here on.</summary>
    private const float c_Apart = 40.0f + c_Reach;
    private const float c_SmallestLight = 0.0005f;
    private const int c_ManyRays = 2048;

    /// <summary>Gives what to store, or null.</summary>
    private delegate WallChange? Encoder(int p_Wall, int p_Grid, Cell p_Corner, GridLight p_Before, double[] p_Change);

    /// <summary>Walls far from each other, which share one scene.</summary>
    private sealed class WallGroup
    {
        public List<int> Walls { get; } = [];
        /// <summary>The probes at which a wall can change the light.</summary>
        public List<(int Wall, int Probe)> Probes { get; set; } = [];
    }

    private readonly ProbeGrid[] m_Grids;
    private readonly GpuBaker m_Baker;
    private readonly Scene m_Scene;
    private readonly int m_Threads;

    private readonly (int Grid, Cell Corner, Vector3 Position)[] m_Probes;

    /// <param name="p_Baker">Of the same scene.</param>
    /// <param name="p_Scene">The level with its hidden placements.</param>
    public WallBaker(ProbeGrid[] p_Grids, GpuBaker p_Baker, Scene p_Scene, int p_Threads)
    {
        (m_Grids, m_Baker, m_Scene, m_Threads) = (p_Grids, p_Baker, p_Scene, p_Threads);

        m_Probes = [.. p_Grids.SelectMany((p_Grid, i) => p_Grid.Probes.Keys.Order().Select(p_Corner => (i, p_Corner, p_Grid.GetPosition(p_Corner))))];
    }

    public WallFile Bake()
    {
        var s_File = new WallFile(m_Scene.Walls);
        var s_Alone = BakeWalls(m_Scene.Walls, _ => true, s_File.Encode);
        s_File.Add(s_Alone);

        var (s_Pairs, s_Stops) = SearchPairs();
        var s_ByPlace = s_Alone.ToDictionary(p_Change => (p_Change.First, p_Change.Grid, p_Change.Corner));

        // A pair counts from 1 stop. The rest is room for the noise of both bakes
        const float c_SmallestStops = 0.7f;
        Wall[] s_PairsAsWalls = [.. s_Pairs.Select(p_Pair => m_Scene.Walls[p_Pair.A].With(m_Scene.Walls[p_Pair.B], m_Probes[p_Pair.Probe].Position))];
        var s_Both = BakeWalls(s_PairsAsWalls, i => s_Stops[i] > c_SmallestStops, (p_Pair, p_Grid, p_Corner, p_Before, p_Change) =>
        {
            var (a, b, _) = s_Pairs[p_Pair];
            return s_File.EncodePair(a, b, p_Grid, p_Corner, p_Before, p_Change, s_ByPlace.GetValueOrDefault((a, p_Grid, p_Corner)), s_ByPlace.GetValueOrDefault((b, p_Grid, p_Corner)));
        });
        s_File.Add(s_Both);

        Console.WriteLine($"stored: {s_Alone.Length} changes of walls, {s_Both.Length} of {s_Both.DistinctBy(p_Change => (p_Change.First, p_Change.Second)).Count()} pairs");
        return s_File;
    }

    /// <summary>Adds what the holes show of the lamps that break, which goes away when wall and lamp are gone.</summary>
    /// <param name="p_Lamps">With their numbers in the file, which has their changes for standing walls.</param>
    public void BakeLamps(WallFile p_File, (int Number, Lamp Lamp)[] p_Lamps)
    {
        const uint c_LampBit = 1u << GridLight.PartCount - 1;
        var s_Clock = Stopwatch.StartNew();
        var s_ByProbe = p_File.FindChanges();
        var s_Lamps = p_Lamps.ToDictionary();

        // Every hole through which light of lamps comes to a probe, with each lamp near the probe
        var s_Near = m_Probes.SelectMany((p_Probe, i) => from s_Wall in s_ByProbe[(p_Probe.Grid, p_Probe.Corner)]
                                                         where s_Wall.First < m_Scene.Walls.Length && s_Wall.Second < 0 && (s_Wall.Parts & c_LampBit) != 0
                                                         from s_Lamp in p_Lamps
                                                         where Vector3.Distance(s_Lamp.Lamp.Position, p_Probe.Position) < BreakableLampBaker.Reach
                                                         select (Probe: i, Wall: s_Wall, Lamp: s_Lamp.Number))
            .ToLookup(p_Near => (p_Near.Wall.First, p_Near.Lamp));
        var s_Pairs = s_Near.Select(p_Pair => p_Pair.Key).ToArray();
        var s_Walls = Array.ConvertAll(s_Pairs, p_Pair => m_Scene.Walls[p_Pair.First].With(new Wall(s_Lamps[p_Pair.Lamp].Position, [], []), m_Scene.Walls[p_Pair.First].Position));

        m_Baker.SetRays(c_ManyRays);
        var s_Lights = new List<(int Probe, WallChange Wall, int Lamp, GridLight Light)>();
        foreach (var s_Group in MakeGroups(s_Walls))
        {
            var s_OfGroup = s_Group.Walls.SelectMany(i => s_Near[s_Pairs[i]]).ToArray();
            var s_Probes = Array.ConvertAll(s_OfGroup, p_Near => p_Near.Probe);
            m_Baker.SetLamps([.. s_Group.Walls.Select(i => s_Lamps[s_Pairs[i].Lamp])]);
            var s_Closed = BakeProbes(s_Probes, m_Scene.Hidden, p_Light => GridLight.OfLamps(p_Light.Parts[^1]));
            var s_Open = BakeProbes(s_Probes, FindHidden([.. s_Group.Walls.Select(i => s_Walls[i])]), p_Light => GridLight.OfLamps(p_Light.Parts[^1]));
            for (var i = 0; i < s_OfGroup.Length; ++i)
            {
                s_Open[i].Add(s_Closed[i], -1.0f);
                s_Lights.Add((s_OfGroup[i].Probe, s_OfGroup[i].Wall, s_OfGroup[i].Lamp, s_Open[i]));
            }
        }

        WallChange[] s_Changes = [.. s_Lights.GroupBy(p_Light => (p_Light.Probe, p_Light.Wall)).AsParallel().AsOrdered().WithDegreeOfParallelism(m_Threads).SelectMany(p_Hole =>
        {
            var ((s_Probe, s_Wall), (s_Grid, s_Corner, _)) = (p_Hole.Key, m_Probes[p_Hole.Key.Probe]);
            return p_File.EncodeLampsOfHole(s_Wall, m_Grids[s_Grid].Probes[s_Corner].Light!, [.. p_Hole.Select(p_Light => (p_Light.Lamp, p_Light.Light))],
                s_ByProbe[(s_Grid, s_Corner)].Where(p_Change => s_Lamps.ContainsKey(p_Change.First)));
        })];
        p_File.Add(s_Changes);

        Console.WriteLine($"lamps behind walls: {s_Clock.Elapsed.TotalSeconds:F2} s for {s_Pairs.Length} pairs, {s_Changes.Length} changes of {s_Changes.DistinctBy(p_Change => (p_Change.First, p_Change.Second)).Count()}");
    }

    private static (int X, int Z) FindSquare(Vector3 p_Position) => ((int)MathF.Floor(p_Position.X / c_Reach), (int)MathF.Floor(p_Position.Z / c_Reach));

    /// <summary>The placements that are hidden without these walls.</summary>
    private HashSet<int> FindHidden(IReadOnlyCollection<Wall> p_Broken)
    {
        var s_Hidden = m_Scene.Hidden.Concat(p_Broken.SelectMany(p_Wall => p_Wall.Gone)).ToHashSet();
        s_Hidden.ExceptWith(p_Broken.SelectMany(p_Wall => p_Wall.Shown));
        return s_Hidden;
    }

    /// <summary>The light of probes, each with the same paths every time, so that only the hidden placements make a difference.</summary>
    private T[] BakeProbes<T>(int[] p_Probes, IReadOnlySet<int> p_Hidden, Func<GridLight, T> p_Select)
    {
        m_Baker.SetHidden(p_Hidden);
        return [.. m_Baker.Bake(Array.ConvertAll(p_Probes, i => m_Probes[i].Position), false, p_Probes)
            .SelectMany(p_Batch => p_Batch.AsParallel().AsOrdered().WithDegreeOfParallelism(m_Threads).Select(p_Parts => p_Select(new GridLight(p_Parts))).ToArray())];
    }

    /// <summary>Bakes the change of each wall at the probes near it.</summary>
    /// <param name="p_CanChange">Leaves out probes.</param>
    private WallChange[] BakeWalls(Wall[] p_Walls, Func<int, bool> p_CanChange, Encoder p_Encode)
    {
        const int c_FewRays = 256;
        var s_Groups = MakeGroups(p_Walls);

        // Few rays leave out most probes
        m_Baker.SetRays(c_FewRays);
        FindProbes(p_Walls, s_Groups, p_CanChange);
        BakeGroups(p_Walls, s_Groups, c_FewRays, 0.05f, null);
        return BakeGroups(p_Walls, s_Groups, c_ManyRays, 0.2f, p_Encode);
    }

    private static List<WallGroup> MakeGroups(Wall[] p_Walls)
    {
        var s_Groups = new List<WallGroup>();
        for (var i = 0; i < p_Walls.Length; ++i)
        {
            var s_Group = s_Groups.Find(p_Group => p_Group.Walls.All(k => p_Walls[k].IsFartherThan(c_Apart, p_Walls[i])));
            if (s_Group == null)
                s_Groups.Add(s_Group = new WallGroup());

            s_Group.Walls.Add(i);
        }

        return s_Groups;
    }

    /// <summary>Gives each group the probes near its walls whose paths meet something that the group changes.</summary>
    private void FindProbes(Wall[] p_Walls, List<WallGroup> p_Groups, Func<int, bool> p_CanChange)
    {
        // In squares as large as the reach of a wall
        var s_Walls = p_Groups.SelectMany(p_Group => p_Group.Walls.Select(i => (Wall: i, p_Walls[i].Position, Group: p_Group))).ToLookup(p_Wall => FindSquare(p_Wall.Position));
        var s_Changing = p_Groups.ToDictionary(p_Group => p_Group, p_Group => p_Group.Walls.SelectMany(i => p_Walls[i].Gone.Concat(p_Walls[i].Shown)).Distinct().ToArray());
        (int Wall, WallGroup Group)[] FindNear(Vector3 p_Position)
        {
            var (x, z) = FindSquare(p_Position);
            return [.. from i in Enumerable.Range(0, 9)
                       from s_Wall in s_Walls[(x - 1 + i % 3, z - 1 + i / 3)]
                       where Vector3.Distance(s_Wall.Position, p_Position) < c_Reach
                       select (s_Wall.Wall, s_Wall.Group)];
        }

        var s_Probes = Enumerable.Range(0, m_Probes.Length).AsParallel().AsOrdered().WithDegreeOfParallelism(m_Threads)
            .Where(i => p_CanChange(i) && FindNear(m_Probes[i].Position).Length > 0).ToArray();
        m_Baker.SetHidden(m_Scene.Hidden);

        foreach (var s_Batch in m_Baker.FindPlacements(Array.ConvertAll(s_Probes, i => m_Probes[i].Position), s_Probes))
        {
            var s_Found = s_Batch.AsParallel().WithDegreeOfParallelism(m_Threads).SelectMany(p_Point => FindNear(m_Probes[s_Probes[p_Point.Number]].Position)
                .Where(p_Wall => s_Changing[p_Wall.Group].Any(i => (p_Point.Met[i / 32] >> i % 32 & 1) != 0))
                .Select(p_Wall => (p_Wall.Group, p_Wall.Wall, Probe: s_Probes[p_Point.Number])));
            foreach (var (s_Group, s_Wall, s_Probe) in s_Found)
                s_Group.Probes.Add((s_Wall, s_Probe));
        }

        foreach (var s_Group in p_Groups)
            s_Group.Probes.Sort();
    }

    /// <summary>Bakes the probes of all groups with and without the walls, and leaves in the groups those with a change above the limit.</summary>
    /// <param name="p_Limit">In stops.</param>
    /// <returns>What the encoder makes of these changes.</returns>
    private WallChange[] BakeGroups(Wall[] p_Walls, List<WallGroup> p_Groups, int p_Rays, float p_Limit, Encoder? p_Encode)
    {
        var s_Clock = Stopwatch.StartNew();
        var s_Result = new List<WallChange>();
        var s_Probes = p_Groups.SelectMany(p_Group => p_Group.Probes).Select(p_Pair => p_Pair.Probe).Distinct().Order().ToArray();
        var s_Bakes = p_Groups.Sum(p_Group => p_Group.Probes.Count);

        m_Baker.SetRays(p_Rays);
        var s_Before = s_Probes.Zip(BakeProbes(s_Probes, m_Scene.Hidden, p_Light => p_Light)).ToDictionary();

        foreach (var s_Group in p_Groups)
        {
            if (s_Group.Probes.Count == 0)
                continue;

            var s_Hidden = FindHidden([.. s_Group.Walls.Select(i => p_Walls[i])]);
            var s_After = BakeProbes([.. s_Group.Probes.Select(p_Pair => p_Pair.Probe)], s_Hidden, p_Light => p_Light);
            var s_Changed = s_Group.Probes.Zip(s_After).AsParallel().AsOrdered().WithDegreeOfParallelism(m_Threads)
                .Where(p_Pair => GetChange(s_Before[p_Pair.First.Probe], p_Pair.Second) > p_Limit).ToArray();
            s_Group.Probes = [.. s_Changed.Select(p_Pair => p_Pair.First)];

            if (p_Encode == null)
                continue;

            s_Result.AddRange(s_Changed.AsParallel().AsOrdered().WithDegreeOfParallelism(m_Threads).Select(p_Pair =>
            {
                var ((s_Wall, s_Probe), s_Light) = p_Pair;
                s_Light.Add(s_Before[s_Probe], -1.0f);
                return p_Encode(s_Wall, m_Probes[s_Probe].Grid, m_Probes[s_Probe].Corner, s_Before[s_Probe], WallFile.Numbers(s_Light));
            }).OfType<WallChange>());
        }

        Console.WriteLine($"walls with {p_Rays} rays: {s_Clock.Elapsed.TotalSeconds:F2} s for {p_Walls.Length} walls in {p_Groups.Count} groups, " +
                          $"{s_Probes.Length} probes {s_Bakes} times, {p_Groups.Sum(p_Group => p_Group.Probes.Count)} changed");
        return [.. s_Result];
    }

    /// <summary>The largest change in stops of the brightness or of its direction at any of the times.</summary>
    private float GetChange(GridLight p_Before, GridLight p_After)
    {
        var s_Most = 0.0f;
        for (var s_Time = 0; s_Time < Daylight.Weights.Length; s_Time += GridLight.PartCount * 3)
        {
            var s_Before = 0.0f;
            var s_Change = Vector4.Zero;
            for (var k = 0; k < GridLight.PartCount; ++k)
            {
                var s_Weight = new Vector3(Daylight.Weights.AsSpan(s_Time + k * 3)) * GridLight.Luma;
                Vector4 GetBrightness(ProbeLight p_Light) => p_Light.Red * s_Weight.X + p_Light.Green * s_Weight.Y + p_Light.Blue * s_Weight.Z;
                var s_Old = GetBrightness(p_Before.Parts[k]);
                s_Before += s_Old.W;
                s_Change += GetBrightness(p_After.Parts[k]) - s_Old;
            }

            s_Before = MathF.Abs(s_Before);
            var s_Slope = MathF.Max(MathF.Abs(s_Change.X), MathF.Max(MathF.Abs(s_Change.Y), MathF.Abs(s_Change.Z)));
            s_Most = MathF.Max(s_Most, MathF.Abs(MathF.Log2((MathF.Abs(s_Before + s_Change.W) + c_SmallestLight) / (s_Before + c_SmallestLight))));
            s_Most = MathF.Max(s_Most, MathF.Log2((s_Before + s_Slope + c_SmallestLight) / (s_Before + c_SmallestLight)));
        }

        return s_Most;
    }

    /// <summary>
    /// The pairs whose light is more than the sum of both walls. Two bakes with all walls standing and with all walls gone show the
    /// probes where that can be, then paths from these probes find the walls.
    /// </summary>
    /// <returns>The walls of each pair and the probe that needs it most, and for each probe the stops that it gains without any wall.</returns>
    private ((int A, int B, int Probe)[] Pairs, float[] Stops) SearchPairs()
    {
        const int c_Rays = 512;
        const float c_SmallestStops = 0.2f;
        var s_Clock = Stopwatch.StartNew();
        int[] s_Probes = [.. Enumerable.Range(0, m_Probes.Length)];
        Wall[] s_Walls = [.. m_Scene.Walls.Where(p_Wall => !p_Wall.IsFall)];

        float[] GetBrightness(GridLight p_Light) => [.. Daylight.PairWeights.Chunk(GridLight.PartCount * 3).Select(p_Time =>
            p_Light.Parts.Select((p_Part, k) => Vector3.Dot(p_Part.Constant * new Vector3(p_Time.AsSpan(k * 3)), GridLight.Luma)).Sum())];

        m_Baker.SetRays(c_Rays);
        var s_Today = BakeProbes(s_Probes, m_Scene.Hidden, GetBrightness);
        var s_Open = BakeProbes(s_Probes, FindHidden(s_Walls), GetBrightness);
        var s_Stops = s_Today.Zip(s_Open, (p_Today, p_Open) => p_Today.Zip(p_Open).Max(p_Time => MathF.Log2((p_Time.Second + c_SmallestLight) / (p_Time.First + c_SmallestLight)))).ToArray();
        var s_CardTime = s_Clock.Elapsed.TotalSeconds;

        // Only rooms need pairs
        var s_Used = Enumerable.Range(0, m_Grids[0].Probes.Count).Where(i => s_Stops[i] > c_SmallestStops).ToArray();
        var s_Pairs = new WallPairFinder(m_Scene, m_Scene.Hidden, s_Walls, m_Threads).Find(Array.ConvertAll(s_Used, i => (m_Probes[i].Position, s_Today[i])));

        Console.WriteLine($"search: {s_CardTime:F2} s on the card, then {s_Clock.Elapsed.TotalSeconds - s_CardTime:F2} s for {s_Used.Length} of {m_Grids[0].Probes.Count} probes, {s_Pairs.Length} pairs");
        return (Array.ConvertAll(s_Pairs, p_Pair => p_Pair with { Probe = s_Used[p_Pair.Probe] }), s_Stops);
    }
}
