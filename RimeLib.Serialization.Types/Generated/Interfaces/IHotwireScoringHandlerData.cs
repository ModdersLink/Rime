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

/// <summary>HotwireScoringHandlerData, in Havana.</summary>
public interface IHotwireScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana.</summary>
	float HotwireTimeout { get; set; }
	/// <summary>In Havana.</summary>
	float MaxValue { get; set; }
	/// <summary>In Havana.</summary>
	float PercentTicketsRemaining { get; set; }
	/// <summary>In Havana.</summary>
	float ScoreTime { get; set; }
	/// <summary>In Havana.</summary>
	float TakedownAssistTimeout { get; set; }
}
