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
	/// VoipSettings, declared in Beyond, Contact, Genesis, Incom, PVZGW2, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Genesis, Incom, PVZGW2, Roboto.<br/>
	/// Default of SystemSettings.Name: "DirtyVoip" in Contact, Genesis, PVZGW2.<br/>
	/// </remarks>
	public interface IVoipSettings :
		ISystemSettings
	{
		/// <remarks>
		/// HeadsetReenumerateFrequency: 'Int32' in Beyond, Contact, Genesis, Incom, PVZGW2, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Genesis, Incom, PVZGW2, Roboto.<br/>
		/// Default: 100 in Beyond, Contact, Genesis, Incom, PVZGW2, Roboto.<br/>
		/// </remarks>
		int HeadsetReenumerateFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PcCodec: 'PCCodec' in Beyond, Contact, Genesis, Incom, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Genesis, Incom, PVZGW2.<br/>
		/// Default: 1 in Beyond, 0 in Contact, Genesis, Incom, PVZGW2.<br/>
		/// </remarks>
		PCCodec PcCodec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Xb1SpeechToTextPosition: 'Xb1DefaultTextUIPosition' in Incom, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Roboto.<br/>
		/// Default: 2 in Incom, Roboto.<br/>
		/// </remarks>
		Xb1DefaultTextUIPosition Xb1SpeechToTextPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultVoiceForTTS: 'Boolean' in Incom, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Roboto.<br/>
		/// Default: false in Incom, Roboto.<br/>
		/// </remarks>
		bool UseDefaultVoiceForTTS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDefaultUIForSTT: 'Boolean' in Incom, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Roboto.<br/>
		/// Default: false in Incom, Roboto.<br/>
		/// </remarks>
		bool UseDefaultUIForSTT
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoipCodec: 'VoipCodec' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 1 in Roboto.<br/>
		/// </remarks>
		VoipCodec VoipCodec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
