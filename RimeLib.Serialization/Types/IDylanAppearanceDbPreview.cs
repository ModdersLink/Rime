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
	/// DylanAppearanceDbPreview, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IDylanAppearanceDbPreview
	{
		/// <remarks>
		/// AnimData: 'AntAnimationHandlerData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Animatable: { MasterSkeleton: null, CollisionWorld: { AssetRef: null }, LeftHandEffectorDisableOverride: { AssetRef: null }, SubSkeletons: null, SceneOpMatrix: { AssetRef: null }, RightHandEffectorDisableOverride: { AssetRef: null }, Actor: { AssetRef: null }, ForceTrajectoryYawRotationOnly: false }, LodBinding: { AnimatableInstanceId: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, Server: { AssetRef: null }, ResetController: { AssetRef: null }, WasJustUnculled: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, HadVisualUpdate: { AssetRef: null }, DisableControllerUpdate: { AssetRef: null } }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetRef: null } }, CulledPoseRootController: { AssetRef: null }, JointFieldHashes: null, RootController: { AssetRef: null }, CullingSettings: { ScreenSizeCulling: 0.005, MinimumWorldCullingDistance: 0.0, OffCameraCullingTolerance: 2.0 }, LodDistanceScale: 1.0, IsProp: true, EnableCrossRealmCopy: true, ForceClientAuthoritative: false, ReportBackFromAnt: true } in Morrison.<br/>
		/// </remarks>
		IAntAnimationHandlerData AnimData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WhiteListTags: 'DylanAppearanceDbTag[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IDylanAppearanceDbTag> WhiteListTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackListTags: 'DylanAppearanceDbTag[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IDylanAppearanceDbTag> BlackListTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
