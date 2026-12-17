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

/// <summary>MatchmakingTeamCompositionRule, in Havana.</summary>
public interface IMatchmakingTeamCompositionRule : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	string MinFitThreshold { get; set; }
	/// <summary>In Havana.</summary>
	string RuleName { get; set; }
}
