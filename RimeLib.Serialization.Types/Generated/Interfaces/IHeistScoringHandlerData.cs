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

/// <summary>HeistScoringHandlerData, in Havana.</summary>
public interface IHeistScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana.</summary>
	float CaptureAssistRadius { get; set; }
	/// <summary>In Havana.</summary>
	float DefenderSecureDropoffRadius { get; set; }
	/// <summary>In Havana.</summary>
	float EnemySuppressionTimeout { get; set; }
	/// <summary>In Havana.</summary>
	float EnemyThreatRadius { get; set; }
	/// <summary>In Havana.</summary>
	int LockdownCount { get; set; }
	/// <summary>In Havana.</summary>
	float PercentTicketsRemaining { get; set; }
	/// <summary>In Havana.</summary>
	float PickUpAssistRadius { get; set; }
}
