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
	/// AudioAssetValidationEntityData, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IAudioAssetValidationEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of AudioAssetValidationEntityData.Asset, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Beyond, Morrison.<br/>
		/// ISoundAsset?: 'SoundAsset' from Contact.<br/>
		/// </remarks>
		public union AssetUnion(ILegacyBaseSoundAsset?, ISoundAsset?);

		/// <remarks>
		/// Asset: 'LegacyBaseSoundAsset' in Beyond, Morrison, 'SoundAsset' in Contact.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		AssetUnion Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
