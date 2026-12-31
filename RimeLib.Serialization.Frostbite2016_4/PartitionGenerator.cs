using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2016_4;

public class PartitionGenerator : Frostbite2_0.PartitionGenerator
{
    protected override EbxFormat Format => EbxFormat.Frostbite2016_4;

    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2016_4];
}
