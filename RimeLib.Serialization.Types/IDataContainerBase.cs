namespace RimeLib.Serialization.Types;

/// <summary>
/// What every data container interface extends (through <c>IDataContainer</c>): the object's id and the
/// partition it's in, which <see cref="DataContainerBase"/> holds and no game declares as a field.
/// Implemented by the <see cref="DataContainerBase"/> every game's data containers derive from.
/// </summary>
public interface IDataContainerBase : IEbxSerializable
{
    DataContainerId InstanceId { get; set; }

    DatabasePartitionBase? Partition { get; set; }
}
