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

/// <summary>MatchmakingTeamMinSizeRule, in Havana.</summary>
public interface IMatchmakingTeamMinSizeRule : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	string RangeOffsetListName { get; set; }
	/// <summary>In Havana.</summary>
	uint TeamMinSize { get; set; }
}
