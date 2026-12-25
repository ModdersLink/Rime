using System.Diagnostics;
using System.Numerics;

namespace LightBaker;

/// <summary>Makes the light grids of a level: 2 m in rooms, 4 m at objects, 16 m everywhere.</summary>
/// <param name="p_CreateBaker">Makes a baker of a scene with this number of rays, with the light of the sun or without it.</param>
public sealed class LevelBaker(Scene p_Scene, Func<Scene, int, bool, ILightBaker> p_CreateBaker, int p_Rays, int p_Threads)
{
    /// <summary>Rays for a place on a surface. There are many places for each probe.</summary>
    private const int c_RaysOfPlace = 128;

    private readonly Stopwatch m_Clock = Stopwatch.StartNew();

    /// <returns>The grids, the finest one first, the light far above the ground, and what the grids do not have: the light of lamps that go on and off, also those that a mod turns off by day.</returns>
    public (ProbeGrid[] Grids, GridLight AirLight, LampPart[] LampParts) Bake()
    {
        var s_Rays = new EmbreeScene(p_Scene, p_Threads);
        var s_Placer = new Placer(p_Scene, s_Rays, p_Threads);
        ProbeGrid[] s_Grids = [s_Placer.Place(2.0f, true), s_Placer.Place(4.0f, false), s_Placer.Place(16.0f, false)];
        var (s_Rooms, s_Objects, s_Wide) = (s_Grids[0], s_Grids[1], s_Grids[2]);
        Report("placed", s_Grids);

        // Outside, nobody sees the bounced light of a lamp go on and off
        var s_Blinking = p_Scene.BlinkingLamps.Where(p_Lamp => Placer.FindNeighbours(Cell.At(p_Lamp.Position / s_Rooms.CellSize)).Any(s_Rooms.Cells.Contains)).Take(LampPart.MostParts - 1);
        var s_UnderSky = p_Scene.SteadyLamps.Where(p_Lamp => IsUnderSky(s_Rays, p_Lamp)).ToArray();
        Lamp[][] s_LampGroups = [.. s_UnderSky.Length > 0 ? [s_UnderSky] : Array.Empty<Lamp[]>(), .. s_Blinking.Select(p_Lamp => new[] { p_Lamp })];
        p_Scene.Lamps.RemoveAll(p_Lamp => s_LampGroups.Any(p_Group => p_Group.Contains(p_Lamp)));
        p_Scene.SteadyLamps.RemoveAll(s_UnderSky.Contains);

        BakeProbes(s_Grids);
        var s_AirLight = GetLightAbove(s_Wide);
        Report("baked", s_Grids);

        s_Objects.JoinWith([s_Wide]);
        s_Objects.RemoveBlocksLike(s_Wide);
        s_Objects.JoinWith([s_Wide]);
        Report("without blocks like the wide grid", s_Grids);

        var s_Sampler = new PlaceSampler(p_Scene, s_Rays, p_Threads);
        var s_OnSurfaces = s_Sampler.FindOnSurfaces(s_Rooms);
        var s_InAir = s_Sampler.FindInAir(s_Rooms);
        Report($"found {s_OnSurfaces.Count} places on surfaces", s_Grids);

        var s_Baker = p_CreateBaker(p_Scene, c_RaysOfPlace, true);
        AddWrongCells(s_Placer, s_Grids, s_Baker, s_OnSurfaces);
        Report("with cells that were wrong", s_Grids);

        // The fit needs the most memory and no rays
        s_Rays.Dispose();

        ProbeFitter.Fit(s_Objects, s_Baker, s_OnSurfaces, p_Place => IsLitBy(s_Objects, p_Place) && !IsLitBy(s_Rooms, p_Place), p_Threads);
        s_Rooms.JoinWith([s_Objects, s_Wide]);
        ProbeFitter.Fit(s_Rooms, s_Baker, s_OnSurfaces.Concat(s_InAir), p_Place => IsLitBy(s_Rooms, p_Place), p_Threads);
        Report("fitted", s_Grids);

        // The garbage of the fit needs more memory than the rays
        GC.Collect();
        using var s_NewRays = new EmbreeScene(p_Scene, p_Threads);
        var s_Count = new VisibilityChooser(s_NewRays, new PlaceSampler(p_Scene, s_NewRays, p_Threads), s_Rooms, p_Threads).Choose(s_Baker);
        Report($"chose what {s_Count} parts of cells see", s_Grids);

        // The card needs the memory for the scenes of the lamps
        s_Baker.Dispose();
        var s_LampParts = Array.ConvertAll(s_LampGroups, p_Lamps =>
        {
            using var s_LampBaker = p_CreateBaker(new Scene { Materials = p_Scene.Materials, Meshes = p_Scene.Meshes, Lamps = [.. p_Lamps] }, p_Rays, false);
            return LampPart.Bake(p_Lamps, s_LampBaker, s_Grids);
        });
        Report($"baked {s_UnderSky.Length} lamps under the sky and {s_LampParts.Length - (s_UnderSky.Length > 0 ? 1 : 0)} that go on and off", s_Grids);
        return (s_Grids, s_AirLight, s_LampParts);
    }

