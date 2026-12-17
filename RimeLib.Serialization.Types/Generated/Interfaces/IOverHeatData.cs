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

/// <summary>OverHeatData, in Havana, Venice, Warsaw.</summary>
public interface IOverHeatData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	bool DropHeatWhileFiring { get; set; }
	float HeatDropPerSecond { get; set; }
	float HeatPerBullet { get; set; }
	IFireEffectData OverHeatEffect { get; set; }
	float OverHeatPenaltyTime { get; set; }
	float OverHeatThreshold { get; set; }
}
