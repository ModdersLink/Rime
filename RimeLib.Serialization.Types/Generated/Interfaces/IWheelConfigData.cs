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

/// <summary>WheelConfigData, in Havana, Venice, Warsaw.</summary>
public interface IWheelConfigData : IDataContainer
{
	int AckermanDeviceType { get; set; }
	bool AdjustWheelRotation { get; set; }
	/// <summary>In Havana.</summary>
	List<IFrictionScaleAtVelocityWithInput> AdvancedSteeringSensitivity { get; set; }
	float AlignMomScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowGripSlipTransition { get; set; }
	/// <summary>In Venice.</summary>
	bool AlwaysGrip { get; set; }
	float AngularVelocityMinSlipCondition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoHandBrakeIfNoThrottleAndSteer { get; set; }
	float BrakeFactor { get; set; }
	float BrakeForce { get; set; }
	/// <summary>In Venice.</summary>
	float CollisionYawDampening { get; set; }
	/// <summary>In Venice.</summary>
	float CollisionYawDampeningDuration { get; set; }
	/// <summary>In Venice.</summary>
	float ConstantSpringForceFrictionScale { get; set; }
	float DiffGearRatio { get; set; }
	int DrivingType { get; set; }
	float EngineBrakeMaxFactor { get; set; }
	float EngineBrakeMinFactor { get; set; }
	float EngineBrakeVelocityFactor { get; set; }
	int EngineIndex { get; set; }
	int FrictionMethod { get; set; }
	float FrictionMomentMaxFactor { get; set; }
	float FrictionMomentMultiplier { get; set; }
	float FrictionMomentVelocityMax { get; set; }
	float FrictionMomentVelocityMin { get; set; }
	float FxTorqueRadiusMultiplier { get; set; }
	float HandBrakeFactor { get; set; }
	float HandBrakeForce { get; set; }
	bool HasSteeringInverted { get; set; }
	float HighSpeedSteeringSensitivity { get; set; }
	float HighSpeedSteeringSensitivityLimit { get; set; }
	Vec3 Inertia { get; set; }
	bool IsAllowedToSpin { get; set; }
	float LateralFrictionForceMaxFactor { get; set; }
	float LateralNegK { get; set; }
	float LateralPosK { get; set; }
	List<IFrictionScaleAtVelocity> LattitudeFrictionScale { get; set; }
	List<IFrictionScaleAtVelocity> LongitudeFrictionScale { get; set; }
	float LongitudinalFrictionForceMaxFactor { get; set; }
	float LongitudinalNegK { get; set; }
	float LongitudinalPosK { get; set; }
	float LowSpeedSteeringSensitivity { get; set; }
	float LowSpeedSteeringSensitivityLimit { get; set; }
	float Mass { get; set; }
	/// <summary>In Venice.</summary>
	float MaxSlipRatio { get; set; }
	float MidSpeedSteeringSensitivity { get; set; }
	float MidSpeedSteeringSensitivityLimit { get; set; }
	float OffGroundGravityModifier { get; set; }
	Vec3 Offset { get; set; }
	int PacejkaConfigIndex { get; set; }
	float Radius { get; set; }
	float Resistance { get; set; }
	float RollingResistanceBaseFactor { get; set; }
	float RollingResistanceInternalBaseFactor { get; set; }
	float RollingResistanceVelocityFactor { get; set; }
	CtrRef<IRotationBodyData> RotationBody { get; set; }
	int RotationDirectionIndex { get; set; }
	float SensitivityRangeScale { get; set; }
	float SideSlipAngleMaxSlipCondition { get; set; }
	int SlopeGripExponent { get; set; }
	float SlopeGripMaxAngle { get; set; }
	float SlopeGripMinAngle { get; set; }
	ISphereCollisionData SphereCollision { get; set; }
	ISpringData Spring { get; set; }
	CtrRef<ICurve2D> SteerInertia { get; set; }
	int SteeringAngleIndex { get; set; }
	List<ISensitivityAtVelocity> SteeringSensitivity { get; set; }
	int SteeringType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TotalFrictionScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TotalLateralFrictionScale { get; set; }
	float TrackedForwardSpeedLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TrackedSlipSteerReductionScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TrackedSteeringBoostOnOppositeTorque { get; set; }
	float TrackedTurnSpeedLimit { get; set; }
	List<Vec2> TransmissionLoss { get; set; }
	bool UseEngineBrake { get; set; }
	bool UseFrictionMoment { get; set; }
	bool UseLowSpeedAutoBrake { get; set; }
	bool UseRollingResistanceBaseFactor { get; set; }
	bool UseRollingResistanceVelocityFactor { get; set; }
	float WheelBaseLateral { get; set; }
	float WheelBaseLongitudinal { get; set; }
	float WheelFrictionLattitudeBrakeScale { get; set; }
	float WheelSlipRatioMaxSlipCondition { get; set; }
	float WheelVelocityXMinSlipCondition { get; set; }
	float Width { get; set; }
}
