using RimeLib.Frostbite;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>Frostbite 2's, as the partitions are the same.</summary>
public class EbxTypeLibrary : Frostbite2_0.EbxTypeLibrary
{
    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];
}
