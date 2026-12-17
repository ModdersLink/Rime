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

/// <summary>MatchmakingRuleString, in Havana, Venice, Warsaw.</summary>
public interface IMatchmakingRuleString : IEbxSerializable
{
	List<string> Licenses { get; set; }
	MatchmakingPlatform Platform { get; set; }
	bool UseOnlyIfEmpty { get; set; }
	string Value { get; set; }
}
