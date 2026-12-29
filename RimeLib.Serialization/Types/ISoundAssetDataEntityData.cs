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
	/// SoundAssetDataEntityData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ISoundAssetDataEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of SoundAssetDataEntityData.SoundAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ISoundAsset?&gt;: 'SoundAsset[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;ILegacyBaseSoundAsset?&gt;: 'LegacyBaseSoundAsset[]' from Glacier, Kingston.<br/>
		/// </remarks>
		public union SoundAssetsUnion(IList<ISoundAsset?>, IList<ILegacyBaseSoundAsset?>);

		/// <remarks>
		/// SoundAssets: 'SoundAsset[]' in Casablanca, Incom, Walrus, 'LegacyBaseSoundAsset[]' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		SoundAssetsUnion SoundAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataAssets: 'SoundDataAsset[]' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ISoundDataAsset?> DataAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
