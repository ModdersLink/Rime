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

/// <summary>CombatConstantData, in Venice.</summary>
public interface ICombatConstantData : IAsset
{
	/// <summary>In Venice.</summary>
	float AllowCrouchFiringWaterLevel { get; set; }
	/// <summary>In Venice.</summary>
	float AvoidC4Time { get; set; }
	/// <summary>In Venice.</summary>
	float ChangePoseStopDelay { get; set; }
	/// <summary>In Venice.</summary>
	float CloseRangeAccuracyDistance { get; set; }
	/// <summary>In Venice.</summary>
	float ExplosionInterestRange { get; set; }
	/// <summary>In Venice.</summary>
	float ExplosiveBlastMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	float ExplosiveObjectSearchRadius { get; set; }
	/// <summary>In Venice.</summary>
	float FightFromPathRadius { get; set; }
	/// <summary>In Venice.</summary>
	float InvestigateAroundTargetRadius { get; set; }
	/// <summary>In Venice.</summary>
	float InvestigateCoverSearchWidth { get; set; }
	/// <summary>In Venice.</summary>
	float InvestigateFreeLookRadius { get; set; }
	/// <summary>In Venice.</summary>
	float InvestigatePauseTimeMax { get; set; }
	/// <summary>In Venice.</summary>
	float InvestigatePauseTimeMin { get; set; }
	/// <summary>In Venice.</summary>
	float MaxSuppressDistance { get; set; }
	/// <summary>In Venice.</summary>
	float MaxSuppressorsRatio { get; set; }
	/// <summary>In Venice.</summary>
	float MeleeCooldown { get; set; }
	/// <summary>In Venice.</summary>
	float PoseChangeLockoutTime { get; set; }
	/// <summary>In Venice.</summary>
	float PoseTransitionFireDelay { get; set; }
	/// <summary>In Venice.</summary>
	float PrecisionTimeout { get; set; }
	/// <summary>In Venice.</summary>
	float SmokeLifeTime { get; set; }
	/// <summary>In Venice.</summary>
	float SmokeRadius { get; set; }
	/// <summary>In Venice.</summary>
	float StandStillMinTime { get; set; }
	/// <summary>In Venice.</summary>
	float StationaryBailDistance { get; set; }
	/// <summary>In Venice.</summary>
	float SuppressMinLOFDistance { get; set; }
	/// <summary>In Venice.</summary>
	float SuppressMinLOFOffsetDistance { get; set; }
	/// <summary>In Venice.</summary>
	float SuppressOffsetXz { get; set; }
	/// <summary>In Venice.</summary>
	float SuppressOffsetY { get; set; }
}
