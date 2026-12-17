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

/// <summary>SquadTargettingData, in Havana, Warsaw.</summary>
public interface ISquadTargettingData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float ForcedAITargetRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> TargetImportanceThresholds { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TargetLostTimer { get; set; }
	/// <summary>In Havana.</summary>
	float TargetRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VisibleTargetLimit { get; set; }
}
