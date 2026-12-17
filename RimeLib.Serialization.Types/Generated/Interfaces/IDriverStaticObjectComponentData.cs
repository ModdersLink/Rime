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

/// <summary>DriverStaticObjectComponentData, in Venice, Warsaw.</summary>
public interface IDriverStaticObjectComponentData : IDriverComponentData
{
	/// <summary>In Venice, Warsaw.</summary>
	float Acceleration { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool AlignWithGroundNormal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Deceleration { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool TurnWhileStill { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TurningRadius { get; set; }
}
