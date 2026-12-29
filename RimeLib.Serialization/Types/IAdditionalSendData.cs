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
	/// AdditionalSendData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IAdditionalSendData :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// Send: 'SoundBusData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ISoundBusData? Send
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendPlugin: 'SoundGraphPluginRef' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison.<br/>
		/// </remarks>
		ISoundGraphPluginRef SendPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
