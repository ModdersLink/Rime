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

/// <summary>HitScoringHandlerData, in Havana.</summary>
public interface IHitScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana.</summary>
	float EnemyThreatRadius { get; set; }
	/// <summary>In Havana.</summary>
	int SurvivingTeammatesRequired { get; set; }
}
