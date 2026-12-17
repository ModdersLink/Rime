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

/// <summary>VegetationTreeEntityData, in Havana, Venice, Warsaw.</summary>
public interface IVegetationTreeEntityData : IVegetationBaseEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AngularVelocityDamping { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BoundingBoxScaleFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVegetationEffectSlot BranchBreakEffect { get; set; }
	float BranchHitpoints { get; set; }
	float BranchL2Hitpoints { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BranchPhysicsHeightScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BranchPhysicsWidth { get; set; }
	float BranchStiffness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BranchStiffnessInherit { get; set; }
	float BranchStiffnessL2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BranchStiffnessL2Inherit { get; set; }
	float BreakableJointThreshold { get; set; }
	CtrRef<IEffectBlueprint> BulletImpactEffect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CenterOfMassVerticalScale { get; set; }
	bool ClientSideOnly { get; set; }
	float ColiPlaneDepth { get; set; }
	CtrRef<IEffectBlueprint> CollisionEffect { get; set; }
	float CollisionImpactMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ConstantFalloff { get; set; }
	bool ConstraintStemB1 { get; set; }
	bool ConstraintStemB2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Damping { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DampingSpread { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DestructionMassScale { get; set; }
	float FallDirectionEnd { get; set; }
	float FallDirectionStart { get; set; }
	bool ForceFullSim { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Friction { get; set; }
	CtrRef<IEffectBlueprint> GroundImpactEffect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVegetationEffectSlot ImpactEffect { get; set; }
	float ImpactThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Indestructable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 InertiaModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InheritParentEndPoints { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LinearVelocityDamping { get; set; }
	CtrRef<IEffectBlueprint> LocalWindEffect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MassSpread { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinRespawnTime { get; set; }
	float PartsTimeToLive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Restitution { get; set; }
	uint ShadowLODOffset { get; set; }
	CtrRef<IEffectBlueprint> SplashDistantEffect { get; set; }
	CtrRef<IEffectBlueprint> SplashNearEffect { get; set; }
	int StemBoneCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVegetationEffectSlot StemBreakEffect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint StemEffectNodeThreshold { get; set; }
	float StemHitpoints { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StemLockedUpTo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StemMass { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StemPhysicsHeightScale { get; set; }
	float StemPhysicsWidth { get; set; }
	CtrRef<IEffectBlueprint> StemRipEffect { get; set; }
	float StemStiffness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StemStiffnessInherit { get; set; }
	float StemStiffnessSpread { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Stiffness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StiffnessSpread { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TranslucencyEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 TranslucencyVolumeCenter { get; set; }
	CtrRef<IEffectBlueprint> TreeFallEffect { get; set; }
	bool UseImpactThreshold { get; set; }
	bool UsePhysicsShapes { get; set; }
	float WindBranch { get; set; }
	float WindBranchL2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindEPMicroVariationMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEffectBlueprint> WindEffect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindEndPoints { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindMicroVariationMultiplier { get; set; }
	float WindStem { get; set; }
}
