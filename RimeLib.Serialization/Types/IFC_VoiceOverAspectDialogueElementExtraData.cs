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
	/// FC_VoiceOverAspectDialogueElementExtraData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_VoiceOverAspectDialogueElementExtraData :
		IFC_AspectExtraData
	{
		/// <remarks>
		/// VOPlayback: 'LegacyBaseSoundAsset' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ILegacyBaseSoundAsset? VOPlayback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VOGain: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float VOGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
