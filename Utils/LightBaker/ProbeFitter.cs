using System.Numerics;

namespace LightBaker;

/// <summary>
/// Changes the probes of a grid a little, so that the surfaces that read them get the right light: least squares by conjugate
/// gradients, each part and colour on its own.
/// </summary>
public static class ProbeFitter
{
    /// <summary>How strongly a probe keeps its baked light.</summary>
    private const float c_Strength = 5.0f;
    private const int c_Rounds = 12;
    /// <summary>Each part and colour.</summary>
    private const int c_Jobs = GridLight.PartCount * 3;
    /// <summary>Darker light does not matter.</summary>
    private const float c_SmallestLight = 0.001f;
    private const float c_SmallestWeight = 0.01f;
    /// <summary>For each probe.</summary>
    private const int c_NumbersOfSolver = 4;
    private const int c_CellsPerStrip = 1 << 15;
    /// <summary>In cells. Probes farther away have no influence that can be seen.</summary>
    private const int c_Margin = 8;

    /// <summary>One probe that a place reads. The weight has the factors of the place and of the probe, so that all errors and changes are shares.</summary>
    private readonly record struct Reading(int Probe, float Weight);

    /// <param name="p_Places">On surfaces or in the air.</param>
    /// <param name="p_IsUsed">Chooses the places that read this grid.</param>
    public static void Fit(ProbeGrid p_Grid, ILightBaker p_Baker, IEnumerable<(Vector3 Position, Vector3 Normal)> p_Places, Func<(Vector3 Position, Vector3 Normal), bool> p_IsUsed, int p_Threads)
    {
        // The probes at the border have the light of the wider grid
        var s_Border = p_Grid.FindBorder();

        foreach (var (s_First, s_End) in p_Grid.SplitIntoStrips(c_CellsPerStrip))
        {
            bool IsInStrip((Vector3 Position, Vector3 Normal) p_Place)
            {
                var s_X = p_Grid.GetCellOfSurface(p_Place.Position, p_Place.Normal).X;
                return s_X >= s_First - 1 && s_X < s_End + c_Margin;
            }

            // The garbage of a strip needs as much memory as the grids
            GC.Collect();
            FitStrip(p_Grid, p_Baker, [.. p_Places.Where(IsInStrip).Where(p_IsUsed)], s_Border, s_First, s_End, p_Threads);
        }
    }

