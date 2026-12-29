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
	/// AntAnimatableComponentData, declared in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IAntAnimatableComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of AntAnimatableComponentData.Mesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISkinnedMeshAsset?: 'SkinnedMeshAsset' from NFS12, Venice.<br/>
		/// </remarks>
		public union MeshUnion(IDataContainer?, ISkinnedMeshAsset?);

		/// <remarks>
		/// Realm: 'Realm' in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw, none in MOHW, NFS12, Venice.<br/>
		/// Default: 2 in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubRealm: 'SubRealm' in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw, none in MOHW, Venice.<br/>
		/// Default: 0 in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		SubRealm SubRealm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationData: 'AntAnimationHandlerData' in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: { Animatable: { Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MasterSkeletonAsset: null }, RootController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LodBinding: { DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } }, LodDistanceScale: 1.0, JointOutputFieldHashes: null, JointEnabledFieldHashes: null, ControllerComplexity: 0, ReportBackFromAnt: true, EnableMasterSlaveCopy: true, IsProp: true } in DAI, { Animatable: { Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProceduralAwareness: null, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MasterSkeletonAsset: null }, RootController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LodBinding: { DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableInterpolation_Bool: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } }, JointOutputFieldHashes: null, JointEnabledFieldHashes: null, ControllerComplexity: 0, ReportBackFromAnt: true, EnableMasterSlaveCopy: true, IsProp: true } in Havana, { Animatable: { Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProceduralAwareness: null, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MasterSkeletonAsset: null }, RootController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LodBinding: { DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } }, JointOutputFieldHashes: null, ControllerComplexity: 0, ReportBackFromAnt: true, EnableMasterSlaveCopy: true, IsProp: true } in Jupiter, { Animatable: { Actor: { AssetId: -1 }, ProceduralAwareness: null, RightHandEffectorDisableOverride: { AssetId: -1 }, LeftHandEffectorDisableOverride: { AssetId: -1 }, MasterSkeletonAsset: null }, RootController: { AssetId: -1 }, LodBinding: { DisableControllerUpdate: { AssetId: -1 }, DisablePoseUpdate: { AssetId: -1 }, DistanceFromCamera: { AssetId: -1 } }, AntPackageData: null, BonesToMirror: null, ReportBackFromAnt: true, EnableMasterSlaveCopy: true, IsProp: true } in NFS12, Venice, { Animatable: { Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ProceduralAwareness: null, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MasterSkeletonAsset: null }, RootController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LodBinding: { DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } }, JointOutputFieldHashes: null, JointEnabledFieldHashes: null, ControllerComplexity: 0, ReportBackFromAnt: true, EnableMasterSlaveCopy: true, IsProp: true } in PVZGW1, Warsaw.<br/>
		/// </remarks>
		IAntAnimationHandlerData AnimationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshDatas: 'AntAnimatableComponentMeshData[]' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: none in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<IAntAnimatableComponentMeshData> MeshDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointOutputMode: 'JointOutputModeEnum' in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// Default: 2 in DAI, Havana, Jupiter, PVZGW1, Warsaw.<br/>
		/// </remarks>
		JointOutputModeEnum JointOutputMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoActivate: 'Boolean' in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool AutoActivate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationControlledFromStart: 'Boolean' in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool AnimationControlledFromStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDisableCulling: 'Boolean' in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Jupiter, MOHW, PVZGW1, Venice, Warsaw.<br/>
		/// Default: false in DAI, Havana, Jupiter, PVZGW1, Venice, Warsaw.<br/>
		/// </remarks>
		bool ForceDisableCulling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mesh: 'DataContainer' in MOHW, 'SkinnedMeshAsset' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		MeshUnion Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDisableLod: 'Int32[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<int> ForceDisableLod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
