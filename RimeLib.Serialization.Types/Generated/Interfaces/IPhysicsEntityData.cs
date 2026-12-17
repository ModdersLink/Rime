///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>PhysicsEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPhysicsEntityData : IEntityData
{
	float AngularVelocityDamping { get; set; }
	CtrRef<IHavokAsset> Asset { get; set; }
	RefArray<IPhysicsConstraintData> Constraints { get; set; }
	/// <summary>In Venice.</summary>
	bool EncapsulatePartsInLists { get; set; }
	CtrRef<IFloatPhysicsData> FloatPhysics { get; set; }
	float Friction { get; set; }
	Vec3 InertiaModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsComposite { get; set; }
	float LinearVelocityDamping { get; set; }
	float Mass { get; set; }
	bool MovableParts { get; set; }
	CtrRef<IProximityData> Proximity { get; set; }
	float Restitution { get; set; }
	RefArray<IRigidBodyData> RigidBodies { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IHavokAsset> ScaledAssets { get; set; }
}