    /// <summary>Changes the probes from one X to another. Those before it are ready, those behind it change only for this strip.</summary>
    private static void FitStrip(ProbeGrid p_Grid, ILightBaker p_Baker, (Vector3 Position, Vector3 Normal)[] p_Places, HashSet<Cell> p_Border, int p_First, int p_End, int p_Threads)
    {
        var s_Corners = p_Grid.Probes.Keys.Where(p_Corner => p_Corner.X >= p_First && p_Corner.X <= p_End + c_Margin).Order().ToArray();
        var s_Numbers = s_Corners.Select((p_Corner, i) => (p_Corner, i)).ToDictionary(p_Pair => p_Pair.p_Corner, p_Pair => p_Pair.i);
        var s_Lights = s_Corners.Select(p_Corner => p_Grid.Probes[p_Corner].Light!).ToArray();

        var s_Scales = s_Corners.Select((p_Corner, i) => p_Border.Contains(p_Corner) ? 0.0f : GetMeanBrightness([.. s_Lights[i].Parts.Select(p_Part => p_Part.Constant)])).ToArray();

        var s_Readings = new Reading[p_Places.Length][];
        var s_Sums = new Vector4[s_Corners.Length * c_Jobs];
        var s_Options = new ParallelOptions { MaxDegreeOfParallelism = p_Threads };

        foreach (var (s_First, s_Count, s_Errors) in p_Baker.BakeSurfaces(p_Places, p_Threads))
        {
            Parallel.For(0, s_Count, s_Options, i =>
            {
                var (s_Position, s_Normal) = p_Places[s_First + i];
                var s_Found = p_Grid.FindProbesOfSurface(s_Position, s_Normal);
                var s_Total = s_Found.Sum(p_Found => p_Found.Weight);
                var s_Used = s_Found.Where(p_Found => p_Found.Weight > s_Total * c_SmallestWeight).ToArray();

                var s_Now = new Vector3[GridLight.PartCount];
                foreach (var (_, s_Probe, s_Weight) in s_Used)
                {
                    for (var k = 0; k < s_Now.Length; ++k)
                        s_Now[k] += GridLight.GetColour(s_Probe.Light!.Parts[k], new Vector4(s_Normal, 1.0f)) * (s_Weight / s_Total);
                }

                var s_Light = s_Errors.AsSpan(i * GridLight.PartCount, GridLight.PartCount);
                var s_Brightness = GetMeanBrightness(s_Now);
                var s_Factor = 1.0f / (MathF.Sqrt(s_Brightness * MathF.Max(GetMeanBrightness(s_Light), s_Brightness)) + c_SmallestLight);
                for (var k = 0; k < s_Now.Length; ++k)
                    s_Light[k] = (s_Light[k] - s_Now[k]) * s_Factor;

                s_Readings[s_First + i] =
                [
                    .. from p_Found in s_Used
                       where s_Numbers.ContainsKey(p_Found.Corner)
                       let s_Number = s_Numbers[p_Found.Corner]
                       select new Reading(s_Number, p_Found.Weight / s_Total * s_Factor * s_Scales[s_Number]),
                ];
            });

            // Each thread adds to its own probes, always in the order of the places
            Parallel.For(0, p_Threads, s_Options, p_Thread =>
            {
                for (var i = 0; i < s_Count; ++i)
                {
                    foreach (var (s_Probe, s_Weight) in s_Readings[s_First + i])
                    {
                        if (s_Probe % p_Threads == p_Thread)
                            AddErrors(s_Sums.AsSpan(s_Probe * c_Jobs, c_Jobs), s_Errors.AsSpan(i * GridLight.PartCount, GridLight.PartCount), new Vector4(p_Places[s_First + i].Normal, 1.0f) * s_Weight);
                    }
                }
            });
        }

        var s_Inverses = InvertOwnParts(s_Readings, p_Places, s_Corners.Length);
        Parallel.For(0, c_Jobs, s_Options, () => new Vector4[s_Corners.Length * c_NumbersOfSolver], (p_Job, _, p_Memory) =>
        {
            Solve(s_Readings, p_Places, s_Inverses, s_Sums, p_Job, p_Memory);
            return p_Memory;
        }, _ => { });

        for (var i = 0; i < s_Corners.Length && s_Corners[i].X < p_End; ++i)
        {
            ProbeLight[] s_Parts = [.. s_Lights[i].Parts];
            for (var k = 0; k < s_Parts.Length; ++k)
            {
                s_Parts[k].Red += s_Sums[i * c_Jobs + k * 3] * s_Scales[i];
                s_Parts[k].Green += s_Sums[i * c_Jobs + k * 3 + 1] * s_Scales[i];
                s_Parts[k].Blue += s_Sums[i * c_Jobs + k * 3 + 2] * s_Scales[i];
            }

            p_Grid.Probes[s_Corners[i]] = p_Grid.Probes[s_Corners[i]] with { Light = s_Lights[i] with { Parts = s_Parts } };
        }
    }

    /// <summary>Adds the errors of one place to the sums of a probe.</summary>
    private static void AddErrors(Span<Vector4> p_Sums, ReadOnlySpan<Vector3> p_Errors, Vector4 p_Factors)
    {
        for (var k = 0; k < p_Errors.Length; ++k)
        {
            p_Sums[k * 3] += p_Factors * p_Errors[k].X;
            p_Sums[k * 3 + 1] += p_Factors * p_Errors[k].Y;
            p_Sums[k * 3 + 2] += p_Factors * p_Errors[k].Z;
        }
    }

    private static float GetMeanBrightness(ReadOnlySpan<Vector3> p_Colours)
    {
        var s_Sum = 0.0f;
        for (var i = 0; i < GridLight.TimeCount; ++i)
            s_Sum += GridLight.GetBrightness(p_Colours, i);

        return s_Sum / GridLight.TimeCount + c_SmallestLight;
    }

