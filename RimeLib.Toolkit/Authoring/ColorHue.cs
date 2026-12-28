using System.Numerics;

namespace RimeLib.Toolkit.Authoring;

public static class ColorHue
{
    /// <summary>How far the hues of colours are from that of another one: the mean of what the channel that differs the most does, with none of it for light and dark.</summary>
    public static float Spread(IReadOnlyList<Vector3> p_Colors, Vector3 p_Usual)
    {
        const float c_Black = 1e-3f;
        var s_Sum = 0.0;
        foreach (var s_Color in p_Colors)
        {
            var s_Ratio = Vector3.Max(s_Color, new Vector3(c_Black)) / Vector3.Max(p_Usual, new Vector3(c_Black));
            var s_Change = Vector3.Abs(s_Ratio / ((s_Ratio.X + s_Ratio.Y + s_Ratio.Z) / 3) - Vector3.One);
            s_Sum += System.Math.Max(s_Change.X, System.Math.Max(s_Change.Y, s_Change.Z));
        }

        return p_Colors.Count == 0 ? 0 : (float)(s_Sum / p_Colors.Count);
    }
}
