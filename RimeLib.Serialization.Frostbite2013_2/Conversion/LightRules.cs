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
    public static Conversion.ConversionRules ToFrostbite2 { get; } = new()
    {
        Types = new Dictionary<string, string>
        {
            // Frostbite 2's effects have their lights as emitters that act as one (IDerivedFields.Light).
            ["LightEffectEntityData"] = "EmitterEntityData",
            // A visual environment logic fades in, by an area say: Frostbite 2's placed ones take a visibility as well.
            ["LogicVisualEnvironmentReferenceObjectData"] = "VisualEnvironmentReferenceObjectData",
        },
        Fields = new Dictionary<(string, string), FieldSource>
        {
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
