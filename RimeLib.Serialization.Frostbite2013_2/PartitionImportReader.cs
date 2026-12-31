using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Frostbite2013_2;

public class PartitionImportReader : Frostbite2_0.PartitionImportReader
{
    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2, EngineType.Frostbite2014_1, EngineType.Frostbite2014_4, EngineType.Frostbite2015_4, EngineType.Frostbite2016_4, EngineType.Frostbite2018_2];

    public override VehicleMenu? ReadVehicleMenu(IObjectVariant p_Variant) => null;
}
