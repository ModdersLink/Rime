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
	/// MatchmakingNetworkTopology, declared in Contact, DAI, Kingston, MOHW, Tunguska, Venice.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum MatchmakingNetworkTopology
	{
		/// <remarks>MOHW: 0.</remarks>
		MatchmakingNetworkTopology_Disabled,

		/// <remarks>MOHW: 1.</remarks>
		MatchmakingNetworkTopology_Peer2Peer,

		/// <remarks>MOHW: 2.</remarks>
		MatchmakingNetworkTopology_PeerHosted,

		/// <remarks>MOHW: 3.</remarks>
		MatchmakingNetworkTopology_DedicatedServer
	}
}
