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

/// <summary>MatchmakingTotalPlayerSlotsRule, in Havana.</summary>
public interface IMatchmakingTotalPlayerSlotsRule : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	uint DesiredPlayerSlots { get; set; }
	/// <summary>In Havana.</summary>
	uint MaxPlayerSlots { get; set; }
	/// <summary>In Havana.</summary>
	uint MinPlayerSlots { get; set; }
	/// <summary>In Havana.</summary>
	string RangeOffsetListName { get; set; }
}
