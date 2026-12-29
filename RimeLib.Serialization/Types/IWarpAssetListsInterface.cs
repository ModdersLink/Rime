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
	/// WarpAssetListsInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IWarpAssetListsInterface :
		IAntAsset
	{
		/// <summary>
		/// The type of WarpAssetListsInterface.PickUpBallWarpList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union PickUpBallWarpListUnion(Void, IAssetListAsset?);

		/// <remarks>
		/// PickUpBallWarpList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		PickUpBallWarpListUnion PickUpBallWarpList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
