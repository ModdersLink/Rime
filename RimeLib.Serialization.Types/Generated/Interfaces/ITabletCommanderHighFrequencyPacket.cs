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

/// <summary>TabletCommanderHighFrequencyPacket, in Warsaw.</summary>
public interface ITabletCommanderHighFrequencyPacket : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderHighFrequencyFriendlySquad> FriendlySquadList { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderNetworkState> FriendlyTomahawkList { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderNetworkVehicleState> FriendlyVehicleList { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderNetworkBombState> ObliterationBomb { get; set; }
	/// <summary>In Warsaw.</summary>
	ITabletCommanderPacketBase PacketBase { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderNetworkSoldierState> SpottedEnemySoldierList { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderNetworkState> SpottedEnemyTomahawkList { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderNetworkVehicleState> SpottedEnemyVehicleList { get; set; }
}
