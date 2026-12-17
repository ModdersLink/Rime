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

/// <summary>BFAIFreezeStateEntityData, in Havana.</summary>
public interface IBFAIFreezeStateEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool AutoActivateOverrides { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeDurationOverride { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSecondaryPullRadiusOverride { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeSuspicionIncreaseRateOverride { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeValidAboveDistanceOverride { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeValidBelowDistanceOverride { get; set; }
	/// <summary>In Havana.</summary>
	float FreezeValidDistanceOverride { get; set; }
}
