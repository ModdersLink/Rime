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

/// <summary>MatchmakingGameSettings, in Venice.</summary>
public interface IMatchmakingGameSettings : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	bool AdminInvitesOnlyIgnoreEntryChecks { get; set; }
	/// <summary>In Venice.</summary>
	bool AdminOnlyInvites { get; set; }
	/// <summary>In Venice.</summary>
	bool AllowSameTeamId { get; set; }
	/// <summary>In Venice.</summary>
	bool EnablePersistedGameId { get; set; }
	/// <summary>In Venice.</summary>
	bool EnforceSingleGroupJoin { get; set; }
	/// <summary>In Venice.</summary>
	bool HostMigratable { get; set; }
	/// <summary>In Venice.</summary>
	bool JoinInProgressSupported { get; set; }
	/// <summary>In Venice.</summary>
	bool OpenToBrowsing { get; set; }
	/// <summary>In Venice.</summary>
	bool OpenToInvites { get; set; }
	/// <summary>In Venice.</summary>
	bool OpenToJoinByPlayer { get; set; }
	/// <summary>In Venice.</summary>
	bool OpenToMatchmaking { get; set; }
	/// <summary>In Venice.</summary>
	bool Ranked { get; set; }
}
