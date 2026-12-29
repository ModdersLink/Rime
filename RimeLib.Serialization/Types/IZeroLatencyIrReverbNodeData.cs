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
	/// ZeroLatencyIrReverbNodeData, declared in Beyond, Excalibur, Kingston, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IZeroLatencyIrReverbNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Amplitude0: 'AudioGraphNodePort' in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Kingston, Roboto, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reverb1: 'AudioGraphNodePort' in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Reverb1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reverb0: 'AudioGraphNodePort' in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Reverb0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amplitude1: 'AudioGraphNodePort' in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Kingston, Roboto, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputChannelCount: 'ZeroLatencyIrReverbOutputChannelCount' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		ZeroLatencyIrReverbOutputChannelCount OutputChannelCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxReverbLength: 'Float32' in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		float MaxReverbLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReverbPlugin: 'SoundGraphPluginRef' in Beyond, Excalibur, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Beyond, Excalibur, Kingston, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison, Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef ReverbPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearSignalHistory: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort ClearSignalHistory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputAmplitude: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort InputAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassthroughAmplitude: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort PassthroughAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
