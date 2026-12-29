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
	/// AntAnimatableSpawnData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IAntAnimatableSpawnData :
		IDataContainer
	{
		/// <remarks>
		/// AnimationData: 'AntAnimationHandlerData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Animatable: { Actor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SceneOpMatrix: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CollisionWorld: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RightHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeftHandEffectorDisableOverride: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MasterSkeletonAsset: null }, RootController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LodBinding: { DisableControllerUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DisablePoseUpdate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceFromCamera: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableInstanceId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ResetController: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } }, LodDistanceScale: 1.0, JointOutputFieldHashes: null, JointEnabledFieldHashes: null, ControllerComplexity: 0, ReportBackFromAnt: true, EnableMasterSlaveCopy: true, IsProp: true } in DAI.<br/>
		/// </remarks>
		IAntAnimationHandlerData AnimationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
