using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Toolkit.Authoring;

/// <summary>The stock vehicle to export for an artist: the partition of its VehicleBlueprint.</summary>
public sealed record VehicleReferenceRequest(string Subject);

/// <summary>
/// A stock vehicle. <see cref="Model"/> is a glb with a node for each part that the vehicle draws, named part_ and its number,
/// in the place where the part rests. <see cref="Version"/> is <see cref="WeaponReference.CurrentVersion"/>.
/// </summary>
public sealed record VehicleReference(int Version, string Vehicle, List<VehicleReferenceComponent> Components, byte[] Model);

/// <summary>
/// A component of the vehicle: the type of its record, the component above it as an index in the list or -1, the number of
/// the part that it moves, its place in the vehicle as left, up, forward and trans, and the number of a seat, 0 for the driver.
/// </summary>
public sealed record VehicleReferenceComponent(string Type, int Parent, int? Number, float[] Place, int? Seat);

/// <summary>Exports a stock vehicle from the mounted game.</summary>
public interface IVehicleReferenceExporter : IEngineInterface
{
    VehicleReference Export(IEngineMounter p_Mounter, VehicleReferenceRequest p_Request);
}
