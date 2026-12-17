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

/// <summary>RigidBodyData, in Havana, Venice, Warsaw.</summary>
public interface IRigidBodyData : IDataContainer
{
	float AngularVelocityDamping { get; set; }
	RigidBodyCollisionLayer CollisionLayer { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IRigidBodyConstraintData> Constraints { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint Flags { get; set; }
	CtrRef<IFloatPhysicsData> FloatPhysics { get; set; }
	float Friction { get; set; }
	Vec3 InertiaModifier { get; set; }
	uint InteractionToolkitCollisionVolumeId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsRootController { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform KeyframeTransform { get; set; }
	float LinearVelocityDamping { get; set; }
	float Mass { get; set; }
	RigidBodyMotionType MotionType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PartIndices { get; set; }
	RigidBodyQualityType QualityType { get; set; }
	float Restitution { get; set; }
	RigidBodyType RigidBodyType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform Transform { get; set; }
}
