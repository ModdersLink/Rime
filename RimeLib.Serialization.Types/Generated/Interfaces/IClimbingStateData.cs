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

/// <summary>ClimbingStateData, in Havana, Venice, Warsaw.</summary>
public interface IClimbingStateData : ICharacterStateData
{
	float AttractionVelocity { get; set; }
	float ClimbHeightOffset { get; set; }
	float ClimbOffHorizontalDistance { get; set; }
	float ClimbOffHorizontalTime { get; set; }
	float ClimbOffVerticalDistance { get; set; }
	/// <summary>In Havana.</summary>
	float ClimbOffVerticalDistanceGrapple { get; set; }
	float ClimbOffVerticalTime { get; set; }
	float DownAngleLimit { get; set; }
	float DropOffAngle { get; set; }
	float LateralInputScale { get; set; }
	float PushAwayVelocity { get; set; }
}
