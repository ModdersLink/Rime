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

/// <summary>MatchmakingCreateGameParameters, in Venice.</summary>
public interface IMatchmakingCreateGameParameters : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	List<IMatchmakingGameAttribute> Attributes { get; set; }
	/// <summary>In Venice.</summary>
	MatchmakingNetworkTopology GameTopology { get; set; }
	/// <summary>In Venice.</summary>
	MatchmakingPeer2PeerMode PeerMode { get; set; }
	/// <summary>In Venice.</summary>
	uint QueueCapacity { get; set; }
	/// <summary>In Venice.</summary>
	IMatchmakingGameSettings Settings { get; set; }
	/// <summary>In Venice.</summary>
	MatchmakingNetworkTopology VoipTopology { get; set; }
}
