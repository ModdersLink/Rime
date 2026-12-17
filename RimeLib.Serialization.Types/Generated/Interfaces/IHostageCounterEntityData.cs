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

/// <summary>HostageCounterEntityData, in Havana.</summary>
public interface IHostageCounterEntityData : ICarriableCounterEntityData
{
	/// <summary>In Havana.</summary>
	bool CarryToRescue { get; set; }
	/// <summary>In Havana.</summary>
	TeamId CriminalsTeamId { get; set; }
	/// <summary>In Havana.</summary>
	int DistanceLayer1 { get; set; }
	/// <summary>In Havana.</summary>
	int DistanceLayer2 { get; set; }
	/// <summary>In Havana.</summary>
	int DistanceLayer3 { get; set; }
	/// <summary>In Havana.</summary>
	int DistractionRoomsUsed { get; set; }
	/// <summary>In Havana.</summary>
	int HostageRoomsUsed { get; set; }
	/// <summary>In Havana.</summary>
	int InitialRescuerTicketCount { get; set; }
	/// <summary>In Havana.</summary>
	TeamId RescuerTeamId { get; set; }
	/// <summary>In Havana.</summary>
	float RoundTime { get; set; }
	/// <summary>In Havana.</summary>
	int RoundsToWin { get; set; }
	/// <summary>In Havana.</summary>
	bool SingleElim { get; set; }
	/// <summary>In Havana.</summary>
	float StatusUpdateTime { get; set; }
	/// <summary>In Havana.</summary>
	float SuddenDeathTime { get; set; }
	/// <summary>In Havana.</summary>
	int VictimsSpawned { get; set; }
}
