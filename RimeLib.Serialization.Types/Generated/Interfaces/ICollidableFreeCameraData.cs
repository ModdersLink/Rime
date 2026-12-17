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

/// <summary>CollidableFreeCameraData, in Havana, Warsaw.</summary>
public interface ICollidableFreeCameraData : ICameraData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	float CollisionRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ConstraintDynamicFriction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ConstraintVelocityMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 MaxBounceVelocity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RotateYLimit { get; set; }
}
