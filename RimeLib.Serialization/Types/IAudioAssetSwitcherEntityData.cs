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
	/// AudioAssetSwitcherEntityData, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IAudioAssetSwitcherEntityData :
		IAudioAssetEntityData
	{
		/// <summary>
		/// The type of AudioAssetSwitcherEntityData.Assets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ILegacyBaseSoundAsset?&gt;: 'LegacyBaseSoundAsset[]' from Beyond, Morrison.<br/>
		/// IList&lt;ISoundAsset?&gt;: 'SoundAsset[]' from Contact.<br/>
		/// </remarks>
		public union AssetsUnion(IList<ILegacyBaseSoundAsset?>, IList<ISoundAsset?>);

		/// <remarks>
		/// Assets: 'LegacyBaseSoundAsset[]' in Beyond, Morrison, 'SoundAsset[]' in Contact.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		AssetsUnion Assets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetIndex: 'Int32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		int AssetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
