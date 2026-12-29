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
	/// MeshRuntimeData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IMeshRuntimeData
	{
		/// <summary>
		/// The type of MeshRuntimeData.MeshAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMeshAsset?: 'MeshAsset' from Casablanca.<br/>
		/// IMeshBaseAsset?: 'MeshBaseAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union MeshAssetUnion(IMeshAsset?, IMeshBaseAsset?);

		/// <remarks>
		/// AttachOffset: 'LinearTransform' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca.<br/>
		/// </remarks>
		ILinearTransform AttachOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectVariationNameHash: 'UInt32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		uint ObjectVariationNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshAsset: 'MeshAsset' in Casablanca, 'MeshBaseAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		MeshAssetUnion MeshAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothAsset: 'ObjectBlueprint' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IObjectBlueprint? ClothAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MorphDofSet: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		IAntRef MorphDofSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachJointIndex: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -1 in Casablanca.<br/>
		/// </remarks>
		int AttachJointIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoosePartPhysics: 'LoosePartPhysicsData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ILoosePartPhysicsData?> LoosePartPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneFakePhysics: 'BoneFakePhysicsData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBoneFakePhysicsData?> BoneFakePhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParameterOverrides: 'ConditionalShaderOverrideRuntimeData[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IConditionalShaderOverrideRuntimeData> ShaderParameterOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggeredTagNameHashes: 'UInt32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<uint> TriggeredTagNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredTagNameHashes: 'UInt32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<uint> RequiredTagNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredFalseTagNameHashes: 'UInt32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<uint> RequiredFalseTagNameHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugPrefabGuid: 'Guid' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Kingston.<br/>
		/// </remarks>
		Guid DebugPrefabGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugReferenceObjectGuid: 'Guid' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Kingston.<br/>
		/// </remarks>
		Guid DebugReferenceObjectGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Skeleton: 'SkeletonAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ISkeletonAsset? Skeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderIn1P: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool RenderIn1P
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderIn1PForeground: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool RenderIn1PForeground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderIn3P: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool RenderIn3P
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultIncludedCullId: 'CameraCullId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICameraCullId? DefaultIncludedCullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigamateData: 'MeshDefinitionRigamateRuntimeData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMeshDefinitionRigamateRuntimeData? RigamateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectVariation: 'ObjectVariation' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IObjectVariation? ObjectVariation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbientShadowData: 'AmbientShadowComponentData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAmbientShadowComponentData? AmbientShadowData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrandHairBindAsset: 'StrandHairBindAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IStrandHairBindAsset? StrandHairBindAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PSDAssets: 'MeshDefinitionPSDAssetInput[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMeshDefinitionPSDAssetInput> PSDAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RiggingOffsetData: 'MeshDefinitionRuntimeRiggingOffsetData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMeshDefinitionRuntimeRiggingOffsetData> RiggingOffsetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultExcludedCullId: 'CameraCullId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICameraCullId? DefaultExcludedCullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendShapesDofSet: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef BlendShapesDofSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshQuality: 'MeshDefinitionMeshQuality' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		MeshDefinitionMeshQuality MeshQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneCountOfMesh: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint BoneCountOfMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphicsQuality: 'MeshDefinitionGraphicsQuality' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 4 in Glacier.<br/>
		/// </remarks>
		MeshDefinitionGraphicsQuality GraphicsQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderIn1p: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool RenderIn1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderIn3PForeground: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool RenderIn3PForeground
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignWithWorldFov: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool AlignWithWorldFov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DiceExpression: 'MeshDefinitionDiceExpression' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IMeshDefinitionDiceExpression? DiceExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x27f157fa: 'MeshDefinitionTag' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IMeshDefinitionTag? _field_0x27f157fa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedCullId: 'CameraCullId' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICameraCullId? ExcludedCullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xae349f14: 'MeshDefinitionTag' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IMeshDefinitionTag? _field_0xae349f14
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludedCullId: 'CameraCullId' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICameraCullId? IncludedCullId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
