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
	/// PeerCreateGameParameters, declared in Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, MOHW, PVZGW1, PVZGW2, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, MOHW, PVZGW1, PVZGW2, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw.<br/>
	/// </remarks>
	public interface IPeerCreateGameParameters
	{
		/// <summary>
		/// The type of PeerCreateGameParameters.Base, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGameParametersData?: 'GameParametersData' from Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Roboto, Talladega, Tunguska, Walrus, Warsaw.<br/>
		/// IMatchmakingCreateGameParameters: 'MatchmakingCreateGameParameters' from DAI, MOHW, Venice.<br/>
		/// </remarks>
		public union BaseUnion(IGameParametersData?, IMatchmakingCreateGameParameters);

		/// <remarks>
		/// Base: 'GameParametersData' in Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Roboto, Talladega, Tunguska, Walrus, Warsaw, 'MatchmakingCreateGameParameters' in DAI, MOHW, Venice.<br/>
		/// Flags: none in Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, MOHW, PVZGW1, PVZGW2, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw.<br/>
		/// Default: { GameTopology: 0, PeerMode: 0, VoipTopology: 0, SettingsByVisibility: null, Attributes: null, QueueCapacity: 0 } in DAI, { GameTopology: 0, PeerMode: 0, VoipTopology: 0, Settings: { OpenToBrowsing: false, OpenToInvites: false, OpenToMatchmaking: false, OpenToJoinByPlayer: false, HostMigratable: false, Ranked: false, AdminOnlyInvites: false, EnforceSingleGroupJoin: false, JoinInProgressSupported: false, AdminInvitesOnlyIgnoreEntryChecks: false, EnablePersistedGameId: false, AllowSameTeamId: false }, Attributes: null, QueueCapacity: 0 } in Venice.<br/>
		/// </remarks>
		BaseUnion Base
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerCapacity: 'UInt32' in Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, MOHW, PVZGW1, PVZGW2, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Excalibur, Genesis, Havana, Incom, MOHW, PVZGW1, PVZGW2, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Havana, Incom, PVZGW1, PVZGW2, Roboto, Tunguska, Venice, Walrus, Warsaw.<br/>
		/// </remarks>
		uint PlayerCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