    /// <summary>Adds what the probes lose when a lamp goes out with its object.</summary>
    /// <returns>The lamps that are always on until they break, with their numbers in the file.</returns>
    public (int Number, Lamp Lamp)[] BakeBreakableLamps(ProbeGrid[] p_Grids, LampPart[] p_LampParts, WallFile p_File)
    {
        if (p_Scene.BreakableLamps.Count == 0)
            return [];

        using var s_Baker = p_CreateBaker(p_Scene, p_Rays, false);
        return new BreakableLampBaker(p_Scene, p_Grids, p_LampParts, s_Baker, p_Threads).Bake(p_File);
    }

    /// <summary>If nothing is above the lamp. A mod for the time of day can turn such lamps off by day, and finds them with a ray like this one.</summary>
    private static bool IsUnderSky(EmbreeScene p_Rays, Lamp p_Lamp)
    {
        const float c_Start = 0.7f;
        const float c_End = 80.0f;
        return !p_Rays.IsBlocked(p_Lamp.Position + Vector3.UnitY * c_Start, Vector3.UnitY, c_End - c_Start, 1, RayWalls.Standing);
    }

    /// <summary>Changes the grids of the level for the objects that a game mode adds. Tiles without a visible change stay the same.</summary>
    public ProbeGrid[] BakeGameMode(Scene p_Objects, ProbeGrid[] p_Grids)
    {
        // Farther away no probe changed by 2 % of the brightest one of its tile, see c_SmallestChange
        const float c_Reach = 32.0f;
        var s_Boxes = p_Objects.FindBoxes().ToArray();
        bool IsNear(Vector3 p_Place) => s_Boxes.Any(p_Object => (p_Place - Vector3.Clamp(p_Place, p_Object.Low, p_Object.High)).Length() < c_Reach);

        var s_Scene = new Scene { Borders = p_Scene.Borders };
        s_Scene.Add(p_Scene);
        s_Scene.Add(p_Objects);

        // The rays need much memory for each scene, so look at one after the other, without the garbage of the last table
        GC.Collect();
        var s_Near = Array.ConvertAll(p_Grids, p_Grid => p_Grid.Cells.Where(p_Cell => IsNear((p_Cell.ToVector() + new Vector3(0.5f)) * p_Grid.CellSize)).ToArray());
        (HashSet<Cell> Cells, Dictionary<Cell, ulong> Visibility)[] Look(Scene p_Level)
        {
            using var s_Rays = new EmbreeScene(p_Level, p_Threads);
            var s_Placer = new Placer(p_Level, s_Rays, p_Threads, IsNear);
            return [.. p_Grids.Select((p_Grid, i) =>
            {
                var s_Cells = s_Placer.Place(p_Grid.CellSize, i == 0).Cells;
                return (s_Cells, s_Placer.SeeCorners(s_Near[i].Union(s_Cells), p_Grid.CellSize).ToDictionary(p_Pair => p_Pair.Key, p_Pair => p_Pair.Value.Visibility));
            })];
        }

        var s_Before = Look(p_Scene);
        var s_After = Look(s_Scene);
        var s_Result = p_Grids.Select((p_Grid, i) =>
            MoveInto(p_Grid, s_Near[i], s_After[i].Cells.Except(s_Before[i].Cells).ToArray(), s_Before[i].Visibility, s_After[i].Visibility)).ToArray();

        BakeChanges(s_Scene, p_Grids, s_Result);
        foreach (var (s_Old, s_New) in p_Grids.Zip(s_Result))
            KeepTiles(s_Old, s_New);

        Report("game mode", s_Result);
        return s_Result;
    }

