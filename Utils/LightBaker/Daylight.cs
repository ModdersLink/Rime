using System.Numerics;

namespace LightBaker;

/// <summary>The sky as a constant and one part for each axis, and the sun.</summary>
public readonly record struct TimeOfDay(Vector3 Sky, Vector3 SkyX, Vector3 SkyY, Vector3 SkyZ, Vector3 Sun, Vector3 ToSun)
{
    public Vector3 GetSky(Vector3 p_Direction) => Vector3.Max(Sky + SkyX * p_Direction.X + SkyY * p_Direction.Y + SkyZ * p_Direction.Z, Vector3.Zero);
}

/// <summary>The path of the sun and the light at several times of the day, from the files in Tables. The walls need the times to compare light.</summary>
public static class Daylight
{
    /// <summary>The direction to the sun in each step: those of the day, then that of the level.</summary>
    /// <remarks>
    /// The game takes neighbours as a pair when the sun stands between them. The sun of the level is no neighbour of the last step
    /// of the day, but as the last one it does no harm there.
    /// </remarks>
    public static Vector3[] GetSunSteps(Vector3 p_SunOfLevel) => [.. Tables.ReadNumbers("steps.txt").Select(p_Step => new Vector3(p_Step)), p_SunOfLevel];

    /// <summary>The factors of the parts and colours in each half hour, and with the sun of the level.</summary>
    public static readonly float[] Weights = [.. Tables.ReadNumbers("times.txt").SelectMany(GetWeights)];

    /// <summary>The times for the search of pairs of walls, see <see cref="WallPairFinder"/>.</summary>
    public static readonly TimeOfDay[] PairTimes = [.. Tables.ReadNumbers("pairs.txt").Select(p_Time =>
        new TimeOfDay(new Vector3(p_Time), new Vector3(p_Time.AsSpan(3)), new Vector3(p_Time.AsSpan(6)), new Vector3(p_Time.AsSpan(9)), new Vector3(p_Time.AsSpan(20)), new Vector3(p_Time.AsSpan(23))))];

    /// <summary>The factors of the parts and colours at these times.</summary>
    public static readonly float[] PairWeights = [.. Tables.ReadNumbers("pairs.txt").SelectMany(GetWeights)];

    /// <summary>The factors of the four parts of the sky, of two neighbouring steps of the sun and of the lamps, among those of all parts.</summary>
    private static float[] GetWeights(float[] p_Time)
    {
        const int c_Sky = GridLight.SkyParts * 3;
        var s_Weights = new float[GridLight.PartCount * 3];
        p_Time.AsSpan(0, c_Sky).CopyTo(s_Weights);
        p_Time.AsSpan(c_Sky + 1, 6).CopyTo(s_Weights.AsSpan(c_Sky + (int)p_Time[c_Sky] * 3));
        s_Weights.AsSpan(^3..).Fill(p_Time[c_Sky + 7]);
        return s_Weights;
    }
}
