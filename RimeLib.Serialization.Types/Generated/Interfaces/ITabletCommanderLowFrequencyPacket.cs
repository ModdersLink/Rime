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

/// <summary>TabletCommanderLowFrequencyPacket, in Warsaw.</summary>
public interface ITabletCommanderLowFrequencyPacket : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte CurrentCratesCount { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderNetworkSoldierState> FriendlyDeadSoldierList { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderMapMarker> MapMarkerList { get; set; }
	/// <summary>In Warsaw.</summary>
	ITabletCommanderMutinyState MutinyState { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderObjective> ObjectiveList { get; set; }
	/// <summary>In Warsaw.</summary>
	int ObliterationTargetsArmedBitmask { get; set; }
	/// <summary>In Warsaw.</summary>
	int ObliterationTargetsDestroyedBitmask { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderOrder> OrderList { get; set; }
	/// <summary>In Warsaw.</summary>
	ITabletCommanderPacketBase PacketBase { get; set; }
	/// <summary>In Warsaw.</summary>
	uint PreRoundPlayerReadyCount { get; set; }
	/// <summary>In Warsaw.</summary>
	uint PreRoundRestartTime { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RoundTimeSeconds { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SquadPoints { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderSquadRequest> SquadRequestList { get; set; }
	/// <summary>In Warsaw.</summary>
	ITabletCommanderTickets Tickets { get; set; }
}