    /// <summary>A copy of a grid with more cells, and with what its probes see now. Probes without light are new or need a bake.</summary>
    /// <param name="p_Near">The cells of the grid near the changes.</param>
    /// <param name="p_Before">What the corners of the cells see in the level.</param>
    private static ProbeGrid MoveInto(ProbeGrid p_Grid, Cell[] p_Near, Cell[] p_Added, Dictionary<Cell, ulong> p_Before, Dictionary<Cell, ulong> p_After)
    {
        var s_Grid = new ProbeGrid(p_Grid.CellSize) { Cells = [.. p_Grid.Cells, .. p_Added], Probes = new Dictionary<Cell, Probe>(p_Grid.Probes) };

        foreach (var s_Corner in p_Near.Concat(p_Added).SelectMany(p_Cell => ProbeGrid.Corners.Select(p_Corner => p_Cell + p_Corner)).Distinct())
        {
            if (!p_After.TryGetValue(s_Corner, out var s_Now))
            {
                if (p_Before.ContainsKey(s_Corner))
                    s_Grid.Probes.Remove(s_Corner);

                continue;
            }

            // The other bits stay as VisibilityChooser left them
            if (s_Grid.Probes.TryGetValue(s_Corner, out var s_Probe) && p_Before.TryGetValue(s_Corner, out var s_Old))
            {
                var s_Changed = s_Old ^ s_Now;
                s_Now = s_Probe.Visibility & ~s_Changed | s_Now & s_Changed;
            }

            s_Grid.Probes[s_Corner] = new Probe(s_Now);
        }

        s_Grid.Cells.RemoveWhere(p_Cell => !ProbeGrid.Corners.Any(p_Corner => s_Grid.Probes.ContainsKey(p_Cell + p_Corner)));
        return s_Grid;
    }

    /// <summary>
    /// Bakes the probes without light in the level and in the scene of the mode, with the same rays. The difference goes on top of
    /// the light of the level, because that one is fitted to its surfaces.
    /// </summary>
    private void BakeChanges(Scene p_ModeScene, ProbeGrid[] p_Old, ProbeGrid[] p_New)
    {
        var s_Probes = p_Old.Zip(p_New).SelectMany(p_Pair => p_Pair.Second.Probes.Where(p_Probe => p_Probe.Value.Light == null).OrderBy(p_Probe => p_Probe.Key)
            .Select(p_Probe => (Old: p_Pair.First, New: p_Pair.Second, Corner: p_Probe.Key))).ToArray();
        var s_Positions = Array.ConvertAll(s_Probes, p_Probe => p_Probe.Corner.ToVector() * p_Probe.New.CellSize);

        GridLight[] Bake(Scene p_Baked)
        {
            using var s_Baker = p_CreateBaker(p_Baked, p_Rays, true);
            return [.. s_Baker.Bake(s_Positions, false).SelectMany(p_Batch => p_Batch).Select(p_Parts => new GridLight(p_Parts))];
        }

        var s_Before = Bake(p_Scene);
        var s_After = Bake(p_ModeScene);

        for (var i = 0; i < s_Probes.Length; ++i)
        {
            var (s_Old, s_New, s_Corner) = s_Probes[i];
            var s_Light = s_Old.Probes.TryGetValue(s_Corner, out var s_Probe) ? s_Probe.Light!.With(s_Before[i], s_After[i]) : s_After[i];
            s_New.Probes[s_Corner] = s_New.Probes[s_Corner] with { Light = s_Light };
        }
    }

