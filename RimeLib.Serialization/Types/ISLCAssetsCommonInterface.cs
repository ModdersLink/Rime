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
	/// SLCAssetsCommonInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ISLCAssetsCommonInterface :
		IAntAsset
	{
		/// <summary>
		/// The type of SLCAssetsCommonInterface.StewardIdleController, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union StewardIdleControllerUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SLCAssetsCommonInterface.PoliceIdleController, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union PoliceIdleControllerUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SLCAssetsCommonInterface.SteadyCamIdleController, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union SteadyCamIdleControllerUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SLCAssetsCommonInterface.BallBoyIdleController, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union BallBoyIdleControllerUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SLCAssetsCommonInterface.PhotographerIdleController, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union PhotographerIdleControllerUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SLCAssetsCommonInterface.ShoulderCamIdleController, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union ShoulderCamIdleControllerUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of SLCAssetsCommonInterface.PhotographerMonoIdleController, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union PhotographerMonoIdleControllerUnion(Void, IAssetListAsset?);

		/// <remarks>
		/// StewardIdleController: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		StewardIdleControllerUnion StewardIdleController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PoliceIdleController: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		PoliceIdleControllerUnion PoliceIdleController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteadyCamIdleController: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		SteadyCamIdleControllerUnion SteadyCamIdleController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallBoyIdleController: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		BallBoyIdleControllerUnion BallBoyIdleController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhotographerIdleController: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		PhotographerIdleControllerUnion PhotographerIdleController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShoulderCamIdleController: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ShoulderCamIdleControllerUnion ShoulderCamIdleController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhotographerMonoIdleController: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		PhotographerMonoIdleControllerUnion PhotographerMonoIdleController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
