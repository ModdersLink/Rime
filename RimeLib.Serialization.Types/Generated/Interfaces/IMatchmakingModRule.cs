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

/// <summary>MatchmakingModRule, in Havana, Warsaw.</summary>
public interface IMatchmakingModRule : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string MinFitThresholdListName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IMatchmakingMod> Mods { get; set; }
}
