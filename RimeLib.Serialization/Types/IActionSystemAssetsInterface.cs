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
	/// ActionSystemAssetsInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IActionSystemAssetsInterface :
		IAntAsset
	{
		/// <summary>
		/// The type of ActionSystemAssetsInterface.GameStateAssetsList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union GameStateAssetsListUnion(Void, IAssetListAsset?);

		/// <remarks>
		/// PlayerBlipSceneOp: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? PlayerBlipSceneOp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GSClock: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? GSClock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateAssetsIndices: 'ActionSystemAssetsInterfaceConsts' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IActionSystemAssetsInterfaceConsts? GameStateAssetsIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateAssetsList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		GameStateAssetsListUnion GameStateAssetsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ATFootplantRigOpAsset: 'ATFPlantRigOpAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IATFPlantRigOpAsset? ATFootplantRigOpAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GDASceneOpAsset: 'GDACaptureMarkerPoseSceneOpAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IGDACaptureMarkerPoseSceneOpAsset? GDASceneOpAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DIGameStatesAsset: 'ActionSystemAssetsInterfaceGameStatesAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IActionSystemAssetsInterfaceGameStatesAsset? DIGameStatesAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
