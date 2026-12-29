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
	/// CoopGameSettings, declared in Contact, DAI, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, DAI, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface ICoopGameSettings
	{
		/// <remarks>
		/// CoopGameVisibility: 'CoopGameVisibilityLevel' in Contact, DAI, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Kingston, Tunguska.<br/>
		/// Default: 2 in Contact, Kingston, Tunguska, 3 in DAI.<br/>
		/// </remarks>
		CoopGameVisibilityLevel CoopGameVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings: 'MatchmakingGameSettings' in Contact, DAI, Kingston, Tunguska.<br/>
		/// Flags: Blittable in Contact, DAI, Kingston, Tunguska.<br/>
		/// Default: { OpenToBrowsing: false, OpenToInvites: false, OpenToMatchmaking: false, OpenToJoinByPlayer: false, HostMigratable: false, Ranked: false, AdminOnlyInvites: false, EnforceSingleGroupJoin: false, JoinInProgressSupported: false, AdminInvitesOnlyIgnoreEntryChecks: false, EnablePersistedGameId: false, AllowSameTeamId: false, DisconnectReservation: false, DynamicReputationRequirement: false } in Contact, DAI, Tunguska, { OpenToBrowsing: false, DynamicReputationRequirement: false, OpenToInvites: false, Ranked: false, EnforceSingleGroupJoin: false, AdminOnlyInvites: false, DisconnectReservation: false, AllowSameTeamId: false, OpenToJoinByPlayer: false, EnablePersistedGameId: false, AdminInvitesOnlyIgnoreEntryChecks: false, OpenToMatchmaking: false, HostMigratable: false, JoinInProgressSupported: false } in Kingston.<br/>
		/// </remarks>
		IMatchmakingGameSettings Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
