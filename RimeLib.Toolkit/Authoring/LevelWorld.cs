using RimeLib.Serialization;

namespace RimeLib.Toolkit.Authoring;

public interface ILevelWorld : IEngineInterface
{
    /// <summary>
    /// A partition that places the blueprints with their object variations, as the root of a bundle that has them. The
    /// bundle's registry goes into it.
    /// </summary>
    DatabasePartitionBase ObjectRoot(string p_Name, IEnumerable<(DatabasePartitionBase Blueprint, DatabasePartitionBase? Variation)> p_Objects);
}
