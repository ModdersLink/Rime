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
	/// SoundSubPatchConfigurationAsset, declared in Beyond, Excalibur, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Kingston, Morrison.<br/>
	/// </remarks>
	public interface ISoundSubPatchConfigurationAsset :
		IAssetWithMetadata,
		IAsset
	{
		/// <remarks>
		/// SoundSubPatch: 'SoundSubPatchAsset' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		ISoundSubPatchAsset? SoundSubPatch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfigurationBlock: 'AudioPatchStateConfigurationBlock' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IAudioPatchStateConfigurationBlock? ConfigurationBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
