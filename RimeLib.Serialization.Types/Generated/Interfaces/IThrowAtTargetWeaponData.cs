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

/// <summary>ThrowAtTargetWeaponData, in Warsaw.</summary>
public interface IThrowAtTargetWeaponData : IWeaponData
{
	/// <summary>In Warsaw.</summary>
	bool ClampMaximumVelocity { get; set; }
	/// <summary>In Warsaw.</summary>
	float DefaultPowerModifier { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxAimAdjustmentAngle { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxQueryAngle { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxTravelTime { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinTravelTime { get; set; }
	/// <summary>In Warsaw.</summary>
	float ThrowToSoldierDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeightCurrentAngle { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeightCurrentDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeightTargetAngle { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeightTargetDistance { get; set; }
}
