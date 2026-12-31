using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2013_2;

public class PartitionGenerator : Frostbite2_0.PartitionGenerator
{
    protected override EbxFormat Format => EbxFormat.Frostbite2013_2;

    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2, EngineType.Frostbite2014_1, EngineType.Frostbite2014_4, EngineType.Frostbite2015_4];
}
