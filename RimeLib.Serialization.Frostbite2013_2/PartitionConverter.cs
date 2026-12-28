using RimeLib.Frostbite;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>Reads partitions the way Frostbite 2 does, with Battlefield 4's types when the caller names none.</summary>
public class PartitionConverter : Frostbite2_0.PartitionConverter
{
    protected override IContainerTypeResolver DefaultTypes => GameTypes.Default(EngineType.Frostbite2013_2);

    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];
}
