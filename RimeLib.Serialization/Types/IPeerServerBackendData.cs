///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// PeerServerBackendData, declared in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw.<br/>
	/// Default of PresenceBackendData.BackendType: -558022253 in Dingo, Excalibur, Glacier, Incom, Kingston, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IPeerServerBackendData :
		IServerBackendData,
		IPresenceBackendData
	{
		/// <remarks>
		/// CreateParameters: 'PeerCreateGameParameters' in Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, MOHW, PVZGW1, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw.<br/>
		/// Flags: none in Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, MOHW, PVZGW1, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw.<br/>
		/// Default: { Base: null, PlayerCapacity: 0 } in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, Roboto, Talladega, Tunguska, Walrus, Warsaw, { Base: { GameTopology: 0, PeerMode: 0, VoipTopology: 0, SettingsByVisibility: null, Attributes: null, QueueCapacity: 0 }, PlayerCapacity: 0 } in DAI, { Base: { GameTopology: 0, PeerMode: 0, VoipTopology: 0, Settings: { OpenToBrowsing: false, OpenToInvites: false, OpenToMatchmaking: false, OpenToJoinByPlayer: false, HostMigratable: false, Ranked: false, AdminOnlyInvites: false, EnforceSingleGroupJoin: false, JoinInProgressSupported: false, AdminInvitesOnlyIgnoreEntryChecks: false, EnablePersistedGameId: false, AllowSameTeamId: false }, Attributes: null, QueueCapacity: 0 }, PlayerCapacity: 0 } in Venice.<br/>
		/// </remarks>
		IPeerCreateGameParameters CreateParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mappings: 'ServerBackendAttributeMapping[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		new IList<IServerBackendAttributeMapping> Mappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
