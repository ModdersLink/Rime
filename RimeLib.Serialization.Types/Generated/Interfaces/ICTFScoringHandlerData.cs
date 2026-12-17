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

/// <summary>CTFScoringHandlerData, in Havana, Venice, Warsaw.</summary>
public interface ICTFScoringHandlerData : IScoringHandlerData
{
	float CaptureAssistRadius { get; set; }
	float EnemySuppressionTimeout { get; set; }
	float EnemyThreatRadius { get; set; }
	int MaxTeams { get; set; }
	float PickUpAssistRadius { get; set; }
}
