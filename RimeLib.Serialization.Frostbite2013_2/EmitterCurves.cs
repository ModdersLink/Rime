using System;
using System.Linq;
using System.Runtime.CompilerServices;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Frostbite2013_2;

using Math = System.Math;
using Rime.Serialization.Types;

/// <summary>
/// The evaluators of particles Frostbite 2 has none of, as the nearest of its own: a spline as the sum of two clamped
/// cubics, and a part of a sphere's shell as a ball stretched over it.
/// </summary>
public static class EmitterCurves
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2013_2);

    private const int c_Samples = 101, c_Splits = 20, c_Passes = 60;

    private static readonly ConditionalWeakTable<ISplineCurve, IPolynomialOperatorData> s_Fitted = new();

    /// <summary>
    /// The spline at a point from 0 to 1. Its points' places are XValues, all but the last one's, 1; their heights
    /// YValues, with the last one's and the range's ends in YValues3; GValues are the slopes at each piece's start and
    /// end, four pieces at a time.
    /// </summary>
    public static float Evaluate(ISplineCurve p_Curve, float p_X)
    {
        var s_Last = p_Curve.SplineType switch
        {
            SplineType.SplineType_5ControlPoints => 4,
            SplineType.SplineType_9ControlPoints => 8,
            _ => 12,
        };
        float X(int p_I) => p_I == s_Last ? 1 : At(p_I, p_Curve.XValues0, p_Curve.XValues1, p_Curve.XValues2);
        float Y(int p_I) => p_I == s_Last ? p_Curve.YValues3.w : At(p_I, p_Curve.YValues0, p_Curve.YValues1, p_Curve.YValues2);

        var i = 0;
        while (i < s_Last - 1 && X(i + 1) <= p_X)
            ++i;
        var s_Width = X(i + 1) - X(i);
        var t = s_Width > 0 ? Math.Clamp((p_X - X(i)) / s_Width, 0, 1) : 1;
        float t2 = t * t, t3 = t2 * t;
        var s_Y = (2 * t3 - 3 * t2 + 1) * Y(i) + (t3 - 2 * t2 + t) * At(i, p_Curve.GValues0, p_Curve.GValues2, p_Curve.GValues4)
            + (3 * t2 - 2 * t3) * Y(i + 1) + (t3 - t2) * At(i, p_Curve.GValues1, p_Curve.GValues3, p_Curve.GValues5);
        return Math.Max(p_Curve.YValues3.x, Math.Min(p_Curve.YValues3.y, s_Y));
    }

    /// <summary>
    /// The spline as the sum of one cubic for its course up to a place and one for what it does from there, each
    /// clamped to its own part's range, which holds it still over the other's. The place is the one that fits best.
    /// </summary>
    public static IPolynomialOperatorData Fit(ISplineCurve p_Curve) => s_Fitted.GetValue(p_Curve, p_C =>
    {
        var s_Y = Enumerable.Range(0, c_Samples).Select(i => (double)Evaluate(p_C, Place(i))).ToArray();
        var s_Best = double.MaxValue;
        IPolynomialOperatorData? s_Result = null;
        for (var s_Split = c_Samples / c_Splits; s_Split < c_Samples - 1; s_Split += c_Samples / c_Splits)
        {
            var s_At = s_Split;
            var s_First = s_Y.Select((y, i) => i < s_At ? y : s_Y[s_At]).ToArray();
            var s_Second = s_Y.Select((y, i) => i > s_At ? y - s_Y[s_At] : 0).ToArray();
            var (s_FirstPart, s_SecondPart) = (Part(s_First, 0, s_At), Part(s_Second, s_At, c_Samples - 1));
            var s_Error = s_Y.Select((y, i) => Square(y - Value(s_FirstPart, Place(i)) - Value(s_SecondPart, Place(i)))).Sum();
            if (s_Error >= s_Best)
                continue;

            s_Best = s_Error;
            s_Result = s_Types.Create<IPolynomialOperatorData>(p_New =>
            {
                p_New.Operation = PolynomialOperation.Addition;
                p_New.FirstOperand = s_FirstPart;
                p_New.SecondOperand = s_SecondPart;
                p_New.MinClampResult = (float)s_Y.Min();
                p_New.MaxClampResult = (float)s_Y.Max();
            });
        }

        return s_Result!;
    });

    /// <summary>
    /// The scale and the middle of the ball, for a sphere of the part's outer radius, that spans what the part does
    /// between its zenith angles, which are from straight up. The hollow inside and a missing side are filled.
    /// </summary>
    public static (Vec3 Scale, Vec3 Pivot) Ball(ISuperSphereEvaluatorData p_Part)
    {
        var (s_Start, s_End) = (Math.Min(p_Part.StartZenithAngle, p_Part.EndZenithAngle), Math.Max(p_Part.StartZenithAngle, p_Part.EndZenithAngle));
        var (s_Top, s_Bottom) = (MathF.Cos(s_Start * MathF.PI / 180), MathF.Cos(s_End * MathF.PI / 180));
        var s_Width = s_Start <= 90 && s_End >= 90 ? 1 : Math.Max(MathF.Sin(s_Start * MathF.PI / 180), MathF.Sin(s_End * MathF.PI / 180));
        return (new Vec3 { x = p_Part.Scale.x * s_Width, y = p_Part.Scale.y * (s_Top - s_Bottom) / 2, z = p_Part.Scale.z * s_Width },
            new Vec3 { x = p_Part.Pivot.x, y = p_Part.Pivot.y + p_Part.Scale.y * (s_Top + s_Bottom) / 2, z = p_Part.Pivot.z });
    }

    private static float Place(int p_Sample) => p_Sample / (c_Samples - 1f);

    private static double Square(double p_Value) => p_Value * p_Value;

    private static float At(int p_Index, IVec4 p_First, IVec4 p_Second, IVec4 p_Third)
    {
        var s_Four = p_Index < 4 ? p_First : p_Index < 8 ? p_Second : p_Third;
        return (p_Index & 3) switch { 0 => s_Four.x, 1 => s_Four.y, 2 => s_Four.z, _ => s_Four.w };
    }

    private static double Value(IPolynomialTempData p_Part, double p_X) => Math.Max(p_Part.MinClamp, Math.Min(p_Part.MaxClamp, Cubic(p_Part.Coefficients, p_X)));

    private static double Cubic(IVec4 p_C, double p_X) => ((p_C.x * p_X + p_C.y) * p_X + p_C.z) * p_X + p_C.w;

    /// <summary>The clamped cubic nearest to the samples, which move from one sample to another only.</summary>
    private static IPolynomialTempData Part(double[] p_Y, int p_From, int p_To)
    {
        double s_Min = p_Y.Min(), s_Max = p_Y.Max(), s_Near = (s_Max - s_Min) * 1e-6;
        var s_Best = double.MaxValue;
        IPolynomialTempData? s_Result = null;
        var s_Use = p_Y.Select((_, i) => i >= p_From && i <= p_To).ToArray();
        for (var s_Pass = 0; s_Pass < c_Passes; ++s_Pass)
        {
            if (s_Use.Count(p_U => p_U) < 4 || LeastSquares(p_Y, s_Use) is not { } s_Cubic)
                break;

            var s_Part = s_Types.Create<IPolynomialTempData>(p_New =>
            {
                p_New.Coefficients = s_Cubic;
                p_New.ScaleValue = 1;
                p_New.MinClamp = (float)s_Min;
                p_New.MaxClamp = (float)s_Max;
            });
            var s_Error = p_Y.Select((y, i) => Square(y - Value(s_Part, Place(i)))).Sum();
            if (s_Error < s_Best)
                (s_Best, s_Result) = (s_Error, s_Part);

            // Where the samples are at an end of the range, the cubic may be anywhere beyond it.
            var s_Next = p_Y.Select((y, i) => !(y <= s_Min + s_Near && Cubic(s_Cubic, Place(i)) <= s_Min || y >= s_Max - s_Near && Cubic(s_Cubic, Place(i)) >= s_Max)).ToArray();
            if (s_Next.SequenceEqual(s_Use))
                break;
            s_Use = s_Next;
        }

        return s_Result ?? s_Types.Create<IPolynomialTempData>(p_New =>
        {
            p_New.Coefficients = new Vec4 { w = (float)s_Max };
            p_New.ScaleValue = 1;
            p_New.MinClamp = (float)s_Min;
            p_New.MaxClamp = (float)s_Max;
        });
    }

    /// <summary>The cubic with the least squares from the samples in use, none where they do not say.</summary>
    private static Vec4? LeastSquares(double[] p_Y, bool[] p_Use)
    {
        var m = new double[4, 5];
        for (var i = 0; i < p_Y.Length; ++i)
        {
            if (!p_Use[i])
                continue;
            double x = Place(i);
            double[] s_Powers = [x * x * x, x * x, x, 1];
            for (var r = 0; r < 4; ++r)
            {
                for (var c = 0; c < 4; ++c)
                    m[r, c] += s_Powers[r] * s_Powers[c];
                m[r, 4] += s_Powers[r] * p_Y[i];
            }
        }

        for (var c = 0; c < 4; ++c)
        {
            var s_Pivot = Enumerable.Range(c, 4 - c).MaxBy(r => Math.Abs(m[r, c]));
            if (Math.Abs(m[s_Pivot, c]) < 1e-12)
                return null;
            for (var k = 0; k < 5; ++k)
                (m[c, k], m[s_Pivot, k]) = (m[s_Pivot, k], m[c, k]);
            for (var r = 0; r < 4; ++r)
            {
                var s_Times = r == c ? 0 : m[r, c] / m[c, c];
                for (var k = c; k < 5; ++k)
                    m[r, k] -= s_Times * m[c, k];
            }
        }

        return new Vec4 { x = (float)(m[0, 4] / m[0, 0]), y = (float)(m[1, 4] / m[1, 1]), z = (float)(m[2, 4] / m[2, 2]), w = (float)(m[3, 4] / m[3, 3]) };
    }
}
