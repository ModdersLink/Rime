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

/// <summary>TabletCommanderNetworkSoldierState, in Warsaw.</summary>
public interface ITabletCommanderNetworkSoldierState : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint InVehicleId { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsFiring { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsHighValueTarget { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsOnKillStreak { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsSquadLeader { get; set; }
	/// <summary>In Warsaw.</summary>
	ITabletCommanderNetworkState NetworkState { get; set; }
	/// <summary>In Warsaw.</summary>
	byte SoldierKit { get; set; }
}
