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
	/// MatchmakingSessionMode, declared in Contact, DAI, Genesis, Havana, Kingston, MOHW, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum MatchmakingSessionMode
	{
		/// <remarks>MOHW: 0.</remarks>
		MatchmakingSessionMode_FindDedicatedServer,

		/// <remarks>MOHW: 1.</remarks>
		MatchmakingSessionMode_ResetDedicatedServer,

		/// <remarks>MOHW: 2.</remarks>
		MatchmakingSessionMode_FindPeerGame,

		/// <remarks>MOHW: 3.</remarks>
		MatchmakingSessionMode_CreatePeerGame,

		/// <remarks>MOHW: 4.</remarks>
		MatchmakingSessionMode_Invalid
	}
}
