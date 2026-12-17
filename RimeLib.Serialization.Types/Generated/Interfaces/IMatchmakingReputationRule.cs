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

/// <summary>MatchmakingReputationRule, in Havana.</summary>
public interface IMatchmakingReputationRule : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	MatchmakingReputationRequirement Reputation { get; set; }
}
