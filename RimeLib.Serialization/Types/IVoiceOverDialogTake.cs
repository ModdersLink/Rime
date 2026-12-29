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
	/// VoiceOverDialogTake, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IVoiceOverDialogTake
	{
		/// <summary>
		/// The type of VoiceOverDialogTake.Wave, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedWaveAsset?: 'LocalizedWaveAsset' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, PVZGW3, Roboto.<br/>
		/// ISoundWaveAssetBase?: 'SoundWaveAssetBase' from Casablanca, Incom, Walrus.<br/>
		/// ISoundWaveAsset?: 'SoundWaveAsset' from Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union WaveUnion(ILocalizedWaveAsset?, ISoundWaveAssetBase?, ISoundWaveAsset?, IDataContainer?);

		/// <remarks>
		/// Wave: 'LocalizedWaveAsset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Kingston, PVZGW3, Roboto, 'SoundWaveAssetBase' in Casablanca, Incom, Walrus, 'SoundWaveAsset' in Contact, DAI, Genesis, Havana, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		WaveUnion Wave
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Meta: 'VoiceOverDialogTakeMeta' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: none in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		IVoiceOverDialogTakeMeta? Meta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProxyBank: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef ProxyBank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TakeSoundParameters: 'VoiceOverDialogTakeSoundParameter[]' in Havana, MOHW.<br/>
		/// Flags: none in Havana, MOHW.<br/>
		/// </remarks>
		IList<IVoiceOverDialogTakeSoundParameter> TakeSoundParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
