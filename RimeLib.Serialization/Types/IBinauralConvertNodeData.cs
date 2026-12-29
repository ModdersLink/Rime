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
	/// BinauralConvertNodeData, declared in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IBinauralConvertNodeData :
		IAudioGraphNodeData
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
		/// In: 'AudioGraphNodePort' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Casablanca, Incom, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Blittable | Homogeneous in Casablanca, Incom, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Casablanca, Excalibur, Incom, Kingston, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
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
		/// BinauralMasterPlugin: 'SoundGraphPluginRef' in Beyond, Casablanca, Excalibur, Incom, Kingston, Roboto.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Blittable | Homogeneous in Casablanca, Incom, Roboto.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Beyond, Excalibur, Kingston, { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, Incom, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef BinauralMasterPlugin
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
