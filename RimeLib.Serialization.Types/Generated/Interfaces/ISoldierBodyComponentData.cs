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

/// <summary>SoldierBodyComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierBodyComponentData : IComponentData
{
	/// <summary>In Havana.</summary>
	float ClimbSpeedMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableParachute { get; set; }
	bool OverrideGravity { get; set; }
	float OverrideGravityValue { get; set; }
	bool OverrideVelocity { get; set; }
	float OverrideVelocityY { get; set; }
	float SprintMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	bool UseScubaControls { get; set; }
}
