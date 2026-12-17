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

/// <summary>HostageScoringHandlerData, in Havana.</summary>
public interface IHostageScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana.</summary>
	float EnemySuppressionTimeout { get; set; }
	/// <summary>In Havana.</summary>
	float EnemyThreatRadius { get; set; }
	/// <summary>In Havana.</summary>
	float PickUpAssistRadius { get; set; }
	/// <summary>In Havana.</summary>
	float RescueAssistRadius { get; set; }
	/// <summary>In Havana.</summary>
	int SurvivingTeammatesRequired { get; set; }
}
