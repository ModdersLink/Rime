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

/// <summary>PingScoringHandlerData, in Havana.</summary>
public interface IPingScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana.</summary>
	int MaxObjectsSpottable { get; set; }
	/// <summary>In Havana.</summary>
	float ScoreTimeLimit { get; set; }
}
