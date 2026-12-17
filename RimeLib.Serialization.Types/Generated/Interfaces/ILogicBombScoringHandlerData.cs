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

/// <summary>LogicBombScoringHandlerData, in Havana.</summary>
public interface ILogicBombScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana.</summary>
	int MinScoreOnLogicBombEnding { get; set; }
	/// <summary>In Havana.</summary>
	int ScorePerUniquePlayerInteraction { get; set; }
}
