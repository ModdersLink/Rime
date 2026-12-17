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

/// <summary>HavanaMPScoringHandlerData, in Havana.</summary>
public interface IHavanaMPScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana.</summary>
	float JumpBonusThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float MaxJumpBonus { get; set; }
	/// <summary>In Havana.</summary>
	float PercentTicketsRemaining { get; set; }
}