    /// <summary>Takes back the tiles in which no probe changed enough to be seen.</summary>
    private static void KeepTiles(ProbeGrid p_Old, ProbeGrid p_New)
    {
        var s_OldCells = p_Old.Cells.ToLookup(p_Cell => p_Cell.Tile);
        var s_NewCells = p_New.Cells.ToLookup(p_Cell => p_Cell.Tile);
        var s_OldProbes = p_Old.Probes.ToLookup(p_Pair => p_Pair.Key.Tile);
        var s_Changed = 0;

        foreach (var s_Tile in p_New.Probes.ToArray().ToLookup(p_Pair => p_Pair.Key.Tile))
        {
            var s_Before = s_OldProbes[s_Tile.Key].ToDictionary();
            var s_HasSameForm = s_OldCells[s_Tile.Key].ToHashSet().SetEquals(s_NewCells[s_Tile.Key]) && s_Before.Count == s_Tile.Count() &&
                                s_Tile.All(p_Pair => s_Before.TryGetValue(p_Pair.Key, out var s_Probe) && s_Probe.Visibility == p_Pair.Value.Visibility);

            if (!s_HasSameForm || !HasSameLight([.. s_Tile.Select(p_Pair => (s_Before[p_Pair.Key].Light!, p_Pair.Value.Light!))]))
            {
                ++s_Changed;
                continue;
            }

            foreach (var (s_Corner, s_Probe) in s_Before)
                p_New.Probes[s_Corner] = s_Probe;
        }

        Console.WriteLine($"{s_Changed} of {s_OldProbes.Count} tiles of {p_New.CellSize} m changed");
    }

    private static bool HasSameLight((GridLight Old, GridLight New)[] p_Probes)
    {
        // Of the brightest probe of the tile at that time
        const float c_SmallestChange = 0.02f;
        var s_Lights = p_Probes.Where(p_Probe => p_Probe.Old != p_Probe.New).Select(p_Probe => (Old: p_Probe.Old.SampleBrightness().ToArray(), New: p_Probe.New.SampleBrightness().ToArray())).ToArray();
        if (s_Lights.Length == 0)
            return true;

        var s_Brightest = p_Probes.Select(p_Probe => p_Probe.Old.SampleBrightness().ToArray()).Aggregate((a, b) => [.. a.Zip(b, MathF.Max)]);
        return s_Lights.All(p_Light => p_Light.Old.Zip(p_Light.New, s_Brightest).All(p_Sample => MathF.Abs(p_Sample.First - p_Sample.Second) <= p_Sample.Third * c_SmallestChange));
    }

    private static bool IsLitBy(ProbeGrid p_Grid, (Vector3 Position, Vector3 Normal) p_Place) =>
        p_Grid.Cells.Contains(p_Grid.GetCellOfSurface(p_Place.Position, p_Place.Normal));

    /// <summary>Bakes all probes without light. A corner of a wide cell can be a corner of a finer grid too and is baked once.</summary>
    private void BakeProbes(ProbeGrid[] p_Grids)
    {
        var s_Users = p_Grids.SelectMany(p_Grid => p_Grid.Probes.Where(p_Pair => p_Pair.Value.Light == null).Select(p_Pair => (Grid: p_Grid, Corner: p_Pair.Key)))
            .ToLookup(p_User => p_User.Grid.GetPosition(p_User.Corner));
        var s_Positions = s_Users.Select(p_Group => p_Group.Key).OrderBy(p => (p.X, p.Y, p.Z)).ToArray();

        using var s_Baker = p_CreateBaker(p_Scene, p_Rays, true);
        foreach (var (s_Position, s_Parts) in s_Positions.Zip(s_Baker.Bake(s_Positions, false).SelectMany(p_Batch => p_Batch)))
        {
            var s_Light = new GridLight(s_Parts);
            foreach (var (s_Grid, s_Corner) in s_Users[s_Position])
                s_Grid.Probes[s_Corner] = s_Grid.Probes[s_Corner] with { Light = s_Light };
        }
    }

