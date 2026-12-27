using System.Collections.Generic;
using System.IO;
using System.Numerics;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Animation.Authoring;

/// <summary>
/// A new motion of a soldier who sits in a vehicle. <see cref="WeaponMotion.Controller"/> of the motion is the name of a clip
/// controller that a pose number of the game plays, such as LittleBird_Pilot. <see cref="Place"/> is the place of the seat,
/// from the same origin as in <see cref="StockSeatPose"/>, or for a motion of the first person the place of the camera of the
/// seat. A seat in which the soldier holds his own weapon has it in its own record, and here it is zero.
/// </summary>
public sealed record SeatPose(WeaponMotion Motion, Vector3 Place);

/// <summary>
/// A pose that the game has for a soldier in a seat, by the name of its clip controller. <see cref="View"/> is firstPerson,
/// thirdPerson or ownWeapon, for the lower body of a soldier who holds his own weapon there. <see cref="Place"/> is the place
/// of the soldier from what carries him: the vehicle, the gun mount that turns him, or the seat when he
/// holds his own weapon.
/// </summary>
public sealed record StockSeatPose(string Name, string View, float[] Place, Dictionary<string, StockSeatJoint> Joints);

/// <summary>What a pose gives to a joint: a quaternion xyzw and a place, relative to the parent joint, or null for the rest pose.</summary>
public sealed record StockSeatJoint(float[]? Turn, float[]? Place);

/// <summary>Reads and builds the poses of soldiers in seats.</summary>
public interface ISeatPoseBuilder : IEngineInterface
{
    /// <summary>
    /// Builds banks with the clips that the controllers ask for. The game loads such a clip with a vehicle that uses it, and
    /// keeps the controller. So a motion plays on every level where no loaded vehicle uses the same controller. The controller
    /// has the length: a motion repeats until it fills it, and a controller of a still pose plays only the first frame. Throws
    /// an <see cref="InvalidDataException"/> when a motion cannot be used.
    /// </summary>
    IReadOnlyList<byte[]> Build(IEngineMounter p_Mounter, IReadOnlyList<IReadOnlyList<SeatPose>> p_Banks);

    /// <summary>The poses of the vehicles in the mounted bundles. One with a motion has the pose in the middle of it, which for a driver is the one that steers straight ahead.</summary>
    IReadOnlyList<StockSeatPose> Read(IEngineMounter p_Mounter);
}
