using System.Diagnostics;
using System.Numerics;

namespace LightBaker;

/// <summary>A wall that can break. The placements that go, and the damaged ones that come.</summary>
/// <param name="Position">The probes near it are baked.</param>
public sealed record Wall(Vector3 Position, int[] Gone, int[] Shown)
{
    private const int c_WholeModel = 0xffff;

    /// <summary>The names by which the game finds the wall: its mesh, the place of the model and the number of the part.</summary>
    public string Mesh { get; init; } = "";
    public Vector3 Place { get; init; }
    public int Part { get; init; }

    /// <summary>A whole building that falls.</summary>
    public bool IsFall => Part == c_WholeModel;
}

/// <summary>Finds which light changes at which probe when a wall of the level breaks, or two of them.</summary>
/// <param name="p_Scene">The level with its hidden placements.</param>
/// <param name="p_Baker">Of the same scene.</param>
public sealed class WallBaker(Scene p_Scene, ProbeGrid[] p_Grids, ILightBaker p_Baker, int p_Threads)
{
    private const float c_Reach = 20.0f;
    private const float c_SmallestLight = 0.0005f;
    private const int c_ManyRays = 2048;

    /// <summary>Gives what to store, or null.</summary>
    private delegate WallChange? Encoder(int p_Wall, int p_Grid, Cell p_Corner, GridLight p_Before, double[] p_Change);

    private readonly (int Grid, Cell Corner, Vector3 Position)[] m_Probes = ProbeGrid.ListProbes(p_Grids);

    public void Bake(WallFile p_File)
    {
        var s_Alone = BakeWalls([.. p_Scene.Walls.Select((p_Wall, i) => (i, ScenePlacements.None, p_Wall.Position))], _ => true, p_File.Encode);
        p_File.Add(s_Alone);

        var (s_Pairs, s_Stops) = SearchPairs();
        var s_ByPlace = s_Alone.ToDictionary(p_Change => (p_Change.First, p_Change.Grid, p_Change.Corner));

        // A pair counts from 1 stop. The rest is room for the noise of both bakes
        const float c_SmallestStops = 0.7f;
        Encoder EncodeWith(double p_LargestError) => (p_Pair, p_Grid, p_Corner, p_Before, p_Change) =>
        {
            var (a, b, _) = s_Pairs[p_Pair];
            return p_File.EncodePair(a, b, p_Grid, p_Corner, p_Before, p_Change, p_LargestError, s_ByPlace.GetValueOrDefault((a, p_Grid, p_Corner)), s_ByPlace.GetValueOrDefault((b, p_Grid, p_Corner)));
        };

        // Half the error, because few rays are not exact
        var s_Both = BakeWalls([.. s_Pairs.Select(p_Pair => (p_Pair.A, p_Pair.B, m_Probes[p_Pair.Probe].Position))], i => s_Stops[i] > c_SmallestStops,
            EncodeWith(WallFile.LargestError), EncodeWith(WallFile.LargestError / 2));
        p_File.Add(s_Both);

        Console.WriteLine($"stored: {s_Alone.Length} changes of walls, {s_Both.Length} of {s_Both.DistinctBy(p_Change => (p_Change.First, p_Change.Second)).Count()} pairs");
    }

    private static (int X, int Z) FindSquare(Vector3 p_Position) => ((int)MathF.Floor(p_Position.X / c_Reach), (int)MathF.Floor(p_Position.Z / c_Reach));

    /// <summary>Bakes the change of each wall or pair of walls at the probes near a place.</summary>
    /// <param name="p_CanChange">Leaves out probes.</param>
    /// <param name="p_EncodeFewRays">Leaves out changes for which it gives null.</param>
    private WallChange[] BakeWalls((int First, int Second, Vector3 Position)[] p_Walls, Func<int, bool> p_CanChange, Encoder p_Encode, Encoder? p_EncodeFewRays = null)
    {
        const int c_ProbesPerBlock = 1024;
        const int c_FewRays = 256;
        var s_Clock = Stopwatch.StartNew();
        var s_Result = new List<WallChange>();
        var (s_Near, s_Changed) = (0L, 0L);

        // In squares as large as the reach of a wall
        var s_Walls = Enumerable.Range(0, p_Walls.Length).ToLookup(i => FindSquare(p_Walls[i].Position));
        IEnumerable<int> FindNear(Vector3 p_Position)
        {
            var (x, z) = FindSquare(p_Position);
            return Enumerable.Range(0, 9).SelectMany(i => s_Walls[(x - 1 + i % 3, z - 1 + i / 3)]).Where(i => Vector3.Distance(p_Walls[i].Position, p_Position) < c_Reach);
        }

        foreach (var s_Block in Enumerable.Range(0, m_Probes.Length).Where(p_CanChange).Chunk(c_ProbesPerBlock))
        {
            (int Probe, int Wall)[] s_States = [.. s_Block.AsParallel().AsOrdered().WithDegreeOfParallelism(p_Threads).SelectMany(p_Probe => FindNear(m_Probes[p_Probe].Position).Select(i => (p_Probe, i)))];
            s_Near += s_States.Length;

            WallChange? Encode(Encoder p_Encoder, (int Probe, int Wall) p_State, GridLight p_Before, GridLight p_Change) =>
                p_Encoder(p_State.Wall, m_Probes[p_State.Probe].Grid, m_Probes[p_State.Probe].Corner, p_Before, WallFile.Numbers(p_Change));

            // Few rays leave out most of them
            s_States = [.. BakeChanges(p_Walls, s_States, c_FewRays, 0.05f, (p_State, p_Before, p_Change) =>
                (State: p_State, IsNeeded: p_EncodeFewRays == null || Encode(p_EncodeFewRays, p_State, p_Before, p_Change) != null)).Where(p_Few => p_Few.IsNeeded).Select(p_Few => p_Few.State)];
            var s_Changes = BakeChanges(p_Walls, s_States, c_ManyRays, 0.2f, (p_State, p_Before, p_Change) => Encode(p_Encode, p_State, p_Before, p_Change));
            s_Changed += s_States.Length;
            s_Result.AddRange(s_Changes.OfType<WallChange>());
        }

        Console.WriteLine($"walls: {s_Clock.Elapsed.TotalSeconds:F2} s for {p_Walls.Length} walls or pairs, {s_Near} at probes near them, {s_Changed} of these with {c_ManyRays} rays, {s_Result.Count} changes");
        return [.. s_Result];
    }