    /// <summary>The mean light of the highest probes, so that an aircraft sees little change where the grid ends.</summary>
    private static GridLight GetLightAbove(ProbeGrid p_Grid)
    {
        var s_Highest = p_Grid.Probes.GroupBy(p_Pair => (p_Pair.Key.X, p_Pair.Key.Z)).Select(p_Column => p_Column.MaxBy(p_Pair => p_Pair.Key.Y).Value.Light!).ToArray();
        var s_Sky = s_Highest.Aggregate(Vector4.Zero, (p_Sum, p_Light) => p_Sum + p_Light.OpenSky) / s_Highest.Length;
        var s_Light = new GridLight { OpenSky = s_Sky };

        foreach (var s_Probe in s_Highest)
            s_Light.Add(s_Probe, 1.0f / s_Highest.Length);

        return s_Light;
    }

    /// <summary>
    /// Adds 2 m cells where the light of the wider grids is more than a stop off, mostly because their probes stand behind a wall.
    /// Where no probe of a cell sees such a surface, the corners in walls get probes too.
    /// </summary>
    private void AddWrongCells(Placer p_Placer, ProbeGrid[] p_Grids, ILightBaker p_Baker, IEnumerable<(Vector3 Position, Vector3 Normal)> p_Places)
    {
        const float c_WrongShare = 0.25f;
        const int c_FewestPlaces = 2;
        const int c_PlacesPerBatch = 1 << 16;
        var s_Rooms = p_Grids[0];
        var s_Counts = new Dictionary<Cell, (int Wrong, int All)>();
        var s_Unseen = new List<(Vector3 Position, Vector3 Normal)>();

        foreach (var s_Places in p_Places.Chunk(c_PlacesPerBatch))
        {
            var s_IsWrong = new bool[s_Places.Length];
            var s_IsUnseen = new bool[s_Places.Length];
            foreach (var (s_First, s_Count, s_Light) in p_Baker.BakeSurfaces(s_Places, p_Threads))
            {
                Parallel.For(0, s_Count, new ParallelOptions { MaxDegreeOfParallelism = p_Threads }, i =>
                {
                    var s_Place = s_Places[s_First + i];
                    if (p_Grids.FirstOrDefault(p_Grid => IsLitBy(p_Grid, s_Place)) is not { } s_Grid || !IsWrong(s_Grid, s_Place, s_Light.AsSpan(i * GridLight.PartCount, GridLight.PartCount)))
                        return;

                    s_IsWrong[s_First + i] = s_Grid != s_Rooms;
                    s_IsUnseen[s_First + i] = s_Grid.IsUnseen(s_Place.Position, s_Place.Normal);
                });
            }

            for (var i = 0; i < s_Places.Length; ++i)
            {
                var s_Cell = s_Rooms.GetCellOfSurface(s_Places[i].Position, s_Places[i].Normal);
                var (s_WrongCount, s_AllCount) = s_Counts.GetValueOrDefault(s_Cell);
                s_Counts[s_Cell] = (s_WrongCount + (s_IsWrong[i] ? 1 : 0), s_AllCount + 1);
                if (s_IsUnseen[i])
                    s_Unseen.Add(s_Places[i]);
            }
        }

        // The part of a cell in which each of these surfaces looks for its probes, and a point in the air before it
        var s_UnseenParts = s_Unseen.AsParallel().AsOrdered().WithDegreeOfParallelism(p_Threads)
            .Select(p_Place => (Part: Cell.At((p_Place.Position / s_Rooms.CellSize + p_Place.Normal * Placer.ReadOffset) * 2.0f), Air: p_Placer.FindAir(p_Place.Position, p_Place.Normal, s_Rooms.CellSize)))
            .Where(p_Place => p_Place.Air != null)
            .ToLookup(p_Place => p_Place.Part, p_Place => p_Place.Air!.Value)
            .Where(p_Part => p_Part.Count() >= c_FewestPlaces).ToDictionary(p_Part => p_Part.Key, p_Part => p_Part.ToArray());

        var s_Wrong = s_Counts.Where(p_Cell => p_Cell.Value.Wrong > 0 && p_Cell.Value.Wrong >= p_Cell.Value.All * c_WrongShare).Select(p_Cell => p_Cell.Key)
            .Union(s_UnseenParts.Keys.Select(p_Part => p_Part.Half)).ToArray();

        foreach (var (s_Corner, s_Seen) in p_Placer.SeeCorners(s_Wrong, s_Rooms.CellSize))
            s_Rooms.Probes.TryAdd(s_Corner, new Probe(s_Seen.Visibility));

        AddCornersInWalls(s_Rooms, s_UnseenParts);
        s_Rooms.Cells.UnionWith(s_Wrong.Where(p_Cell => ProbeGrid.Corners.Any(p_Corner => s_Rooms.Probes.ContainsKey(p_Cell + p_Corner))));
        BakeProbes([s_Rooms]);
    }

