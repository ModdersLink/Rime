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
	/// AudioAssetEntityData, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IAudioAssetEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of AudioAssetEntityData.Sound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from Beyond, Morrison.<br/>
		/// ISoundAsset?: 'SoundAsset' from Contact.<br/>
		/// </remarks>
		public union SoundUnion(ILegacyBaseSoundAsset?, ISoundAsset?);

		/// <remarks>
		/// Sound: 'LegacyBaseSoundAsset' in Beyond, Morrison, 'SoundAsset' in Contact.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		SoundUnion Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
