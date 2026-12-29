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
	/// MatchmakingPeer2PeerMode, declared in Contact, DAI, Kingston, MOHW, Tunguska, Venice.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum MatchmakingPeer2PeerMode
	{
		/// <remarks>MOHW: 0.</remarks>
		MatchmakingPeer2PeerMode_FullMesh,

		/// <remarks>MOHW: 1.</remarks>
		MatchmakingPeer2PeerMode_PartialMesh,

		/// <remarks>MOHW: 2.</remarks>
		MatchmakingPeer2PeerMode_DirtyCastFailover
	}
}