    /// <summary>
    /// Gives the cells around surfaces that no probe sees all their corners. The new ones take the light of the nearest point in the air.
    /// No surface reads them until <see cref="VisibilityChooser"/> finds that they help.
    /// </summary>
    /// <param name="p_Parts">Halves of cells, each with points in the air before its surfaces.</param>
    private static void AddCornersInWalls(ProbeGrid p_Rooms, Dictionary<Cell, Vector3[]> p_Parts)
    {
        var s_Corners = p_Parts.SelectMany(p_Part => ProbeGrid.Corners.Select(p_Corner => (Corner: p_Part.Key.Half + p_Corner, Air: p_Part.Value)))
            .Where(p_Pair => !p_Rooms.Probes.ContainsKey(p_Pair.Corner)).ToLookup(p_Pair => p_Pair.Corner, p_Pair => p_Pair.Air);

        foreach (var s_Corner in s_Corners)
        {
            var s_Air = s_Corner.SelectMany(p_Air => p_Air).MinBy(p_Air => Vector3.Distance(p_Air, s_Corner.Key.ToVector() * p_Rooms.CellSize));
            p_Rooms.Probes.Add(s_Corner.Key, new Probe(0, null, s_Air));
        }
    }

    /// <param name="p_Right">The light that the place gets, one colour for each part.</param>
    private static bool IsWrong(ProbeGrid p_Grid, (Vector3 Position, Vector3 Normal) p_Place, ReadOnlySpan<Vector3> p_Right)
    {
        const float c_SmallestLight = 1e-5f;
        const float c_SmallestDifference = 0.002f;
        var s_Normal = new Vector4(p_Place.Normal, 1.0f);
        var s_Now = new Vector3[GridLight.PartCount];
        var s_Total = 0.0f;

        foreach (var (_, s_Probe, s_Weight) in p_Grid.FindProbesOfSurface(p_Place.Position, p_Place.Normal))
        {
            s_Total += s_Weight;
            for (var k = 0; k < s_Now.Length; ++k)
                s_Now[k] += GridLight.GetColour(s_Probe.Light!.Parts[k], s_Normal) * s_Weight;
        }

        for (var k = 0; k < s_Now.Length; ++k)
            s_Now[k] /= MathF.Max(s_Total, 1e-9f);

        var s_Stops = 0.0f;
        var s_Difference = 0.0f;
        for (var i = 0; i < GridLight.TimeCount; ++i)
        {
            var s_Light = GridLight.GetBrightness(s_Now, i);
            var s_Right = GridLight.GetBrightness(p_Right, i);
            s_Stops += MathF.Log2(MathF.Max(s_Light, c_SmallestLight) / MathF.Max(s_Right, c_SmallestLight)) / GridLight.TimeCount;
            s_Difference = MathF.Max(s_Difference, MathF.Abs(s_Light - s_Right));
        }

        return MathF.Abs(s_Stops) > 1.0f && s_Difference > c_SmallestDifference;
    }

    private void Report(string p_Step, ProbeGrid[] p_Grids) =>
        Console.WriteLine($"[{m_Clock.Elapsed.TotalSeconds:F1} s] {p_Step}: {string.Join(", ", p_Grids.Select(p_Grid => $"{p_Grid.Probes.Count} probes of {p_Grid.CellSize} m"))}");
}
