using System.Diagnostics;
using System.Numerics;

namespace LightBaker;

/// <summary>Finds which light goes away at which probe when a lamp goes out because its object breaks, also through the holes of walls.</summary>
/// <param name="p_Scene">The level with its hidden placements.</param>
/// <param name="p_Baker">Of the same scene. The sun is not needed.</param>
public sealed class BreakableLampBaker(Scene p_Scene, ProbeGrid[] p_Grids, LampPart[] p_LampParts, ILightBaker p_Baker, int p_Rays, int p_Threads)
{
    private readonly (int Grid, Cell Corner, Vector3 Position)[] m_Probes = ProbeGrid.ListProbes(p_Grids);

    /// <param name="p_File">Has the changes of the walls and gets those of the lamps.</param>
    public void Bake(WallFile p_File)
    {
        var s_Clock = Stopwatch.StartNew();
        var s_ThroughHoles = BakePart(p_File, [.. p_Scene.SteadyLamps.Where(p_Lamp => !p_LampParts.Any(p_Part => p_Part.Lamps.Contains(p_Lamp)))], null);
        var s_ByProbe = p_File.FindChanges();
        WallChange[] s_Changes = [.. s_ThroughHoles.GroupBy(p_Light => (p_Light.Probe, p_Light.Wall)).AsParallel().AsOrdered().WithDegreeOfParallelism(p_Threads).SelectMany(p_Hole =>
        {
            var (s_Grid, s_Corner, _) = m_Probes[p_Hole.Key.Probe];
            return p_File.EncodeLampsOfHole(p_Hole.Key.Wall, p_Grids[s_Grid].Probes[s_Corner].Light!, [.. p_Hole.Select(p_Light => (p_Light.Lamp, p_Light.Light))],
                s_ByProbe[(s_Grid, s_Corner)].Where(p_Change => p_Change.First >= p_Scene.Walls.Length));
        })];
        p_File.Add(s_Changes);

        // The game turns off a part when all its lamps are out, so one with a single lamp needs no change
        for (var i = 0; i < p_LampParts.Length; ++i)
        {
            if (p_LampParts[i].Lamps.Length > 1)
                BakePart(p_File, p_LampParts[i].Lamps, i);
        }

        Console.WriteLine($"lamps that break: {s_Clock.Elapsed.TotalSeconds:F2} s for {p_Scene.BreakableLamps.Count} lamps, {s_Changes.Length} changes behind walls");
    }

