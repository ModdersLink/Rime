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

/// <summary>SoldierRequestHealthInteractionData, in Havana.</summary>
public interface ISoldierRequestHealthInteractionData : ISoldierResupplyRequestInteractionData
{
	/// <summary>In Havana.</summary>
	float DistributeHealingOverTime { get; set; }
	/// <summary>In Havana.</summary>
	float HealthToGive { get; set; }
}
