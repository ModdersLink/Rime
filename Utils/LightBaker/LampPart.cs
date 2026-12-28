using System.Numerics;

namespace LightBaker;

/// <summary>The light of lamps that go on and off together, apart from all other light, so that the game can follow them.</summary>
/// <param name="Lights">For each grid the light of the probes near the lamps.</param>
public sealed record LampPart(Lamp[] Lamps, Dictionary<Cell, ProbeLight>[] Lights)
{
    /// <summary>A table has at most 28 parts, of which the sun has 16 and the other lamps have one.</summary>
    public const int MostParts = 28 - GridLight.SunSteps - 1;

    public static LampPart Bake(Lamp[] p_Lamps, ILightBaker p_Baker, ProbeGrid[] p_Grids)
    {
        const float c_Reach = 40.0f;
        var s_Probes = ProbeGrid.ListProbes(p_Grids).Where(p_Probe => p_Lamps.Any(p_Lamp => Vector3.Distance(p_Lamp.Position, p_Probe.Position) < c_Reach)).ToArray();
        var s_Part = new LampPart(p_Lamps, Array.ConvertAll(p_Grids, _ => new Dictionary<Cell, ProbeLight>()));

        p_Baker.SetLamps(p_Lamps);
        foreach (var (s_Probe, s_Light) in s_Probes.Zip(p_Baker.Bake(Array.ConvertAll(s_Probes, p_Probe => p_Probe.Position), false).SelectMany(p_Batch => p_Batch)))
            s_Part.Lights[s_Probe.Grid].Add(s_Probe.Corner, s_Light.Lamps);

        return s_Part;
    }
}
