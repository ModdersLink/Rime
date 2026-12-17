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

/// <summary>MatchmakingFreePlayerSlotsRule, in Havana, Warsaw.</summary>
public interface IMatchmakingFreePlayerSlotsRule : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxFreePlayerSlots { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MinFreePlayerSlots { get; set; }
}
