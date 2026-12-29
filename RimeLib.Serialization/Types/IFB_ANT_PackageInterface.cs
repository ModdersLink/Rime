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
	/// FB_ANT_PackageInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFB_ANT_PackageInterface :
		IAntAsset
	{
		/// <summary>
		/// The type of FB_ANT_PackageInterface.FB_Data_Reference, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union FB_Data_ReferenceUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of FB_ANT_PackageInterface.NIS, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union NISUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of FB_ANT_PackageInterface.AnimAssetRuntimeInterface, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAnimAssetRuntimeInterface?: 'AnimAssetRuntimeInterface' from FC25.<br/>
		/// Void: 'Void' from FC26.<br/>
		/// </remarks>
		public union AnimAssetRuntimeInterfaceUnion(IAnimAssetRuntimeInterface?, Void);

		/// <remarks>
		/// FB_Data_Reference: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		FB_Data_ReferenceUnion FB_Data_Reference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NIS: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		NISUnion NIS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillGameExercises: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? SkillGameExercises
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChoreoAssetsInterface: 'ChoreoAssetsCommonInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IChoreoAssetsCommonInterface? ChoreoAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimAssetRuntimeInterface: 'AnimAssetRuntimeInterface' in FC25, 'Void' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		AnimAssetRuntimeInterfaceUnion AnimAssetRuntimeInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmotionalAssetsInterface: 'EmotionalAssetsInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IEmotionalAssetsInterface? EmotionalAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PAAssetsInterface: 'PAAssetsInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPAAssetsInterface? PAAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewGKAssetsInterface: 'NewGKAssetsInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		INewGKAssetsInterface? NewGKAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EE2ReacAssetsInterface: 'EE2ReacAssetsInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IEE2ReacAssetsInterface? EE2ReacAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushbackControlAssetsInterface: 'PushbackControlAssetsInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPushbackControlAssetsInterface? PushbackControlAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManagerAssetInterface: 'ChoreoManagerAssetInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IChoreoManagerAssetInterface? ManagerAssetInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAttachmentAssetsInterface: 'PlayerAttachmentAssetsInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerAttachmentAssetsInterface? PlayerAttachmentAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DNNIKAssetsInterface: 'DNNIKAssetsInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IDNNIKAssetsInterface? DNNIKAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectLoadNNInterface: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? DirectLoadNNInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DCamAssetsInterface: 'DCamAssetsInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IDCamAssetsInterface? DCamAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvaluationEngineAssetsInterface: 'EvaluationEngineAssetsInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IEvaluationEngineAssetsInterface? EvaluationEngineAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OBHAssetsInterface: 'OBHAssetsInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IOBHAssetsInterface? OBHAssetsInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DIGameStatesAsset: 'FB_ANT_PackageInterfaceGameStatesAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IFB_ANT_PackageInterfaceGameStatesAsset? DIGameStatesAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
