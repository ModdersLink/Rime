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
	/// PerPartAnimatable, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IPerPartAnimatable :
		IDataContainer
	{
		/// <remarks>
		/// PartAnimatableStreamTemplate: 'AntAnimationHandlerData' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Animatable: { SubSkeletons: null, MasterSkeleton: null, Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, JointOutputFieldHashes: null, JointEnabledFieldHashes: null, LodBinding: { ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PixelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, RootController: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, LodDistanceScale: 1.0, ReportBackFromAnt: true, IsProp: true, ForceClientAuthoritative: false, EnableCrossRealmCopy: true } in Excalibur, { Animatable: { SubSkeletons: null, Actor: { AssetRef: null }, Skeleton: null, RightHandEffectorDisableOverride: { AssetRef: null }, SceneOpMatrix: { AssetRef: null }, CollisionWorld: { AssetRef: null }, LeftHandEffectorDisableOverride: { AssetRef: null } }, LodBinding: { ResetController: { AssetRef: null }, DisableControllerUpdate: { AssetRef: null }, AnimatableInstanceId: { AssetRef: null }, PixelSize: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, HadVisualUpdate: { AssetRef: null } }, JointFieldHashes: null, RootController: { AssetRef: null }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetRef: null } }, LodDistanceScale: 1.0, IsProp: true, ForceClientAuthoritative: false, EnableCrossRealmCopy: true, ReportBackFromAnt: true } in FC25, FC26, Madden25, Madden26, { Animatable: { Actor: { AssetRef: null }, SubSkeletons: null, CollisionWorld: { AssetRef: null }, Skeleton: null, LeftHandEffectorDisableOverride: { AssetRef: null }, SceneOpMatrix: { AssetRef: null }, RightHandEffectorDisableOverride: { AssetRef: null } }, LodBinding: { DisableControllerUpdate: { AssetRef: null }, ResetController: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, AnimatableInstanceId: { AssetRef: null }, HadVisualUpdate: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, PixelSize: { AssetRef: null } }, RootController: { AssetRef: null }, JointFieldHashes: null, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetRef: null } }, LodDistanceScale: 1.0, ForceClientAuthoritative: false, IsProp: true, ReportBackFromAnt: true, EnableCrossRealmCopy: true } in Glacier, { Animatable: { MasterSkeleton: null, CollisionWorld: { AssetRef: null }, LeftHandEffectorDisableOverride: { AssetRef: null }, SubSkeletons: null, SceneOpMatrix: { AssetRef: null }, RightHandEffectorDisableOverride: { AssetRef: null }, Actor: { AssetRef: null }, ForceTrajectoryYawRotationOnly: false }, LodBinding: { AnimatableInstanceId: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, Server: { AssetRef: null }, ResetController: { AssetRef: null }, WasJustUnculled: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, HadVisualUpdate: { AssetRef: null }, DisableControllerUpdate: { AssetRef: null } }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetRef: null } }, CulledPoseRootController: { AssetRef: null }, JointFieldHashes: null, RootController: { AssetRef: null }, CullingSettings: { ScreenSizeCulling: 0.005, MinimumWorldCullingDistance: 0.0, OffCameraCullingTolerance: 2.0 }, LodDistanceScale: 1.0, IsProp: true, EnableCrossRealmCopy: true, ForceClientAuthoritative: false, ReportBackFromAnt: true } in Morrison, { Animatable: { MasterSkeletonAsset: null, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, JointOutputFieldHashes: null, JointEnabledFieldHashes: null, LodBinding: { ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PixelSize: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HadVisualUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, RootController: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000" } }, LodDistanceScale: 1.0, ReportBackFromAnt: true, IsProp: true, ForceServerAsSlave: false, EnableMasterSlaveCopy: true } in Talladega.<br/>
		/// </remarks>
		IAntAnimationHandlerData PartAnimatableStreamTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateGamestates: 'AnimatableStreamStates[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IAnimatableStreamStates> TemplateGamestates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Assets: 'AntRef[]' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IAntRef> Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartType: 'CrowdPartType' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 780854466 in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		CrowdPartType PartType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReusePoolGameStates: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool ReusePoolGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportsTargetTracking: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool SupportsTargetTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
