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

/// <summary>SoldierHealthComponentData, in Havana, Warsaw.</summary>
public interface ISoldierHealthComponentData : ICharacterHealthComponentData, IControllableHealthComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float UnderWaterBreathRegenerationTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnderWaterClearSpottingTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IDamageEntryData> UnderWaterDamageTable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnderWaterHoldBreathTime { get; set; }
}
