using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using fb.Entity;
using fb.WorldRender;
using fb.GameShared;
using RimeLib.Frostbite;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// Frostbite 2013.2's LightEffectEntityData, which plays a light of its partition. One that is not visible by itself is
/// taken too, as the effect turns it on and off.
/// </summary>
public class EffectLights : IEffectLights
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public IReadOnlyList<EffectLight> Of(DatabasePartitionBase p_Partition)
    {
        var s_Lights = new List<EffectLight>();
        foreach (var s_Effect in p_Partition.Instances.OfType<LightEffectEntityData>())
        {
            if (s_Effect.Light.PartitionGuid != p_Partition.PartitionGuid
                || p_Partition.Instances.FirstOrDefault(p_I => p_I.InstanceId.Equals(s_Effect.Light.InstanceId)) is not PointLightEntityData s_Light)
                continue;

            // A negative lifetime is one without end, which the curve has no time to follow in: it stays at its start.
            var s_Endless = s_Effect.Lifetime <= 0;
            s_Lights.Add(new EffectLight(s_Effect.InstanceId,
                new Vector3(s_Light.Color.x, s_Light.Color.y, s_Light.Color.z) * s_Light.Intensity, s_Light.Radius,
                s_Endless ? new Vector4(0, 0, 0, s_Effect.IntensityCurve.w)
                    : new Vector4(s_Effect.IntensityCurve.x, s_Effect.IntensityCurve.y, s_Effect.IntensityCurve.z, s_Effect.IntensityCurve.w),
                (s_Effect.IntensityMin, s_Effect.IntensityMax), (s_Effect.RandomIntensityMin, s_Effect.RandomIntensityMax),
                s_Endless ? 1 : s_Effect.Lifetime, s_Endless || s_Effect.Looping));
        }
        return s_Lights;
    }
}
