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

/// <summary>AILocoStrafeSettings, in Havana.</summary>
public interface IAILocoStrafeSettings : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float EnableStrafeDistanceToDestination { get; set; }
	/// <summary>In Havana.</summary>
	float EnableStrafeDistanceToDestinationDuringCharge { get; set; }
	/// <summary>In Havana.</summary>
	float EnableStrafeDistanceToTarget { get; set; }
}
