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

/// <summary>SoldierFootplantEffectComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierFootplantEffectComponentData : IComponentData
{
	float FootVelocityThreshold { get; set; }
	bool FullFootplantingEnabled { get; set; }
	float HeightOverGroundThreshold { get; set; }
	float LodDistance { get; set; }
	/// <summary>In Havana.</summary>
	float OffsetFootPlantLeft { get; set; }
	/// <summary>In Havana.</summary>
	float OffsetFootPlantRight { get; set; }
}
