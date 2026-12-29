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
	/// PASceneOpAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IPASceneOpAsset :
		ISceneOpAsset
	{
		/// <summary>
		/// The type of PASceneOpAsset.AttitudeAssetList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union AttitudeAssetListUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of PASceneOpAsset.PA2AssetList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union PA2AssetListUnion(Void, IAssetListAsset?);

		/// <remarks>
		/// AttitudeAssetList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		AttitudeAssetListUnion AttitudeAssetList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PA2AssetList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		PA2AssetListUnion PA2AssetList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EyeTagTargetOverrideID: 'IntegerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IIntegerAsset? EyeTagTargetOverrideID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePerActor: 'BoolAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBoolAsset? EnablePerActor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallOffset: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? BallOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultLookAt: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? DefaultLookAt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTouchLookAt: 'BoolAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBoolAsset? EnableTouchLookAt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePAprev: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool EnablePAprev
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlinkType: 'GameStateEnumerationAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IGameStateEnumerationAsset? BlinkType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