    /// <summary>Bakes what walls change at probes.</summary>
    /// <param name="p_States">In the order of the probes.</param>
    /// <param name="p_Limit">In stops.</param>
    /// <param name="p_Select">Takes the light before and the change if it is above the limit.</param>
    private T[] BakeChanges<T>((int First, int Second, Vector3 Position)[] p_Walls, (int Probe, int Wall)[] p_States, int p_Rays, float p_Limit, Func<(int Probe, int Wall), GridLight, GridLight, T> p_Select)
    {
        int[] s_Probes = [.. p_States.Select(p_State => p_State.Probe).Distinct()];
        var s_Points = Array.ConvertAll(s_Probes, i => m_Probes[i].Position);
        var s_Numbers = s_Probes.Index().ToDictionary(p_Probe => p_Probe.Item, p_Probe => p_Probe.Index);
        var s_States = Array.ConvertAll(p_States, p_State => new WallState(s_Numbers[p_State.Probe], p_Walls[p_State.Wall].First, p_Walls[p_State.Wall].Second));
        var s_Result = new List<T>();
        var s_FirstPoint = 0;

        foreach (var (s_Light, s_Batches) in p_Baker.BakeWalls(s_Points, s_States, p_Rays))
        {
            var s_Before = s_Light.AsParallel().AsOrdered().WithDegreeOfParallelism(p_Threads).Select(p_Parts => new GridLight(p_Parts)).ToArray();
            foreach (var (s_Changing, s_Changes) in s_Batches)
            {
                s_Result.AddRange(Enumerable.Range(0, s_Changing.Length).AsParallel().AsOrdered().WithDegreeOfParallelism(p_Threads).SelectMany(i =>
                {
                    var s_Old = s_Before[s_States[s_Changing[i]].Point - s_FirstPoint];
                    var s_Change = new GridLight(s_Changes[i]);
                    return GetChange(s_Old, s_Change) > p_Limit ? new[] { p_Select(p_States[s_Changing[i]], s_Old, s_Change) } : [];
                }));
            }

            s_FirstPoint += s_Light.Count;
        }

        return [.. s_Result];
    }

    /// <summary>The largest change in stops of the brightness or of its direction at any of the times.</summary>
    private static float GetChange(GridLight p_Before, GridLight p_Change)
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
                s_Before += GetBrightness(p_Before.Parts[k]).W;
                s_Change += GetBrightness(p_Change.Parts[k]);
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
        Wall[] s_Walls = [.. p_Scene.Walls.Where(p_Wall => !p_Wall.IsFall)];

        float[] GetBrightness(ProbeParts p_Parts)
        {
            var s_Light = new GridLight(p_Parts);
            return [.. Daylight.PairWeights.Chunk(GridLight.PartCount * 3).Select(p_Time => s_Light.Parts.Select((p_Part, k) => Vector3.Dot(p_Part.Constant * new Vector3(p_Time.AsSpan(k * 3)), GridLight.Luma)).Sum())];
        }

        var s_Points = Array.ConvertAll(m_Probes, p_Probe => p_Probe.Position);
        var s_Today = new List<float[]>();
        var s_Stops = new float[m_Probes.Length];
        foreach (var (s_Light, s_Batches) in p_Baker.BakeWalls(s_Points, [.. s_Points.Select((_, i) => new WallState(i, ScenePlacements.All))], c_Rays))
        {
            s_Today.AddRange(s_Light.AsParallel().AsOrdered().WithDegreeOfParallelism(p_Threads).Select(GetBrightness).ToArray());
            foreach (var (s_States, s_Changes) in s_Batches)
            {
                foreach (var (i, s_Change) in s_States.Zip(s_Changes.AsParallel().AsOrdered().WithDegreeOfParallelism(p_Threads).Select(GetBrightness).ToArray()))
                    s_Stops[i] = s_Today[i].Zip(s_Change).Max(p_Time => MathF.Log2((p_Time.First + p_Time.Second + c_SmallestLight) / (p_Time.First + c_SmallestLight)));
            }
        }

        var s_BakeTime = s_Clock.Elapsed.TotalSeconds;

        // Only rooms need pairs
        var s_Used = Enumerable.Range(0, p_Grids[0].Probes.Count).Where(i => s_Stops[i] > c_SmallestStops).ToArray();
        var s_Pairs = new WallPairFinder(p_Scene, s_Walls, p_Threads).Find(Array.ConvertAll(s_Used, i => (m_Probes[i].Position, s_Today[i])));

        Console.WriteLine($"search: {s_BakeTime:F2} s for the light with all walls gone, then {s_Clock.Elapsed.TotalSeconds - s_BakeTime:F2} s for {s_Used.Length} of {p_Grids[0].Probes.Count} probes, {s_Pairs.Length} pairs");
        return (Array.ConvertAll(s_Pairs, p_Pair => p_Pair with { Probe = s_Used[p_Pair.Probe] }), s_Stops);
    }
}
