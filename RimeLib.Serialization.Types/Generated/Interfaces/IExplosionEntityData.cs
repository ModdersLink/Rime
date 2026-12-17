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

/// <summary>ExplosionEntityData, in Havana, Venice, Warsaw.</summary>
public interface IExplosionEntityData : ISpatialEntityData
{
	float BlastDamage { get; set; }
	float BlastImpulse { get; set; }
	float BlastRadius { get; set; }
	float CameraShockwaveRadius { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	DamageIndicationType DamageIndicationType { get; set; }
	CtrRef<IDestructionMaskVolumeEntityData> DestructionMaskVolume { get; set; }
	/// <summary>In Venice.</summary>
	bool DetonateOnce { get; set; }
	CtrRef<IEffectBlueprint> DetonationEffect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEffectBlueprint> DetonationEffectForFriendlies { get; set; }
	bool DisableOcclusion { get; set; }
	bool DisableStaticEntityOcclusion { get; set; }
	float EmpTime { get; set; }
	bool Enabled { get; set; }
	bool HasStunEffect { get; set; }
	float InnerBlastRadius { get; set; }
	/// <summary>In Havana.</summary>
	bool IsAIAnonymous { get; set; }
	CtrRef<IMaskVolumeEntityData> MaskVolume { get; set; }
	float MaxOcclusionRaycastRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool NoFriendliesEffectOnEnabledFriendlyFire { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IMaterialDecl SecondaryMaterialPair { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SecondaryMaterialsActive { get; set; }
	float ShockwaveDamage { get; set; }
	float ShockwaveImpulse { get; set; }
	float ShockwaveRadius { get; set; }
	float ShockwaveTime { get; set; }
	/// <summary>In Venice.</summary>
	bool ShowOnMinimap { get; set; }
	float SpawnDelay { get; set; }
	bool TriggerImpairedHearing { get; set; }
	bool UseEntityTransformForDetonationEffect { get; set; }
	/// <summary>In Havana.</summary>
	bool UseFriendlyEffectForDamageGiver { get; set; }
}
