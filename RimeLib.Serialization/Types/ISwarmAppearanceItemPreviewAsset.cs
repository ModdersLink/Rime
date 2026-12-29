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
	/// SwarmAppearanceItemPreviewAsset, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface ISwarmAppearanceItemPreviewAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// AnimatableStreamTemplate: 'AntAnimationHandlerData' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { Animatable: { SubSkeletons: null, Actor: { AssetRef: null }, Skeleton: null, RightHandEffectorDisableOverride: { AssetRef: null }, SceneOpMatrix: { AssetRef: null }, CollisionWorld: { AssetRef: null }, LeftHandEffectorDisableOverride: { AssetRef: null } }, LodBinding: { ResetController: { AssetRef: null }, DisableControllerUpdate: { AssetRef: null }, AnimatableInstanceId: { AssetRef: null }, PixelSize: { AssetRef: null }, DisablePoseUpdate: { AssetRef: null }, DistanceFromCamera: { AssetRef: null }, HadVisualUpdate: { AssetRef: null } }, JointFieldHashes: null, RootController: { AssetRef: null }, AnimationControlBinding: { AnimationVelocityToPhysics: { AssetRef: null } }, LodDistanceScale: 1.0, IsProp: true, ForceClientAuthoritative: false, EnableCrossRealmCopy: true, ReportBackFromAnt: true } in FC26.<br/>
		/// </remarks>
		IAntAnimationHandlerData AnimatableStreamTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LodGroup: 'MeshLodGroup' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IMeshLodGroup? LodGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MorphWeightChannelName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string MorphWeightChannelName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RigOpList: 'AntRef' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { AssetRef: null } in FC26.<br/>
		/// </remarks>
		IAntRef RigOpList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameState: 'AntRef' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: { AssetRef: null } in FC26.<br/>
		/// </remarks>
		IAntRef GameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateValue: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int GameStateValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MorphTargetsLodsCount: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint MorphTargetsLodsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
