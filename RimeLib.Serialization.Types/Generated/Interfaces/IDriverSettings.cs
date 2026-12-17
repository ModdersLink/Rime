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

/// <summary>DriverSettings, in Havana, Venice, Warsaw.</summary>
public interface IDriverSettings : IAsset
{
	float AccDiffAtMaxThrottleVelocityAccelerating { get; set; }
	float AccDiffAtMaxThrottleVelocityDecelerating { get; set; }
	float AccDiffAtMinThrottleVelocityAccelerating { get; set; }
	float AccDiffAtMinThrottleVelocityDecelerating { get; set; }
	float AngleDiffForFullSlowdown { get; set; }
	float AngleDiffForNoSlowdown { get; set; }
	float D { get; set; }
	float I { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IncludeYDifference { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LookAheadAimTime { get; set; }
	float LookAheadTime { get; set; }
	float MaxAcc { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxAngleDiffToApplySprint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxAngularVelocityToApplySprint { get; set; }
	float MaxBrakeOutput { get; set; }
	float MaxDec { get; set; }
	float MaxError { get; set; }
	float MaxITerm { get; set; }
	float MaxPTerm { get; set; }
	float MaxSumError { get; set; }
	float MaxThrottleVelocityAccelerating { get; set; }
	float MaxThrottleVelocityDecelerating { get; set; }
	float MaxYawToApplySprint { get; set; }
	float MinAcc { get; set; }
	float MinDec { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinLookAheadDist { get; set; }
	float MinRadius { get; set; }
	float MinThrottleVelocityAccelerating { get; set; }
	float MinThrottleVelocityDecelerating { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinVelocityToApplySprint { get; set; }
	float P { get; set; }
	float RadiusGrowthSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IRegulatedSteering> RegulatedSteering { get; set; }
	bool SquareBrakeOutput { get; set; }
	float SteeringSensitivity { get; set; }
	float StoppingDeceleration { get; set; }
	bool UsePIDRegulator { get; set; }
	bool UseSquareAccDiffCurveAcc { get; set; }
	bool UseSquareAccDiffCurveDec { get; set; }
	bool UseSquareVelDiffCurveAcc { get; set; }
	bool UseSquareVelDiffCurveDec { get; set; }
	float VelDiffAtMaxAcc { get; set; }
	float VelDiffAtMaxDec { get; set; }
	float VelDiffAtMinAcc { get; set; }
	float VelDiffAtMinDec { get; set; }
	float VelocityAtFullSlowdown { get; set; }
}
