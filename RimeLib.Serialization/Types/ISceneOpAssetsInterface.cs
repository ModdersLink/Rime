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
	/// SceneOpAssetsInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ISceneOpAssetsInterface :
		IAntAsset
	{
		/// <summary>
		/// The type of SceneOpAssetsInterface.NISSceneOpsEnableDisableList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union NISSceneOpsEnableDisableListUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SceneOpAssetsInterface.CinematicSceneOpsEnableDisableList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union CinematicSceneOpsEnableDisableListUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SceneOpAssetsInterface.NonCinematicSceneOpsEnableDisableList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union NonCinematicSceneOpsEnableDisableListUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SceneOpAssetsInterface.PlayerAttachmentSceneOpsEnableDisableList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union PlayerAttachmentSceneOpsEnableDisableListUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SceneOpAssetsInterface.G4SceneOpsEnableDisableList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union G4SceneOpsEnableDisableListUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SceneOpAssetsInterface.CinematicSecondarySceneOpsEnableDisableList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union CinematicSecondarySceneOpsEnableDisableListUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SceneOpAssetsInterface.NonCinematicSecondarySceneOpsEnableDisableList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union NonCinematicSecondarySceneOpsEnableDisableListUnion(Void, IAssetListAsset?);

		/// <remarks>
		/// Common: 'SceneOpAssetsCommonInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISceneOpAssetsCommonInterface? Common
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeSceneOpMatrix: 'SceneOpMatrixAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISceneOpMatrixAsset? RuntimeSceneOpMatrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeSecondarySceneOpMatrix: 'SceneOpMatrixAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISceneOpMatrixAsset? RuntimeSecondarySceneOpMatrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsSandboxSceneOpMatrix: 'SceneOpMatrixAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISceneOpMatrixAsset? PhysicsSandboxSceneOpMatrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MomentumIKEnable: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? MomentumIKEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NISSceneOpsEnableDisableList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		NISSceneOpsEnableDisableListUnion NISSceneOpsEnableDisableList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinematicSceneOpsEnableDisableList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		CinematicSceneOpsEnableDisableListUnion CinematicSceneOpsEnableDisableList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameplayDofTweakSceneOpAsset: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? GameplayDofTweakSceneOpAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonCinematicSceneOpsEnableDisableList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		NonCinematicSceneOpsEnableDisableListUnion NonCinematicSceneOpsEnableDisableList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAttachmentSceneOpsEnableDisableList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		PlayerAttachmentSceneOpsEnableDisableListUnion PlayerAttachmentSceneOpsEnableDisableList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// G4SceneOpsEnableDisableList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		G4SceneOpsEnableDisableListUnion G4SceneOpsEnableDisableList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinematicSecondarySceneOpsEnableDisableList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		CinematicSecondarySceneOpsEnableDisableListUnion CinematicSecondarySceneOpsEnableDisableList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonCinematicSecondarySceneOpsEnableDisableList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		NonCinematicSecondarySceneOpsEnableDisableListUnion NonCinematicSecondarySceneOpsEnableDisableList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DIGameStatesAsset: 'SceneOpAssetsInterfaceGameStatesAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ISceneOpAssetsInterfaceGameStatesAsset? DIGameStatesAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExperimentalSceneOpsDisableList: 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAssetListAsset? ExperimentalSceneOpsDisableList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GDASceneOpsEnableDisableList: 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAssetListAsset? GDASceneOpsEnableDisableList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
