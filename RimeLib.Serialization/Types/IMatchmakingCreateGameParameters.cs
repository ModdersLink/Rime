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
	/// MatchmakingCreateGameParameters, declared in Contact, DAI, Kingston, MOHW, Tunguska, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, Kingston, MOHW, Tunguska, Venice.<br/>
	/// </remarks>
	public interface IMatchmakingCreateGameParameters
	{
		/// <remarks>
		/// GameTopology: 'MatchmakingNetworkTopology' in Contact, DAI, Kingston, MOHW, Tunguska, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Kingston, Tunguska, none in MOHW, Venice.<br/>
		/// Default: 0 in Contact, DAI, Kingston, Tunguska, Venice.<br/>
		/// </remarks>
		MatchmakingNetworkTopology GameTopology
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeerMode: 'MatchmakingPeer2PeerMode' in Contact, DAI, Kingston, MOHW, Tunguska, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Kingston, Tunguska, none in MOHW, Venice.<br/>
		/// Default: 0 in Contact, DAI, Kingston, Tunguska, Venice.<br/>
		/// </remarks>
		MatchmakingPeer2PeerMode PeerMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoipTopology: 'MatchmakingNetworkTopology' in Contact, DAI, Kingston, MOHW, Tunguska, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Kingston, Tunguska, none in MOHW, Venice.<br/>
		/// Default: 0 in Contact, DAI, Kingston, Tunguska, Venice.<br/>
		/// </remarks>
		MatchmakingNetworkTopology VoipTopology
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettingsByVisibility: 'CoopGameSettings[]' in Contact, DAI, Kingston, Tunguska.<br/>
		/// Flags: none in Contact, DAI, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<ICoopGameSettings> SettingsByVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attributes: 'MatchmakingGameAttribute[]' in Contact, DAI, Kingston, MOHW, Tunguska, Venice.<br/>
		/// Flags: none in Contact, DAI, Kingston, MOHW, Tunguska, Venice.<br/>
		/// </remarks>
		IList<IMatchmakingGameAttribute> Attributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueueCapacity: 'UInt32' in Contact, DAI, Kingston, MOHW, Tunguska, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Kingston, MOHW, Tunguska, Venice.<br/>
		/// Default: 0 in Contact, DAI, Kingston, Tunguska, Venice.<br/>
		/// </remarks>
		uint QueueCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings: 'MatchmakingGameSettings' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: { OpenToBrowsing: false, OpenToInvites: false, OpenToMatchmaking: false, OpenToJoinByPlayer: false, HostMigratable: false, Ranked: false, AdminOnlyInvites: false, EnforceSingleGroupJoin: false, JoinInProgressSupported: false, AdminInvitesOnlyIgnoreEntryChecks: false, EnablePersistedGameId: false, AllowSameTeamId: false } in Venice.<br/>
		/// </remarks>
		IMatchmakingGameSettings Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
