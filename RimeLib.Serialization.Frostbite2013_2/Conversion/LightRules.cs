using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>What lights and visual environments become in Frostbite 2.</summary>
internal static class LightRules
{
    private static readonly string[] s_Fade = ["TransparencyFadeStart", "TransparencyFadeEnd", "TransparencyFadeClamp", "TransparencyFadeCurve"];

    public static Conversion.ConversionRules ToFrostbite2 { get; } = new()
    {
        Types = new Dictionary<string, string>
        {
            // Frostbite 2's effects have their lights as emitters that act as one (IDerivedFields.Light).
            ["LightEffectEntityData"] = "EmitterEntityData",
            // A visual environment logic fades in, by an area say: Frostbite 2's placed ones take a visibility as well.
            ["LogicVisualEnvironmentReferenceObjectData"] = "VisualEnvironmentReferenceObjectData",
        },
        ReplacedAcross = Environments.Fill,
        Fields = new Dictionary<(string, string), FieldSource>
        {
            [("FogComponentData", "TransparencyFadeStart")] = new("", p_Fog => Fade((IFogComponentData)p_Fog).Start) { Reads = s_Fade },
            [("FogComponentData", "TransparencyFadeEnd")] = new("", p_Fog => Fade((IFogComponentData)p_Fog).End) { Reads = s_Fade },
            [("FogComponentData", "TransparencyFadeClamp")] = new("", p_Fog => Fade((IFogComponentData)p_Fog).Clamp) { Reads = s_Fade },
            // A visual environment's radiosity has no switch to turn it off here.
            [("EnlightenComponentData", "Enable")] = new("", _ => true),
            // Frostbite 2 ranks a placed environment by its reference, and what logic shows above all others.
            [("LogicVisualEnvironmentReferenceObjectData", "Priority")] = new("Blueprint.Object.Priority", p_Priority => 10000000 + (p_Priority as int? ?? 0)),
            // A light that only bounces (no direct light) has no switch in Frostbite 2, and its renderer hands Enlighten
            // only the lights it draws: hidden, it would light nothing, its bounce included. So it stays shown, bounces
            // what this engine's would (Override: the colour scale as it is, Multiply's product worked out), and gives
            // just above the least direct light the renderer keeps, too little to see or to shine through floors.
            [("LocalLightEntityData", "Visible")] = new("", p_Light => p_Light is ILocalLightEntityData { Visible: true } s_Light && (s_Light.DirectLightEnable || s_Light.EnlightenEnable))
            {
                Reads = ["Visible", "DirectLightEnable", "EnlightenEnable"],
            },
            [("LocalLightEntityData", "EnlightenColorMode")] = new("", p_Light => BouncesOnly(p_Light) ? EnlightenColorMode.EnlightenColorMode_Override : ((ILocalLightEntityData)p_Light).EnlightenColorMode)
            {
                Reads = ["EnlightenColorMode", "DirectLightEnable", "EnlightenEnable", "Visible"],
            },
            [("LocalLightEntityData", "EnlightenColorScale")] = new("", p_Light => BouncesOnly(p_Light) ? BounceColor((ILocalLightEntityData)p_Light) : ((ILocalLightEntityData)p_Light).EnlightenColorScale)
            {
                Reads = ["EnlightenColorScale", "EnlightenColorMode", "Color", "Intensity", "DirectLightEnable", "EnlightenEnable", "Visible"],
            },
            [("LocalLightEntityData", "Intensity")] = new("", p_Light => BouncesOnly(p_Light) ? LeastDirectIntensity((ILocalLightEntityData)p_Light) : ((ILocalLightEntityData)p_Light).Intensity)
            {
                Reads = ["Intensity", "Color", "Radius", "DirectLightEnable", "EnlightenEnable", "Visible"],
            },
        },
    };

    /// <summary>
    /// How transparent surfaces fade by distance, without the curve Frostbite 2 does not have: along the line through where
    /// the curve reaches 15 and 85 percent of its end, up to that end. Without such a line, as for a curve that falls to 0
    /// again, only the end counts.
    /// </summary>
    private static (float Start, float End, float Clamp) Fade(IFogComponentData p_Fog)
    {
        const int c_Steps = 500;
        var s_Curve = p_Fog.TransparencyFadeCurve;
        var s_Last = MathF.Min(p_Fog.TransparencyFadeClamp, 1);

        float At(float p_X) => float.Clamp(((s_Curve.x * p_X + s_Curve.y) * p_X + s_Curve.z) * p_X + s_Curve.w, 0, 1);

        var s_End = At(s_Last);
        float Reaches(float p_Share) => Enumerable.Range(0, c_Steps + 1).Select(p_I => s_Last * p_I / c_Steps).First(p_X => At(p_X) >= p_Share * s_End);

        var s_Low = Reaches(0.15f);
        var s_High = Reaches(0.85f);
        if (s_High <= s_Low)
            return (p_Fog.TransparencyFadeStart, p_Fog.TransparencyFadeEnd, s_End);

        var s_Slope = (At(s_High) - At(s_Low)) / (s_High - s_Low);
        var s_Range = p_Fog.TransparencyFadeEnd - p_Fog.TransparencyFadeStart;
        var s_Start = p_Fog.TransparencyFadeStart + (s_Low - At(s_Low) / s_Slope) * s_Range;
        return (s_Start, s_Start + s_Range / s_Slope, s_End);
    }

    /// <summary>Whether a light gives no direct light, only what Enlighten makes of it.</summary>
    private static bool BouncesOnly(object p_Light) => p_Light is ILocalLightEntityData { Visible: true, DirectLightEnable: false, EnlightenEnable: true };

    /// <summary>What a light gives Enlighten: in Multiply mode its colour scale times its colour and intensity.</summary>
    private static IVec3 BounceColor(ILocalLightEntityData p_Light) => p_Light.EnlightenColorMode == EnlightenColorMode.EnlightenColorMode_Override
        ? p_Light.EnlightenColorScale
        : new Vec3
        {
            x = p_Light.EnlightenColorScale.x * p_Light.Color.x * p_Light.Intensity,
            y = p_Light.EnlightenColorScale.y * p_Light.Color.y * p_Light.Intensity,
            z = p_Light.EnlightenColorScale.z * p_Light.Color.z * p_Light.Intensity,
        };

    /// <summary>
    /// Frostbite 2 drops a light whose colour times intensity times radius has a squared length under 1e-5. This intensity
    /// makes that length 0.01 (squared 1e-4), a ten-thousandth of what an ordinary lamp of intensity 5 and radius 5 gives.
    /// </summary>
    private static float LeastDirectIntensity(ILocalLightEntityData p_Light)
    {
        var s_Length = MathF.Sqrt(p_Light.Color.x * p_Light.Color.x + p_Light.Color.y * p_Light.Color.y + p_Light.Color.z * p_Light.Color.z) * MathF.Max(p_Light.Radius, 0.001f);
        return s_Length > 0 ? 0.01f / s_Length : 0;
    }
}
