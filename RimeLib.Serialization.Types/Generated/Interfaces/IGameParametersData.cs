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

/// <summary>GameParametersData, in Havana, Warsaw.</summary>
public interface IGameParametersData : IAsset
{
	/// <summary>In Havana.</summary>
	bool AllowAnyReputation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IGameAttributeData> Attributes { get; set; }
	/// <summary>In Havana.</summary>
	bool DisconnectReservation { get; set; }
	/// <summary>In Havana.</summary>
	bool DynamicReputationRequirement { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GameNetworkTopology GameTopology { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	PersistenceGameType GameType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool JoinInProgressSupported { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxSpectators { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint Mod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OpenToBrowsing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OpenToInvites { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OpenToJoinByPlayer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OpenToMatchmaking { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GamePeer2PeerMode PeerMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint QueueCapacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Ranked { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IGameRoleInformation> RoleConfiguration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ServerName { get; set; }
	/// <summary>In Havana.</summary>
	int Teams { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GameNetworkTopology VoipTopology { get; set; }
}
