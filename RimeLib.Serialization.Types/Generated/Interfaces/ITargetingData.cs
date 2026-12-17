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

/// <summary>TargetingData, in Havana, Warsaw.</summary>
public interface ITargetingData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float AimOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForcePlayerAsTargetAfterAttackedTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForcePlayerAsTargetRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISquadTargettingData SquadTargettingData { get; set; }
}
