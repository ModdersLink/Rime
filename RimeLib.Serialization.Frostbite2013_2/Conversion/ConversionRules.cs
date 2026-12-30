using RimeLib.Frostbite;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>What converting holds for every game of this engine; what is one game's own content is in its <see cref="IGameConversionRules"/>.</summary>
public class ConversionRules : IConversionRules
{
    private static readonly Conversion.ConversionRules s_ToFrostbite2 = Conversion.ConversionRules.Combine(
        ObjectRules.ToFrostbite2, EmitterRules.ToFrostbite2, LightRules.ToFrostbite2, SoundRules.ToFrostbite2,
        // A sub-world's network registry is a partition beside it.
        new Conversion.ConversionRules { NetworkRegistrySuffix = "_networkregistry_win32" });

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public Conversion.ConversionRules? For(EngineType p_Target) => p_Target == EngineType.Frostbite2_0 ? s_ToFrostbite2 : null;
}
