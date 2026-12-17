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

/// <summary>HeistBagTrackerEntityData, in Havana.</summary>
public interface IHeistBagTrackerEntityData : ICarriableTrackerEntityData
{
	/// <summary>In Havana.</summary>
	float AcceleratingTrackingPlayerRange { get; set; }
	/// <summary>In Havana.</summary>
	TeamId AttackingTeam { get; set; }
	/// <summary>In Havana.</summary>
	float BagProtectorRange { get; set; }
	/// <summary>In Havana.</summary>
	float DefenderCarriedIconBlinkOffTime { get; set; }
	/// <summary>In Havana.</summary>
	float DefenderCarriedIconBlinkOnTime { get; set; }
	/// <summary>In Havana.</summary>
	TeamId DefendingTeam { get; set; }
	/// <summary>In Havana.</summary>
	float InstantHeistReturnRadius { get; set; }
	/// <summary>In Havana.</summary>
	int MaxAcceleratingPlayersInRange { get; set; }
	/// <summary>In Havana.</summary>
	int MaxTrackedPlayersInRange { get; set; }
	/// <summary>In Havana.</summary>
	int PlayersPackingCount { get; set; }
	/// <summary>In Havana.</summary>
	float ProgressMinTime { get; set; }
	/// <summary>In Havana.</summary>
	float ProgressPackingMinTime { get; set; }
	/// <summary>In Havana.</summary>
	float ProgressPackingPlayerSpeedUpPercentage { get; set; }
	/// <summary>In Havana.</summary>
	float ProgressPackingTime1Player { get; set; }
	/// <summary>In Havana.</summary>
	float ProgressPlayerSpeedUpPercentage { get; set; }
	/// <summary>In Havana.</summary>
	float ProgressTime { get; set; }
	/// <summary>In Havana.</summary>
	float ProgressTime1Player { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowAtStart { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowIconOnlyWhenSpotted { get; set; }
	/// <summary>In Havana.</summary>
	float SpottedIconTime { get; set; }
	/// <summary>In Havana.</summary>
	float TrackingPlayerRange { get; set; }
}
