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

/// <summary>VehicleBouncePhysicsComponentData, in Havana.</summary>
public interface IVehicleBouncePhysicsComponentData : IVehiclePhysicsComponentData
{
	/// <summary>In Havana.</summary>
	float ActivationVelocity { get; set; }
	/// <summary>In Havana.</summary>
	float CollisionDamageDealtModifier { get; set; }
	/// <summary>In Havana.</summary>
	float CollisionDamageModifer { get; set; }
	/// <summary>In Havana.</summary>
	float CounterImpulseStrength { get; set; }
	/// <summary>In Havana.</summary>
	float MaxFacingAngle { get; set; }
	/// <summary>In Havana.</summary>
	float MaxReflectionVecUp { get; set; }
	/// <summary>In Havana.</summary>
	float MaxVehicleFacingAngle { get; set; }
}
