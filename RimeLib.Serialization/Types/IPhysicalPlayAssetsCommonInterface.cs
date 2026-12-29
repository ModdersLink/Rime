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
	/// PhysicalPlayAssetsCommonInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IPhysicalPlayAssetsCommonInterface :
		IAntAsset
	{
		/// <summary>
		/// The type of PhysicalPlayAssetsCommonInterface.PushAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union PushAssetsUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of PhysicalPlayAssetsCommonInterface.ProtectPushAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union ProtectPushAssetsUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of PhysicalPlayAssetsCommonInterface.FrontPullAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union FrontPullAssetsUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of PhysicalPlayAssetsCommonInterface.ShieldAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union ShieldAssetsUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of PhysicalPlayAssetsCommonInterface.HeldSwatAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union HeldSwatAssetsUnion(Void, IAssetListAsset?);

		/// <remarks>
		/// GamestateDataStruct: 'PhysicalPlayGamestateData' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPhysicalPlayGamestateData? GamestateDataStruct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterestAngle: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? InterestAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableJointToEffectorRigOpsRightWrist: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? EnableJointToEffectorRigOpsRightWrist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableJointToEffectorRigOpsLeftWrist: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? EnableJointToEffectorRigOpsLeftWrist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableArmFriction: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? DisableArmFriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushAssets: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		PushAssetsUnion PushAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProtectPushAssets: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ProtectPushAssetsUnion ProtectPushAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontPullAssets: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		FrontPullAssetsUnion FrontPullAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldAssets: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ShieldAssetsUnion ShieldAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeldSwatAssets: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		HeldSwatAssetsUnion HeldSwatAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FulBodyPPReactionBlendMask: 'BlendMaskListAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBlendMaskListAsset? FulBodyPPReactionBlendMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullBodyPPReactionWithTrajectoryBlendMask: 'BlendMaskListAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBlendMaskListAsset? FullBodyPPReactionWithTrajectoryBlendMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpperBodyPPReactionBlendMask: 'BlendMaskListAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBlendMaskListAsset? UpperBodyPPReactionBlendMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpperBodyPlusHipsQuatBlendMask: 'BlendMaskListAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBlendMaskListAsset? UpperBodyPlusHipsQuatBlendMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInShieldPushOpponentReactWindow: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? IsInShieldPushOpponentReactWindow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JS_Corner_EnoughTimeSinceLastInteraction: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? JS_Corner_EnoughTimeSinceLastInteraction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JS_Corner_IsAttacker: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? JS_Corner_IsAttacker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JS_Corner_PadRequestingExit: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? JS_Corner_PadRequestingExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DIGameStatesAsset: 'PhysicalPlayAssetsCommonInterfaceGameStatesAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPhysicalPlayAssetsCommonInterfaceGameStatesAsset? DIGameStatesAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
