///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// ObjectDeployWeaponData, declared in Glacier, Kingston, PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston, PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IObjectDeployWeaponData :
		IBFWeaponData,
		IWeaponData
	{
		/// <summary>
		/// The type of ObjectDeployWeaponData.OwnerChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicIntChannelData?: 'MotionMachinePublicIntChannelData' from Glacier.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union OwnerChannelUnion(IMotionMachinePublicIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of ObjectDeployWeaponData.ChannelsSavedOnPickup, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMotionMachinePublicChannelData?&gt;: 'MotionMachinePublicChannelData[]' from Glacier.<br/>
		/// IList&lt;ICharacterStatePublicChannelData?&gt;: 'CharacterStatePublicChannelData[]' from Kingston.<br/>
		/// </remarks>
		public union ChannelsSavedOnPickupUnion(IList<IMotionMachinePublicChannelData?>, IList<ICharacterStatePublicChannelData?>);

		/// <remarks>
		/// TranslationAudioLanguage: 'RenderLayersSelectedItem' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Database: null, SelectedLayer: "00000000-0000-0000-0000-000000000000" } in Glacier.<br/>
		/// </remarks>
		IRenderLayersSelectedItem TranslationAudioLanguage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineOfSightEyeOffset: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 LineOfSightEyeOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundCheckRightOffset: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 GroundCheckRightOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundCheckMidOffset: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 GroundCheckMidOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundCheckLeftOffset: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 GroundCheckLeftOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployOffset: 'Vec3' in Glacier, Kingston, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston, { x: 0.0, y: 1.0, z: 1.0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IVec3 DeployOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployWeaponPreview: 'DeployWeaponPreviewConfig[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IDeployWeaponPreviewConfig> DeployWeaponPreview
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnerChannel: 'MotionMachinePublicIntChannelData' in Glacier, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		OwnerChannelUnion OwnerChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe47e11ba: 'ShaderExpressionParameter' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IShaderExpressionParameter? _field_0xe47e11ba
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelsSavedOnPickup: 'MotionMachinePublicChannelData[]' in Glacier, 'CharacterStatePublicChannelData[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ChannelsSavedOnPickupUnion ChannelsSavedOnPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdafb9326: 'CategorizationTagCollection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICategorizationTagCollection? _field_0xdafb9326
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompatibleProjectileDataGuids: 'Guid[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<Guid> CompatibleProjectileDataGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4af47504: 'ParamDbKeySerialized' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Data: "00000000-0000-0000-0000-000000000000" } in Glacier.<br/>
		/// </remarks>
		IParamDbKeySerialized _field_0x4af47504
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaGroundFlatness: 'Float32' in Glacier, Kingston, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in Glacier, Kingston, 0.9 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float DeployAreaGroundFlatness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaWallPadding: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.5 in Glacier, Kingston.<br/>
		/// </remarks>
		float DeployAreaWallPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployCheckMaterial: 'MaterialDecl' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Packed: 0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IMaterialDecl DeployCheckMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x1a1c1c96: 'PhysicsQueryPreset' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1866683283 in Glacier.<br/>
		/// </remarks>
		PhysicsQueryPreset _field_0x1a1c1c96
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutomaticDeployMode: 'ObjectDeployWeaponAutomaticDeployMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		ObjectDeployWeaponAutomaticDeployMode AutomaticDeployMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf6d41025: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.1 in Glacier.<br/>
		/// </remarks>
		float _field_0xf6d41025
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaMinDistance: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float DeployAreaMinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x55f27829: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint _field_0x55f27829
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearSkyCheckRayLength: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 20.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float ClearSkyCheckRayLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurroundingAreaDistanceToGroundChecks: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float SurroundingAreaDistanceToGroundChecks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearSkyCheckRadius: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float ClearSkyCheckRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaAttemptStepSize: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.5 in Glacier, Kingston.<br/>
		/// </remarks>
		float DeployAreaAttemptStepSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaGroundFlatnessPreviewVisibility: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float DeployAreaGroundFlatnessPreviewVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaRadius: 'Float32' in Glacier, Kingston, PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, PVZGW1, PVZGW2.<br/>
		/// Default: 0.5 in Glacier, Kingston, PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float DeployAreaRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvertedDeployCheckMaterial: 'MaterialDecl' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Packed: 0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IMaterialDecl InvertedDeployCheckMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x852c1930: 'ObjectDeployWeaponCombatAreaSetting' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		ObjectDeployWeaponCombatAreaSetting _field_0x852c1930
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaFootprintRadius: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.15 in Glacier, Kingston.<br/>
		/// </remarks>
		float DeployAreaFootprintRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaMaxSlopeAnglePreviewVisibility: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 25.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float DeployAreaMaxSlopeAnglePreviewVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearSkyCheckAngle: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 64.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float ClearSkyCheckAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaMaxSlopeAngle: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 25.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float DeployAreaMaxSlopeAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x27d98e77: 'MaterialDecl' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Packed: 0 } in Glacier.<br/>
		/// </remarks>
		IMaterialDecl _field_0x27d98e77
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignPreviewWithSurfaceLerpSpeed: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 10.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float AlignPreviewWithSurfaceLerpSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumDeployedObjectsCount: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Glacier, Kingston.<br/>
		/// </remarks>
		uint MaximumDeployedObjectsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineOfSightSphereCastRadius: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.2 in Glacier, Kingston.<br/>
		/// </remarks>
		float LineOfSightSphereCastRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectDeploymentUnlockId: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint ObjectDeploymentUnlockId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbe83d9b6: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.2 in Glacier.<br/>
		/// </remarks>
		float _field_0xbe83d9b6
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaMaxDistance: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float DeployAreaMaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaGroundRayLength: 'Float32' in Glacier, Kingston, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 2.0 in Glacier, Kingston, 3.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float DeployAreaGroundRayLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurroundingAreaMaxHeightDifference: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.75 in Glacier, Kingston.<br/>
		/// </remarks>
		float SurroundingAreaMaxHeightDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9f2bfb74: 'PhysicsQueryPreset' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1330004512 in Glacier.<br/>
		/// </remarks>
		PhysicsQueryPreset _field_0x9f2bfb74
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb3eb6d0b: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1000000.0 in Glacier.<br/>
		/// </remarks>
		float _field_0xb3eb6d0b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x13f0b53c: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float _field_0x13f0b53c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaNumberOfAttempts: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Glacier, Kingston.<br/>
		/// </remarks>
		int DeployAreaNumberOfAttempts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x20f64310: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x20f64310
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7c30a136: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x7c30a136
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x786ea546: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x786ea546
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2bb954c0: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x2bb954c0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8204317c: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x8204317c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployAreaUseRadiusOverride: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool DeployAreaUseRadiusOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePreview: 'Boolean' in Glacier, Kingston, PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, PVZGW1, PVZGW2.<br/>
		/// Default: true in Glacier, Kingston, PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool UsePreview
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x14b4b808: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x14b4b808
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignPreviewWithSurfaceRoll: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool AlignPreviewWithSurfaceRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckSurroundingAreaValidity: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool CheckSurroundingAreaValidity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeAttachedControllableFromLineOfSightCheck: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool ExcludeAttachedControllableFromLineOfSightCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckClearSky: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool CheckClearSky
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xaf1ec9c5: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0xaf1ec9c5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignProjectileWithGround: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool AlignProjectileWithGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChooseDeployPositionOnStartedFiring: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool ChooseDeployPositionOnStartedFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa373b534: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xa373b534
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludeShooterEntityFromDeployPositionCheck: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool ExcludeShooterEntityFromDeployPositionCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignPreviewWithSurfacePitch: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool AlignPreviewWithSurfacePitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAllowedToPickupDeployedObject: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool IsAllowedToPickupDeployedObject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7c916aea: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x7c916aea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2963f065: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x2963f065
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanDeployUnderWater: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool CanDeployUnderWater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanRemoteEnterVehicle: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Glacier, Kingston.<br/>
		/// </remarks>
		bool CanRemoteEnterVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2bcc8363: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x2bcc8363
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseShootSpaceForLineOfSightTests: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool UseShootSpaceForLineOfSightTests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreBlockObjectDeployEntities: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool IgnoreBlockObjectDeployEntities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe345e47e: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool _field_0xe345e47e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientAuthoritative: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool ClientAuthoritative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignPreviewWithSurface: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool AlignPreviewWithSurface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviewObject: 'ObjectBlueprint' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IObjectBlueprint? PreviewObject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeploymentCollisionTestSize: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.5 in PVZGW1.<br/>
		/// </remarks>
		float DeploymentCollisionTestSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeploymentCollisionTestWidth: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.5 in PVZGW1.<br/>
		/// </remarks>
		float DeploymentCollisionTestWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeploymentCollisionTestYOffset: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.5 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float DeploymentCollisionTestYOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeploymentCollisionTestZOffset: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.5 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float DeploymentCollisionTestZOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeploymentCollisionTestIgnoreRadius: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 5.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float DeploymentCollisionTestIgnoreRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBasicDeploymentCollisionTest: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool UseBasicDeploymentCollisionTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeploymentCollisionTestIgnoreSoldiers: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool DeploymentCollisionTestIgnoreSoldiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeploymentCollisionTestDimensions: 'Vec3' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IVec3 DeploymentCollisionTestDimensions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployCollisionLayer: 'RigidBodyCollisionLayer' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		RigidBodyCollisionLayer DeployCollisionLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreDeployCheck: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool IgnoreDeployCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackDeployOffsets: 'Vec3[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IVec3> FallbackDeployOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
