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
	/// AgentClassData, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IAgentClassData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// AnimatableStreamTemplate: 'AntAnimationHandlerData' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Default: { Animatable: { SubSkeletons: null, MasterSkeleton: null, Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, JointOutputFieldHashes: null, JointEnabledFieldHashes: null, LodBinding: { ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PixelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, RootController: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, LodDistanceScale: 1.0, ReportBackFromAnt: true, IsProp: true, ForceClientAuthoritative: false, EnableCrossRealmCopy: true } in Excalibur, { Animatable: { SubSkeletons: null, Actor: { AssetRef: null }, Skeleton: null, RightHandEffectorDisableOverride: { AssetRef: null }, SceneOpMatrix: { AssetRef: null }, CollisionWorld: { AssetRef: null }, LeftHandEffectorDisableOverride: { AssetRef: null } }, LodBinding: { ResetController: { AssetRef: null }, DisableControllerUpdate: { AssetRef: null }, AnimatableInstanceId: { AssetRef: null }, PixelSize: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, HadVisualUpdate: { AssetRef: null } }, JointFieldHashes: null, RootController: { AssetRef: null }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetRef: null } }, LodDistanceScale: 1.0, IsProp: true, ForceClientAuthoritative: false, EnableCrossRealmCopy: true, ReportBackFromAnt: true } in FC25, FC26, Madden25, { Animatable: { Actor: { AssetRef: null }, SubSkeletons: null, CollisionWorld: { AssetRef: null }, Skeleton: null, LeftHandEffectorDisableOverride: { AssetRef: null }, SceneOpMatrix: { AssetRef: null }, RightHandEffectorDisableOverride: { AssetRef: null } }, LodBinding: { DisableControllerUpdate: { AssetRef: null }, ResetController: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, AnimatableInstanceId: { AssetRef: null }, HadVisualUpdate: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, PixelSize: { AssetRef: null } }, RootController: { AssetRef: null }, JointFieldHashes: null, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetRef: null } }, LodDistanceScale: 1.0, ForceClientAuthoritative: false, IsProp: true, ReportBackFromAnt: true, EnableCrossRealmCopy: true } in Glacier, { Animatable: { MasterSkeleton: null, CollisionWorld: { AssetRef: null }, LeftHandEffectorDisableOverride: { AssetRef: null }, SubSkeletons: null, SceneOpMatrix: { AssetRef: null }, RightHandEffectorDisableOverride: { AssetRef: null }, Actor: { AssetRef: null }, ForceTrajectoryYawRotationOnly: false }, LodBinding: { AnimatableInstanceId: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, Server: { AssetRef: null }, ResetController: { AssetRef: null }, WasJustUnculled: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, HadVisualUpdate: { AssetRef: null }, DisableControllerUpdate: { AssetRef: null } }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetRef: null } }, CulledPoseRootController: { AssetRef: null }, JointFieldHashes: null, RootController: { AssetRef: null }, CullingSettings: { ScreenSizeCulling: 0.005, MinimumWorldCullingDistance: 0.0, OffCameraCullingTolerance: 2.0 }, LodDistanceScale: 1.0, IsProp: true, EnableCrossRealmCopy: true, ForceClientAuthoritative: false, ReportBackFromAnt: true } in Morrison, { Animatable: { MasterSkeletonAsset: null, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } }, JointEnabledFieldHashes: null, JointOutputFieldHashes: null, LodBinding: { DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PixelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } }, RootController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LodDistanceScale: 1.0, ReportBackFromAnt: true, ForceServerAsSlave: false, EnableMasterSlaveCopy: true, IsProp: true } in Roboto, { Animatable: { MasterSkeletonAsset: null, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, JointOutputFieldHashes: null, JointEnabledFieldHashes: null, LodBinding: { ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PixelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, RootController: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, LodDistanceScale: 1.0, ReportBackFromAnt: true, IsProp: true, ForceServerAsSlave: false, EnableMasterSlaveCopy: true } in Talladega.<br/>
		/// </remarks>
		IAntAnimationHandlerData AnimatableStreamTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationSettings: 'CrowdVariationSettings' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		ICrowdVariationSettings? VariationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationPools: 'SwarmAnimationPool[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<ISwarmAnimationPool?> AnimationPools
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAnimationPools: 'Int32[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		IList<int> DefaultAnimationPools
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocomotionSettings: 'SwarmLocoSettings' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		ISwarmLocoSettings? LocomotionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrowdOutfitFull: 'CrowdOutfitSet' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Default: { PartSlots: null } in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, { PartSlots: null, Skeleton: null } in FC26, { Skeleton: null, PartSlots: null } in Glacier.<br/>
		/// </remarks>
		ICrowdOutfitSet CrowdOutfitFull
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonVariationSettings: 'CrowdVariationSettings' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		ICrowdVariationSettings? CommonVariationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationPoolCollection: 'SwarmAnimationPoolCollection' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ISwarmAnimationPoolCollection? AnimationPoolCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateGamestateDef: 'AnimatableStreamStates' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable in Excalibur, Talladega, none in FC25, FC26, Glacier, Madden25, Madden26, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { GameState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Value: 1 } in Excalibur, Talladega, { GameState: { AssetRef: null }, Value: 1 } in FC25, FC26, Glacier, Madden25, Morrison, { GameState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Value: 1 } in Roboto.<br/>
		/// </remarks>
		IAnimatableStreamStates TemplateGamestateDef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLocomotion: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool UseLocomotion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreCtrlRigOpList: 'AntRef' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef PreCtrlRigOpList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BodyMorphUpdateEnable: 'AntRef' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef BodyMorphUpdateEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocomotionDef: 'LocomotionDef' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// Default: { AnimPoolsPerSpeed: null, DescendingAnimationPoolType: 273628434, StandRotationPoolType: 273628434, ClimbingAnimationPoolType: 273628434 } in Roboto.<br/>
		/// </remarks>
		ILocomotionDef LocomotionDef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
