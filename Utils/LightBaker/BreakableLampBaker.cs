using System.Diagnostics;
using System.Numerics;

namespace LightBaker;

/// <summary>Finds which light goes away at which probe when a lamp goes out because its object breaks.</summary>
/// <param name="p_Baker">Of the scene with all walls standing.</param>
public sealed class BreakableLampBaker(Scene p_Scene, ProbeGrid[] p_Grids, LampPart[] p_LampParts, ILightBaker p_Baker, int p_Threads)
{
    public const float Reach = 20.0f;
    /// <summary>Lamps that are farther from each other share a bake.</summary>
    private const float c_Apart = 2.0f * Reach + 20.0f;

    private readonly (int Grid, Cell Corner, Vector3 Position)[] m_Probes =
        [.. p_Grids.SelectMany((p_Grid, i) => p_Grid.Probes.Keys.Order().Select(p_Corner => (i, p_Corner, p_Grid.GetPosition(p_Corner))))];

    /// <returns>The lamps that are always on until they break, with their numbers in the file.</returns>
    public (int Number, Lamp Lamp)[] Bake(WallFile p_File)
    {
        var s_Clock = Stopwatch.StartNew();
        var (s_Steady, s_Stored) = Bake(p_File, p_Scene.SteadyLamps, null);
        // The game turns off a part when all its lamps are out, so one with a single lamp needs no change
        for (var i = 0; i < p_LampParts.Length; ++i)
        {
            if (p_LampParts[i].Lamps.Length > 1)
                s_Stored += Bake(p_File, p_LampParts[i].Lamps, i).Stored;
        }

        Console.WriteLine($"lamps that break: {s_Clock.Elapsed.TotalSeconds:F2} s for {p_Scene.BreakableLamps.Count} lamps, {s_Stored} changes");
        return s_Steady;
    }

    /// <param name="p_Lamps">All lamps of a part of the light.</param>
    /// <param name="p_Part">The number of the <see cref="LampPart"/>, or null for the lamps that are always on.</param>
    /// <returns>The lamps that can break with their numbers in the file, and how many changes it found.</returns>
    private ((int Number, Lamp Lamp)[] Lamps, int Stored) Bake(WallFile p_File, IReadOnlyCollection<Lamp> p_Lamps, int? p_Part)
    {
        var s_Groups = new List<List<(Lamp Lamp, Wall Holder)>>();
        foreach (var s_Lamp in p_Scene.BreakableLamps.Where(p_Pair => p_Lamps.Contains(p_Pair.Lamp)))
        {
            if (s_Groups.Find(p_Group => p_Group.All(p_Other => Vector3.Distance(p_Other.Lamp.Position, s_Lamp.Lamp.Position) > c_Apart)) is { } s_Group)
                s_Group.Add(s_Lamp);
            else
                s_Groups.Add([s_Lamp]);
        }

        var s_Lamps = new List<(int Number, Lamp Lamp)>();
        var s_Stored = 0;
        foreach (var s_Group in s_Groups)
        {
            var s_Numbers = s_Group.ConvertAll(p_Lamp => (Number: p_File.Add(p_Lamp.Holder), p_Lamp.Lamp));
            s_Lamps.AddRange(s_Numbers);
            var s_Near = (from s_Lamp in s_Numbers
                          from s_Probe in m_Probes
                          where Vector3.Distance(s_Probe.Position, s_Lamp.Lamp.Position) < Reach
                          select (s_Lamp.Number, Probe: s_Probe)).ToArray();
            var s_Points = Array.ConvertAll(s_Near, p_Near => p_Near.Probe.Position);
            var s_Before = BakeLamps([.. p_Lamps], s_Points);
            var s_Lost = BakeLamps([.. s_Group.Select(p_Lamp => p_Lamp.Lamp)], s_Points);

            var s_Changes = s_Near.AsParallel().AsOrdered().WithDegreeOfParallelism(p_Threads).Select((p_Near, i) =>
            {
                var (s_Grid, s_Corner, _) = p_Near.Probe;
                var s_Light = p_Grids[s_Grid].Probes[s_Corner].Light!;
                var s_Fitted = s_Light.Parts[^1];
                if (p_Part is { } s_Part)
                {
                    s_Fitted = p_LampParts[s_Part].Lights[s_Grid].GetValueOrDefault(s_Corner);
                    s_Light = s_Light.With(new GridLight(), GridLight.OfLamps(s_Fitted));
                }

                return p_File.EncodeLamp(p_Near.Number, s_Grid, s_Corner, s_Light, GridLight.OfLamps(GetLoss(s_Fitted, s_Before[i], s_Lost[i])));
            }).OfType<WallChange>();
            // The bits of the other parts come behind that of the lamps that are always on
            WallChange[] s_InPart = [.. s_Changes.Select(p_Change => p_Change with { Parts = p_Change.Parts << (p_Part + 1 ?? 0) })];
            p_File.Add(s_InPart);
            s_Stored += s_InPart.Length;
        }

        return ([.. s_Lamps], s_Stored);
    }

    /// <summary>The light of lamps with the same paths for each call with the same points.</summary>
    private ProbeLight[] BakeLamps(Lamp[] p_Lamps, Vector3[] p_Points)
    {
        p_Baker.SetLamps(p_Lamps);
        return [.. p_Baker.Bake(p_Points, false).SelectMany(p_Batch => p_Batch.Select(p_Parts => p_Parts.Lamps))];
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
