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

/// <summary>NetworkVoteDetails, in Venice.</summary>
public interface INetworkVoteDetails : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	uint Issuer { get; set; }
	/// <summary>In Venice.</summary>
	bool Personal { get; set; }
	/// <summary>In Venice.</summary>
	sbyte VoteId { get; set; }
}
