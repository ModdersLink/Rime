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

/// <summary>SuppressionScoringHandlerData, in Havana, Venice, Warsaw.</summary>
public interface ISuppressionScoringHandlerData : IScoringHandlerData
{
	float SuppressionAmountLimit { get; set; }
	float TimeSinceSuppressionLimit { get; set; }
}
