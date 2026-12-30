using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization.Frostbite2_0;

using Math = System.Math;
using Rime.Serialization.Types;

/// <summary>
/// The speed at which mesh particles turn. Frostbite 2 turns such a particle's axes while they are as long as its sizes
/// along them, and only then makes them upright again (fb::EmitterInstance::processEmittable): a flat particle turns as
/// many times faster as it is flat. Its own emitters have the same size along every axis; others' speeds are divided by
/// what the engine makes of them.
/// </summary>
internal static class EmitterSpin
{
    private const int c_Steps = 20;

    /// <summary>How many times faster a particle may turn at one time than at another before its size is held instead.</summary>
    private const double c_Steady = 2;

    public static void Settle(IEnumerable<IEmitterTemplateData> p_Templates, Func<CtrRefBase, DataContainerBase?> p_Find)
    {
        foreach (var s_Template in p_Templates.Where(p_T => p_T.EmittableType == EmittableType.ParticleMesh))
        {
            var s_Processors = new List<IProcessorData>();
            for (var s_Next = p_Find((CtrRefBase)s_Template.RootProcessor) as IProcessorData; s_Next != null && !s_Processors.Contains(s_Next); s_Next = p_Find((CtrRefBase)s_Next.NextProcessor) as IProcessorData)
                s_Processors.Add(s_Next);

            if (s_Processors.OfType<ISpawnRotationSpeedData>().FirstOrDefault() is not { } s_Speed)
                continue;

            var s_All = s_Processors.OfType<IUpdateSizeData>().FirstOrDefault();
            IProcessorData?[] s_Axes = [s_Processors.OfType<IUpdateSizeXData>().FirstOrDefault(), s_Processors.OfType<IUpdateSizeYData>().FirstOrDefault(), s_Processors.OfType<IUpdateSizeZData>().FirstOrDefault()];
            if (s_Axes.All(p_A => p_A == null))
                continue;

            double[] Factors() => Enumerable.Range(0, c_Steps).Select(i =>
            {
                var x = (i + 0.5) / c_Steps;
                var s_Size = s_Axes.Select(p_A => (p_A ?? s_All) is { } s_Axis ? Math.Max(Value(s_Axis, x, p_Find), 1e-4) : 1).ToArray();
                return Factor(s_Size[0], s_Size[1], s_Size[2]);
            }).ToArray();

            var s_Factors = Factors();
            if (s_Factors.Max() > c_Steady * s_Factors.Min())
            {
                // A size that comes near nothing would throw the particle about: each stays at what it is on the way.
                foreach (var s_Axis in s_Axes.OfType<IProcessorData>().Where(p_A => !p_A.Pre.IsNull()))
                {
                    var s_Mean = (float)Enumerable.Range(0, c_Steps).Average(i => Math.Abs(Value(s_Axis, (i + 0.5) / c_Steps, p_Find)));
                    s_Axis.Pre.SetValue(new CtrRefBase());
                    s_Axis.DefaultValues = new Vec4 { x = s_Mean, y = s_Mean, z = s_Mean, w = s_Mean };
                }

                s_Factors = Factors();
            }

            s_Speed.RotationSpeed /= (float)s_Factors.Average();
        }
    }

    /// <summary>
    /// How many times faster than told a particle of the sizes turns about the axis the engine gives it, the same along
    /// all three: each of the turn's parts grows by the sizes of the two axes it moves over each other, the way around in
    /// which the engine makes them upright again, up first.
    /// </summary>
    internal static double Factor(double p_X, double p_Y, double p_Z)
    {
        double s_Pitch = p_Z / p_Y, s_Yaw = p_Z / p_X, s_Roll = p_X / p_Y;
        return Math.Sqrt((s_Pitch * s_Pitch + s_Yaw * s_Yaw + s_Roll * s_Roll) / 3);
    }

    /// <summary>What a processor makes of a particle at a part of its life, as far as that does not depend on more.</summary>
    private static double Value(IProcessorData p_Processor, double p_Time, Func<CtrRefBase, DataContainerBase?> p_Find)
    {
        var x = p_Processor.EvaluatorInput switch { EmittableField.EfZero => 0, EmittableField.EfOne => 1, _ => p_Time };
        double Cubic(IVec4 p_C, float p_Min, float p_Max, float p_Scale) => Math.Max(p_Min, Math.Min(p_Max, ((p_C.x * x + p_C.y) * x + p_C.z) * x + p_C.w)) * p_Scale;
        double Part(IPolynomialTempData p_Part) => Cubic(p_Part.Coefficients, p_Part.MinClamp, p_Part.MaxClamp, p_Part.ScaleValue);

        return p_Find((CtrRefBase)p_Processor.Pre) switch
        {
            IPolynomialData s_One => Cubic(s_One.Coefficients, s_One.MinClamp, s_One.MaxClamp, s_One.ScaleValue),
            IPolynomialOperatorData s_Two => Math.Max(s_Two.MinClampResult, Math.Min(s_Two.MaxClampResult, s_Two.Operation switch
            {
                PolynomialOperation.Addition => Part(s_Two.FirstOperand) + Part(s_Two.SecondOperand),
                PolynomialOperation.Subtraction => Part(s_Two.FirstOperand) - Part(s_Two.SecondOperand),
                _ => Part(s_Two.FirstOperand) * Part(s_Two.SecondOperand),
            })),
            ISphereEvaluatorData s_Sphere => s_Sphere.Pivot.x * s_Sphere.Radius,
            _ => p_Processor.DefaultValues.x,
        };
    }
}
