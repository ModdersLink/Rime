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

/// <summary>VehicleConfigData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleConfigData : IDataContainer
{
	CtrRef<IAeroDynamicPhysicsData> AeroDynamicPhysics { get; set; }
	float AirDensity { get; set; }
	float AirDragArea { get; set; }
	IAntiRollBars AntiRollBars { get; set; }
	float BodyMass { get; set; }
	Vec3 CenterOfMass { get; set; }
	Vec3 CenterOfMassHandlingOffset { get; set; }
	float CoefficientOfAirFriction { get; set; }
	List<IConstantForceData> ConstantForce { get; set; }
	float DownForceBaseFactor { get; set; }
	float DownForceWheelFactor { get; set; }
	CtrRef<IFloatPhysicsData> FloatPhysics { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FrictionAtLowVelocity { get; set; }
	float GravityModifier { get; set; }
	Vec3 InertiaModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 InertiaOverride { get; set; }
	IVehicleInputData Input { get; set; }
	bool InvertPitchAllowed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxGroundSpeed { get; set; }
	CtrRef<IMotionDampingData> MotionDamping { get; set; }
	CtrRef<IMotorbikeData> MotorbikePhysics { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IVehicleParachuteData> ParachutePhysics { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 ProximityExtScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProximityHeightTranslation { get; set; }
	CtrRef<IStabilizerData> Stabilizer { get; set; }
	List<IStabilizerSettings> Stabilizers { get; set; }
	float StandStillLowSpeedTimeLimit { get; set; }
	float StaticFrictionBreakCollisionMod { get; set; }
	float StaticFrictionBreakVelocityMod { get; set; }
	bool UseDownForce { get; set; }
	bool UseDownForceWheelFactor { get; set; }
	bool UseGearbox { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IInputThrottle UseInputYawAsThrottle { get; set; }
	bool UseMotorcycleControl { get; set; }
	bool UseStandStillBrake { get; set; }
	bool UseStandStillSleep { get; set; }
	bool UseTurnAroundForce { get; set; }
	bool UseWindResistance { get; set; }
	VehicleMode VehicleModeAtReset { get; set; }
	float VehicleModeChangeEnteringTime { get; set; }
	float VehicleModeChangeLeavingTime { get; set; }
	float VehicleModeChangeStartingTime { get; set; }
	float VehicleModeChangeStoppingTime { get; set; }
	float WindResistanceBaseFactor { get; set; }
	float WindResistanceVelocityFactor { get; set; }
	float WindResistanceVelocityFactorMax { get; set; }
	float WindResistanceVelocityFactorMin { get; set; }
	float YawMax { get; set; }
	float YawMin { get; set; }
}
