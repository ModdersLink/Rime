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
	/// BinauralMasterNodeData, declared in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IBinauralMasterNodeData :
		ISoundBusData,
		IBusNodeData
	{
		/// <remarks>
		/// HrirSet: 'HeadRelatedImpulseResponseSetAsset' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: none in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IHeadRelatedImpulseResponseSetAsset? HrirSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		new IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBinauralProcessing: 'AudioGraphNodePort' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Casablanca, Incom, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort UseBinauralProcessing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalHrirSet: 'AudioGraphNodePort' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalHrirSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VuPlugin: 'SoundGraphPluginRef' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Beyond, Excalibur, Kingston, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison.<br/>
		/// </remarks>
		new ISoundGraphPluginRef VuPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BinauralMasterPlugin: 'SoundGraphPluginRef' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Casablanca, Incom, Roboto.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Beyond, Excalibur, Kingston, { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, Incom, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison, Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef BinauralMasterPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BinauralProcessChannelBasedAudio: 'Boolean' in Beyond, Casablanca, Incom, Kingston, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Incom, Kingston, Roboto.<br/>
		/// Default: false in Beyond, Casablanca, Incom, Kingston, Roboto.<br/>
		/// </remarks>
		bool BinauralProcessChannelBasedAudio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreHrtfSend: 'SoundBusData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ISoundBusData? PreHrtfSend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanarHrirSet: 'HeadRelatedImpulseResponseSetAsset' in Excalibur, Morrison.<br/>
		/// Flags: none in Excalibur, Morrison.<br/>
		/// </remarks>
		IHeadRelatedImpulseResponseSetAsset? PlanarHrirSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pan2DMaxChannels: 'AudioGraphNodePort' in Excalibur, Morrison.<br/>
		/// Flags: Blittable in Excalibur, Morrison.<br/>
		/// Default: { UnconnectedValue: 8.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Pan2DMaxChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalPlanarHrirSet: 'AudioGraphNodePort' in Excalibur, Morrison.<br/>
		/// Flags: Blittable in Excalibur, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalPlanarHrirSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FxSendAmplitude: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort FxSendAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanarBinauralMasterPlugin: 'SoundGraphPluginRef' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur.<br/>
		/// </remarks>
		ISoundGraphPluginRef PlanarBinauralMasterPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterFoldDownEquivalentMix: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float CenterFoldDownEquivalentMix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BinauralConvertPlugin: 'SoundGraphPluginRef' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison.<br/>
		/// </remarks>
		ISoundGraphPluginRef BinauralConvertPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