    /// <summary>For each probe the inverse of its own part of the equations, which makes the steps of the gradients larger.</summary>
    private static Matrix4x4[] InvertOwnParts(Reading[][] p_Readings, (Vector3 Position, Vector3 Normal)[] p_Places, int p_ProbeCount)
    {
        var s_Sums = Enumerable.Repeat(Matrix4x4.Identity * c_Strength, p_ProbeCount).ToArray();
        for (var i = 0; i < p_Readings.Length; ++i)
        {
            var n = new Vector4(p_Places[i].Normal, 1.0f);
            var s_Product = new Matrix4x4(
                n.X * n.X, n.X * n.Y, n.X * n.Z, n.X * n.W,
                n.Y * n.X, n.Y * n.Y, n.Y * n.Z, n.Y * n.W,
                n.Z * n.X, n.Z * n.Y, n.Z * n.Z, n.Z * n.W,
                n.W * n.X, n.W * n.Y, n.W * n.Z, n.W * n.W);
            foreach (var (s_Probe, s_Weight) in p_Readings[i])
                s_Sums[s_Probe] += s_Product * (s_Weight * s_Weight);
        }

        return Array.ConvertAll(s_Sums, p_Sum =>
        {
            Matrix4x4.Invert(p_Sum, out var s_Inverse);
            return s_Inverse;
        });
    }

    /// <param name="p_Sums">Has the errors of all jobs and gets the changes.</param>
    /// <param name="p_Memory">For the numbers of <see cref="c_NumbersOfSolver"/>.</param>
    private static void Solve(Reading[][] p_Readings, (Vector3 Position, Vector3 Normal)[] p_Places, Matrix4x4[] p_Inverses, Vector4[] p_Sums, int p_Job, Vector4[] p_Memory)
    {
        var s_Count = p_Inverses.Length;
        var s_Result = p_Memory.AsSpan(0, s_Count);
        var s_Rest = p_Memory.AsSpan(s_Count, s_Count);
        var s_Direction = p_Memory.AsSpan(s_Count * 2, s_Count);
        var s_Product = p_Memory.AsSpan(s_Count * 3, s_Count);
        s_Result.Clear();

        for (var i = 0; i < s_Count; ++i)
        {
            s_Rest[i] = p_Sums[i * c_Jobs + p_Job];
            s_Direction[i] = Vector4.Transform(s_Rest[i], p_Inverses[i]);
        }

        var s_Size = Dot(s_Rest, s_Direction);
        for (var s_Round = 0; s_Round < c_Rounds && s_Size > 0.0; ++s_Round)
        {
            for (var i = 0; i < s_Count; ++i)
                s_Product[i] = s_Direction[i] * c_Strength;

            for (var i = 0; i < p_Readings.Length; ++i)
            {
                var s_Normal = new Vector4(p_Places[i].Normal, 1.0f);
                var s_Value = 0.0f;
                foreach (var (s_Probe, s_Weight) in p_Readings[i])
                    s_Value += Vector4.Dot(s_Direction[s_Probe], s_Normal) * s_Weight;

                AddToProbes(s_Product, p_Readings[i], s_Normal * s_Value);
            }

            var s_Step = (float)(s_Size / Dot(s_Direction, s_Product));
            var s_NewSize = 0.0;
            for (var i = 0; i < s_Count; ++i)
            {
                s_Result[i] += s_Direction[i] * s_Step;
                s_Rest[i] -= s_Product[i] * s_Step;
                s_Product[i] = Vector4.Transform(s_Rest[i], p_Inverses[i]);
                s_NewSize += Vector4.Dot(s_Rest[i], s_Product[i]);
            }

            var s_Share = (float)(s_NewSize / s_Size);
            for (var i = 0; i < s_Count; ++i)
                s_Direction[i] = s_Product[i] + s_Direction[i] * s_Share;

            s_Size = s_NewSize;
        }

        for (var i = 0; i < s_Count; ++i)
            p_Sums[i * c_Jobs + p_Job] = s_Result[i];
    }

    private static void AddToProbes(Span<Vector4> p_Sums, Reading[] p_Readings, Vector4 p_Value)
    {
        foreach (var (s_Probe, s_Weight) in p_Readings)
            p_Sums[s_Probe] += p_Value * s_Weight;
    }

    private static double Dot(ReadOnlySpan<Vector4> a, ReadOnlySpan<Vector4> b)
    {
        var s_Sum = 0.0;
        for (var i = 0; i < a.Length; ++i)
            s_Sum += Vector4.Dot(a[i], b[i]);

        return s_Sum;
    }
}
