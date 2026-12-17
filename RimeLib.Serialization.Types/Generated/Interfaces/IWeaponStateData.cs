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

/// <summary>WeaponStateData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponStateData : IEbxSerializable
{
	bool AlwaysAimHead { get; set; }
	AnimatedAimingEnum AnimatedAimingType { get; set; }
	AnimatedFireEnum AnimatedFireType { get; set; }
	/// <summary>In Venice.</summary>
	IAnimationConfigurationData AnimationConfiguration { get; set; }
	RefArray<IBoneFakePhysicsData> BoneFakePhysics { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DeploySpeed { get; set; }
	float HideProjectileAfterFireTime { get; set; }
	bool IsOneHanded { get; set; }
	float KeepAimingTime { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISkinnedMeshAsset> Mesh1p { get; set; }
	CtrRef<ISkinnedMeshAsset> Mesh3p { get; set; }
	/// <summary>In Venice.</summary>
	List<IRigidMeshSocketTransform> Mesh3pRigidMeshSocketObjectTransforms { get; set; }
	List<LinearTransform> Mesh3pTransforms { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISkinnedMeshAsset> MeshZoom1p { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IScopeFilterData> NonZoomedScopeFilter { get; set; }
	bool PlayDeployAfterFire { get; set; }
	string ProjectileBoneName { get; set; }
	List<uint> ReferencedAssetHashes { get; set; }
	/// <summary>In Warsaw.</summary>
	bool SendFireWhenPrefiring { get; set; }
	bool SkipDeployAnimation { get; set; }
	bool SkipFireAnimation { get; set; }
	bool SkipReloadAnimation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnDeploySpeed { get; set; }
	IAntRef Weapon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef Weapon3p { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IObjectBlueprint> WeaponMesh3p { get; set; }
	List<float> ZoomInOutMeshTransitionFactors { get; set; }
	float ZoomMeshTransitionFactor { get; set; }
	float ZoomScaleFactor { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IScopeFilterData> ZoomedScopeFilter { get; set; }
}
