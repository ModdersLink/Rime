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

/// <summary>SoldierSteeringComponentData, in Havana, Warsaw.</summary>
public interface ISoldierSteeringComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float Acceleration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AimMinPrecisionTolerance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Deceleration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxForwardDir { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxStrafeDir { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MoveAngularAcceleration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MoveAngularSpeedFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PitchSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StandingStillCutoffSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TurnAngularAcceleration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TurningSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WantedSpeed { get; set; }
}
