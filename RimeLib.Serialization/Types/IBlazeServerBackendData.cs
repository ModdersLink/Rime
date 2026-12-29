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
	/// BlazeServerBackendData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of PresenceBackendData.BackendType: -1208664095 in Beyond, Dingo, Excalibur, Glacier, Incom, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IBlazeServerBackendData :
		IPresenceBackendData,
		IServerBackendData
	{
		/// <remarks>
		/// ConfigUrl: 'OnlineEnvironmentConsoleUrl' in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { Urls: null } in Beyond, Contact, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IOnlineEnvironmentConsoleUrl ConfigUrl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateGameTemplateName: 'CString' in Casablanca, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: "" in Casablanca, "resettable" in Walrus.<br/>
		/// </remarks>
		string CreateGameTemplateName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateParameters: 'BlazeCreateGameParameters' in Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: none in Contact, DAI, Genesis, Havana, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { Base: null } in Contact, Genesis, Havana, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, { Base: { GameTopology: 0, PeerMode: 0, VoipTopology: 0, SettingsByVisibility: null, Attributes: null, QueueCapacity: 0 } } in DAI, { Base: { GameTopology: 0, PeerMode: 0, VoipTopology: 0, Settings: { OpenToBrowsing: false, OpenToInvites: false, OpenToMatchmaking: false, OpenToJoinByPlayer: false, HostMigratable: false, Ranked: false, AdminOnlyInvites: false, EnforceSingleGroupJoin: false, JoinInProgressSupported: false, AdminInvitesOnlyIgnoreEntryChecks: false, EnablePersistedGameId: false, AllowSameTeamId: false }, Attributes: null, QueueCapacity: 0 } } in Venice.<br/>
		/// </remarks>
		IBlazeCreateGameParameters CreateParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
