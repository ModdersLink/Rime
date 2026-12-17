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

/// <summary>HeistCounterEntityData, in Havana.</summary>
public interface IHeistCounterEntityData : ICarriableCounterEntityData
{
	/// <summary>In Havana.</summary>
	int InitialRobberTicketCount { get; set; }
	/// <summary>In Havana.</summary>
	int PercentDistanceLayer1 { get; set; }
	/// <summary>In Havana.</summary>
	int PercentDistanceLayer2 { get; set; }
	/// <summary>In Havana.</summary>
	int PercentDistanceLayer3 { get; set; }
	/// <summary>In Havana.</summary>
	TeamId RobberTeamId { get; set; }
	/// <summary>In Havana.</summary>
	float RoundTime { get; set; }
	/// <summary>In Havana.</summary>
	string SecondaryBreakInHintIconName { get; set; }
	/// <summary>In Havana.</summary>
	float SecondaryBreakInHintIconRadius { get; set; }
	/// <summary>In Havana.</summary>
	float SuddenDeathTime { get; set; }
	/// <summary>In Havana.</summary>
	int TicketsToAddOnEvent { get; set; }
	/// <summary>In Havana.</summary>
	bool UnspawnAfterReturn { get; set; }
}
