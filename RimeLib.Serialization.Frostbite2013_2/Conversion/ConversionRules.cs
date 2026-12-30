using RimeLib.Frostbite;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>What converting partitions of this engine takes. What two games have the same of is found by comparing them (<see cref="SharedInstances"/>).</summary>
public class ConversionRules : IConversionRules
{
    private static readonly Conversion.ConversionRules s_ToFrostbite2 = Conversion.ConversionRules.Combine(
        ObjectRules.ToFrostbite2, EmitterRules.ToFrostbite2, LightRules.ToFrostbite2, SoundRules.ToFrostbite2, MaterialRules.ToFrostbite2);

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public Conversion.ConversionRules? For(EngineType p_Target) => p_Target == EngineType.Frostbite2_0 ? s_ToFrostbite2 : null;
}
