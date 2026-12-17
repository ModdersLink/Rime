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

/// <summary>HoldAndReleaseData, in Havana, Venice, Warsaw.</summary>
public interface IHoldAndReleaseData : IEbxSerializable
{
	float Delay { get; set; }
	bool ForceFireWhenKilledHolding { get; set; }
	float KilledHoldingPowerModifier { get; set; }
	float MaxHoldTime { get; set; }
	float MaxPowerModifier { get; set; }
	float MinPowerModifier { get; set; }
	float PowerIncreasePerSecond { get; set; }
}
