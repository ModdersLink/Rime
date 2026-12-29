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
	/// CreatureEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ICreatureEntityData :
		ICharacterEntityData
	{
		/// <remarks>
		/// FootMaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl FootMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadMaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl HeadMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadCollision: 'CreatureHeadCollisionData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICreatureHeadCollisionData? HeadCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterPhysics: 'CharacterPhysicsData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICharacterPhysicsData? CharacterPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Meshes1p: 'CreatureMeshData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ICreatureMeshData> Meshes1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Meshes3p: 'CreatureMeshData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ICreatureMeshData> Meshes3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthModule: 'BWHealthModuleData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWHealthModuleData? HealthModule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PortraitIcon: 'UITextureAtlasTextureReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AtlasTextureHash: 0, AtlasGuid: "00000000-0000-0000-0000-000000000000" } in DAI.<br/>
		/// </remarks>
		IUITextureAtlasTextureReference PortraitIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowHealthPortraitIcon: 'UITextureAtlasTextureReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AtlasTextureHash: 0, AtlasGuid: "00000000-0000-0000-0000-000000000000" } in DAI.<br/>
		/// </remarks>
		IUITextureAtlasTextureReference LowHealthPortraitIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowHealthPortraitThreshold: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 20 in DAI.<br/>
		/// </remarks>
		int LowHealthPortraitThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterNameReference: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference CharacterNameReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartyMemberID: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int PartyMemberID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Class: 'CreatureClass' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICreatureClass? Class
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSpeedModifier: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float MoveSpeedModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PaperdollCharacter: 'CharacterBlueprint' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICharacterBlueprint? PaperdollCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KilledStatItem: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "GenericCreature" in DAI.<br/>
		/// </remarks>
		string KilledStatItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthStat: 'BWDepletableStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWDepletableStat? HealthStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResurrectStat: 'BWDepletableStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWDepletableStat? ResurrectStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicalRadiusInCombat: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float PhysicalRadiusInCombat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineOfSightSourceBone: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1878748843 in DAI.<br/>
		/// </remarks>
		int LineOfSightSourceBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineOfSightTargetBone: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1878748843 in DAI.<br/>
		/// </remarks>
		int LineOfSightTargetBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationControlledTransformBone: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1932124375 in DAI.<br/>
		/// </remarks>
		int AnimationControlledTransformBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationControlledBoundingBoxSize: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 4.0 in DAI.<br/>
		/// </remarks>
		float AnimationControlledBoundingBoxSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreatureBinding: 'CreatureEntityBinding' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { FlightPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceEnableLockToNavGraph: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceDisableLockToNavGraph: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIControlled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RigScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HighLod: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MediumLod: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in DAI.<br/>
		/// </remarks>
		ICreatureEntityBinding CreatureBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TraversalProperties: 'TraversalProperties' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITraversalProperties? TraversalProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedCapPercent: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float SpeedCapPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnemyType: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		int EnemyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullDistanceDuringCombat: 'QualityScalableFloat' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Low: -1.0, Medium: -1.0, High: -1.0, Ultra: -1.0 } in DAI.<br/>
		/// </remarks>
		IQualityScalableFloat CullDistanceDuringCombat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearCullDistance: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float NearCullDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshLodBiasDuringCombat: 'QualityScalableInt' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Low: 0, Medium: 0, High: 0, Ultra: 0 } in DAI.<br/>
		/// </remarks>
		IQualityScalableInt MeshLodBiasDuringCombat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationMediumLodDistance: 'QualityScalableFloat' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Low: 50.0, Medium: 50.0, High: 50.0, Ultra: 50.0 } in DAI.<br/>
		/// </remarks>
		IQualityScalableFloat AnimationMediumLodDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationLowLodDistance: 'QualityScalableFloat' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Low: 100.0, Medium: 100.0, High: 100.0, Ultra: 100.0 } in DAI.<br/>
		/// </remarks>
		IQualityScalableFloat AnimationLowLodDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationMediumLodDistanceDuringCombat: 'QualityScalableFloat' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Low: 50.0, Medium: 50.0, High: 50.0, Ultra: 50.0 } in DAI.<br/>
		/// </remarks>
		IQualityScalableFloat AnimationMediumLodDistanceDuringCombat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationLowLodDistanceDuringCombat: 'QualityScalableFloat' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Low: 100.0, Medium: 100.0, High: 100.0, Ultra: 100.0 } in DAI.<br/>
		/// </remarks>
		IQualityScalableFloat AnimationLowLodDistanceDuringCombat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityCheck: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool ProximityCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeSpaceCheck: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool FreeSpaceCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionEnabled: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool CollisionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsControlled: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool PhysicsControlled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPushable: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IsPushable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBoss: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IsBoss
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCustomNearCullDistance: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool UseCustomNearCullDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
