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

/// <summary>ChassisComponentData, in Havana, Venice, Warsaw.</summary>
public interface IChassisComponentData : IPartComponentData
{
	bool AllowNegativeThrottle { get; set; }
	bool AlwaysFullThrottle { get; set; }
	/// <summary>In Havana.</summary>
	bool BrakeIsPowerslideWhenThrottle { get; set; }
	/// <summary>In Havana.</summary>
	float BrakeIsPowerslideWhenThrottleScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICameraRelativeControlData> CameraRelativeControlConfig { get; set; }
	/// <summary>In Venice.</summary>
	bool ForceLandingGearsRetract { get; set; }
	CtrRef<IGearboxConfigData> GearboxConfig { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float GroundEffectFadeParam { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool GroundEffectOnTerrainOnly { get; set; }
	CtrRef<ILandingGearLogicData> LandingGearLogic { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IOnImpulseModifierData> OnImpulseModifiers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TriggerGroundEffectHeight { get; set; }
	float TriggerGroundEffectImpulse { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 TriggerGroundEffectOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TriggerGroundEffectUseBBCenter { get; set; }
	CtrRef<IVehicleConfigData> VehicleConfig { get; set; }
	RefArray<IVehicleWaterEffectData> WaterEffects { get; set; }
	RefArray<IVehicleWaterEffectData> WaterStreakEffects { get; set; }
}
