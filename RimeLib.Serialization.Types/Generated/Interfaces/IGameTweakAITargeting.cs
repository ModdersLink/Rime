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

/// <summary>GameTweakAITargeting, in Havana, Warsaw.</summary>
public interface IGameTweakAITargeting : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IAccuracyPenaltySettings AccuracyPenaltySettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ITinyPiecewiseLinearCurve FiringDelayAfterAquiringTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ITinyPiecewiseLinearCurve FiringDelayAfterReaquiringTarget { get; set; }
	/// <summary>In Havana.</summary>
	float InitialAlertedMaxTimeDelayToAllowFire { get; set; }
	/// <summary>In Havana.</summary>
	float InitialAlertedMinTimeDelayToAllowFire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float IntervalBetweenAdditionalEnemiesTargetingPlayer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReaquireTargetDistanceThreshold { get; set; }
	/// <summary>In Havana.</summary>
	float TimeDelayFromTargetSpottedToAllowFire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ITinyPiecewiseLinearCurve TimeUntilDamageFromStartOfFirstBurst { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ITinyPiecewiseLinearCurve TimeUntilDamageTimeIsFullyRestored { get; set; }
}
