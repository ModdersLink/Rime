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

/// <summary>HackerOverclockTunables, in Havana.</summary>
public interface IHackerOverclockTunables : IHackerTunablesDuration
{
	/// <summary>In Havana.</summary>
	float OverclockMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	int OverclockPenaltyCountMax { get; set; }
	/// <summary>In Havana.</summary>
	int OverclockPenaltyCountMin { get; set; }
	/// <summary>In Havana.</summary>
	float OverclockPenaltyTime { get; set; }
}
