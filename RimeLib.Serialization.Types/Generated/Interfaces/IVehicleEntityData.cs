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

/// <summary>VehicleEntityData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleEntityData : IControllableEntityData
{
	/// <summary>In Havana.</summary>
	float AbandonedRadiusMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float AbandonedTimeMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowDriverAnimationInCutscene { get; set; }
	bool AllowVehicleOutsideCombatAreas { get; set; }
	IAngleOfImpactData AngleOfImpact { get; set; }
	float ArmorMultiplier { get; set; }
	float BelowWaterDamageDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CanTakeDynamicFireDamage { get; set; }
	bool ChoseExitPointByDirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ClearDisabledDamageThreshold { get; set; }
	CtrRef<IObjectBlueprint> CockpitMesh { get; set; }
	string ControllableType { get; set; }
	float CriticalDamageTime { get; set; }
	CtrRef<IEffectBlueprint> CriticallyDamagedEffect { get; set; }
	Vec3 CriticallyDamagedEffectPosition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DamageGiverOverrideOwnerVehicle { get; set; }
	float DecayDelay { get; set; }
	float DecayRate { get; set; }
	float DisabledDamageThreshold { get; set; }
	float EmergencyRepairHealth { get; set; }
	bool EnableGroundmapLighting { get; set; }
	bool EquipmentFakeVehicle { get; set; }
	bool ExitAllowed { get; set; }
	float ExitCameraSwitchDelay { get; set; }
	float ExitDirectionSpeedThreshold { get; set; }
	float ExitSpeedThreshold { get; set; }
	CtrRef<IExplosionEntityData> Explosion { get; set; }
	bool ExplosionPacksAttachable { get; set; }
	/// <summary>In Havana.</summary>
	float ExplosiveDelayModifier { get; set; }
	Vec3 FLIRKeyColor { get; set; }
	float FLIRValue { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceHighFrequencyUpdate { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceReplicatedVelocity { get; set; }
	bool ForegroundRenderCockpitMesh { get; set; }
	IVehicleHealthZoneData FrontHealthZone { get; set; }
	/// <summary>In Havana.</summary>
	bool GivesImmunityToGas { get; set; }
	bool HealthZonesShareDamage { get; set; }
	float HighAltitudeLockHeight { get; set; }
	IVehicleHudData HudData { get; set; }
	bool IgnoreSoldierCollisionNormal { get; set; }
	Vec3 InteractionOffset { get; set; }
	bool IsAffectedByEMP { get; set; }
	bool IsLockable { get; set; }
	float KillSoldierCollisionSpeedThreshold { get; set; }
	IVehicleHealthZoneData LeftHealthZone { get; set; }
	float LockingTimeMultiplier { get; set; }
	IMPModeData MPMode { get; set; }
	/// <summary>In Havana.</summary>
	bool ManualDrawOrderForceForward { get; set; }
	/// <summary>In Havana.</summary>
	bool ManualDrawOrderForceReverse { get; set; }
	int MaxPlayersInVehicle { get; set; }
	CtrRef<ICompositeMeshAsset> Mesh { get; set; }
	float MinSpeedForMineActivation { get; set; }
	bool MotionBlurMask { get; set; }
	string NameSid { get; set; }
	/// <summary>In Venice.</summary>
	float NametagHeightOffset { get; set; }
	float NametagHeightScale { get; set; }
	bool NeverReportVehicleAsEmpty { get; set; }
	/// <summary>In Havana.</summary>
	float PassengerShieldedAmount { get; set; }
	float PreDestructionDamageThreshold { get; set; }
	CtrRef<IEffectBlueprint> PreExplosionEffect { get; set; }
	Vec3 PreExplosionEffectPosition { get; set; }
	float PreExplosionTime { get; set; }
	IVehicleHealthZoneData RearHealthZone { get; set; }
	float RegenerationDelay { get; set; }
	float RegenerationDelayMultiplier { get; set; }
	float RegenerationRate { get; set; }
	float RegenerationRateMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	bool RenderVehicleMesh { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RepairRateModifier { get; set; }
	/// <summary>In Warsaw.</summary>
	float RepairRatePassengerModifier { get; set; }
	IVehicleHealthZoneData RightHealthZone { get; set; }
	/// <summary>In Havana.</summary>
	bool RotateIconWithCamera { get; set; }
	bool ShowPlayerHealth { get; set; }
	CtrRef<IVehicleSoundData> Sound { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpottingFovScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SuppressDamageByPassengers { get; set; }
	bool ThrowOutSoldierInsideOnWaterDamage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVehicleHealthZoneData TopHealthZone { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TopHitAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TopHitHeight { get; set; }
	float UpsideDownAngle { get; set; }
	float UpsideDownDamage { get; set; }
	float UpsideDownDamageDelay { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> UsableIconBehavior { get; set; }
	/// <summary>In Havana.</summary>
	string UsableIconName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 UsableIconOffset { get; set; }
	bool UseAsTeamSpawner { get; set; }
	/// <summary>In Havana.</summary>
	bool UseAsTeamSpawnerForUnlock { get; set; }
	/// <summary>In Venice.</summary>
	bool UseDriverEyePosForNametagPos { get; set; }
	bool UseLowAltitudeHeatSignature { get; set; }
	bool UseProtectedShields { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseSpottingTargetComponentForRaycast { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseTopZone { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VehicleLightingEnable { get; set; }
	IVehicleLockableInfoData VehicleLockableInfo { get; set; }
	float VelocityDamageMagnifier { get; set; }
	float VelocityDamageThreshold { get; set; }
	CtrRef<IEntityVoiceOverInfo> VoiceOverInfo { get; set; }
	float WaterDamage { get; set; }
	float WaterDamageOffset { get; set; }
}
