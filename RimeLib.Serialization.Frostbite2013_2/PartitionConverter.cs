using RimeLib.Frostbite;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>Reads partitions the way Frostbite 2 does, with Battlefield 4's types when the caller names none.</summary>
public class PartitionConverter : Frostbite2_0.PartitionConverter
{
    public PartitionConverter() : this(null)
    {
    }

    private PartitionConverter(IContainerTypeResolver? p_Types) : base(p_Types)
    {
    }

    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2, EngineType.Frostbite2014_1, EngineType.Frostbite2014_4, EngineType.Frostbite2015_4, EngineType.Frostbite2016_4, EngineType.Frostbite2018_2];

    public override IPartitionConverter ForGame(IContainerTypeResolver p_Types) => new PartitionConverter(p_Types);
}
