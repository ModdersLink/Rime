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

/// <summary>ClimbLadderComponentData, in Havana, Venice, Warsaw.</summary>
public interface IClimbLadderComponentData : IComponentData
{
	IClimbLadderBinding Binding { get; set; }
	int ClimbPhase { get; set; }
	float ConnectJointDisplacement { get; set; }
	int ConnectPhase { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FreeLook { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAimingConstraintsData FreeLookAimingConstraints { get; set; }
}
