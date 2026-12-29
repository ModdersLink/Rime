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
	/// BlazeCreateGameParameters, declared in Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IBlazeCreateGameParameters
	{
		/// <summary>
		/// The type of BlazeCreateGameParameters.Base, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGameParametersData?: 'GameParametersData' from Contact, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// IMatchmakingCreateGameParameters: 'MatchmakingCreateGameParameters' from DAI, MOHW, Venice.<br/>
		/// </remarks>
		public union BaseUnion(IGameParametersData?, IMatchmakingCreateGameParameters);

		/// <remarks>
		/// Base: 'GameParametersData' in Contact, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, 'MatchmakingCreateGameParameters' in DAI, MOHW, Venice.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { GameTopology: 0, PeerMode: 0, VoipTopology: 0, SettingsByVisibility: null, Attributes: null, QueueCapacity: 0 } in DAI, { GameTopology: 0, PeerMode: 0, VoipTopology: 0, Settings: { OpenToBrowsing: false, OpenToInvites: false, OpenToMatchmaking: false, OpenToJoinByPlayer: false, HostMigratable: false, Ranked: false, AdminOnlyInvites: false, EnforceSingleGroupJoin: false, JoinInProgressSupported: false, AdminInvitesOnlyIgnoreEntryChecks: false, EnablePersistedGameId: false, AllowSameTeamId: false }, Attributes: null, QueueCapacity: 0 } in Venice.<br/>
		/// </remarks>
		BaseUnion Base
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