    /// <param name="p_Lamps">All lamps of a part of the light.</param>
    /// <param name="p_Part">The number of the <see cref="LampPart"/>, or null for the lamps that are always on.</param>
    /// <returns>What each lamp that can break gives to probes only through the hole of a wall.</returns>
    private List<(int Probe, WallChange Wall, int Lamp, GridLight Light)> BakePart(WallFile p_File, Lamp[] p_Lamps, int? p_Part)
    {
        const float c_Reach = 20.0f;
        const uint c_LampBit = 1u << GridLight.PartCount - 1;
        bool IsNear(int p_Probe, Lamp p_Lamp) => Vector3.Distance(m_Probes[p_Probe].Position, p_Lamp.Position) < c_Reach;

        var s_Holes = p_File.FindChanges();
        var s_Breakable = p_Scene.BreakableLamps.Where(p_Pair => p_Lamps.Contains(p_Pair.Lamp)).ToArray();
        int[] s_Probes = [.. Enumerable.Range(0, m_Probes.Length).Where(i => s_Breakable.Any(p_Pair => IsNear(i, p_Pair.Lamp)))];
        var s_Baked = s_Probes.Zip(BakeLamps(p_Lamps, s_Probes, []).Light).ToDictionary();
        var s_ThroughHoles = new List<(int, WallChange, int, GridLight)>();

        foreach (var (s_Lamp, s_Holder) in s_Breakable)
        {
            var s_Number = p_File.Add(s_Holder);
            var s_Near = Array.FindAll(s_Probes, p_Probe => IsNear(p_Probe, s_Lamp));
            // Every hole through which light of lamps comes to one of these probes
            (WallState State, WallChange Wall)[] s_States = p_Part != null ? [] : [.. s_Near.SelectMany((p_Probe, i) => s_Holes[(m_Probes[p_Probe].Grid, m_Probes[p_Probe].Corner)]
                .Where(p_Wall => p_Wall.Second < 0 && (p_Wall.Parts & c_LampBit) != 0).Select(p_Wall => (new WallState(i, p_Wall.First), p_Wall)))];
            var (s_Lost, s_Changes) = BakeLamps([s_Lamp], s_Near, Array.ConvertAll(s_States, p_State => p_State.State));
            s_ThroughHoles.AddRange(s_Changes.Select(p_Change => (s_Near[s_States[p_Change.State].State.Point], s_States[p_Change.State].Wall, s_Number, GridLight.OfLamps(p_Change.Light))));

            // The bits of the other parts come behind that of the lamps that are always on
            p_File.Add([.. s_Near.Zip(s_Lost).AsParallel().AsOrdered().WithDegreeOfParallelism(p_Threads).Select(p_Near =>
            {
                var (s_Grid, s_Corner, _) = m_Probes[p_Near.First];
                var s_Light = p_Grids[s_Grid].Probes[s_Corner].Light!;
                var s_Fitted = s_Light.Parts[^1];
                if (p_Part is { } s_Part)
                {
                    s_Fitted = p_LampParts[s_Part].Lights[s_Grid].GetValueOrDefault(s_Corner);
                    s_Light = s_Light.With(new GridLight(), GridLight.OfLamps(s_Fitted));
                }

                return p_File.EncodeLamp(s_Number, s_Grid, s_Corner, s_Light, GridLight.OfLamps(GetLoss(s_Fitted, s_Baked[p_Near.First], p_Near.Second)));
            }).OfType<WallChange>().Select(p_Change => p_Change with { Parts = p_Change.Parts << (p_Part + 1 ?? 0) })]);
        }

        return s_ThroughHoles;
    }

    /// <summary>The light of lamps at probes, and what the states of walls add to it. The paths of a probe are the same in each call.</summary>
    private (ProbeLight[] Light, (int State, ProbeLight Light)[] Changes) BakeLamps(Lamp[] p_Lamps, int[] p_Probes, WallState[] p_States)
    {
        var s_Light = new List<ProbeLight>();
        var s_Changes = new List<(int, ProbeLight)>();
        p_Baker.SetLamps(p_Lamps);

        foreach (var (s_Batch, s_Changed) in p_Baker.BakeWalls(Array.ConvertAll(p_Probes, i => m_Probes[i].Position), p_States, p_Rays))
        {
            s_Light.AddRange(s_Batch.Select(p_Parts => p_Parts.Lamps));
            foreach (var (s_States, s_Parts) in s_Changed)
                s_Changes.AddRange(s_States.Zip(s_Parts, (i, p_Part) => (i, p_Part.Lamps)));
        }

        return ([.. s_Light], [.. s_Changes]);
    }

    /// <summary>
    /// What the probe loses of its light, which is fitted to the surfaces and so not the baked one. Together all lamps take all of it.
    /// </summary>
    private static ProbeLight GetLoss(ProbeLight p_Fitted, ProbeLight p_Baked, ProbeLight p_Lost)
    {
        static Vector4 Get(Vector4 p_Fitted, Vector4 p_Baked, Vector4 p_Lost)
        {
            var s_Share = p_Baked.W > 0.0f ? Math.Clamp(p_Lost.W / p_Baked.W, 0.0f, 1.0f) : 0.0f;
            return p_Lost + (p_Fitted - p_Baked) * s_Share;
        }

        return new ProbeLight { Red = Get(p_Fitted.Red, p_Baked.Red, p_Lost.Red), Green = Get(p_Fitted.Green, p_Baked.Green, p_Lost.Green), Blue = Get(p_Fitted.Blue, p_Baked.Blue, p_Lost.Blue) };
    }
}
