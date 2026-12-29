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
	/// BasicOutputNodeData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBasicOutputNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// MixGroup: 'MixGroup' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IMixGroup? MixGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainSend: 'SoundBusData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ISoundBusData? MainSend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalSends: 'AdditionalSendData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IAdditionalSendData?> AdditionalSends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string OutputName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VuRmsAmplitude: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort VuRmsAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BypassHeadroom: 'AudioGraphNodePort' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort BypassHeadroom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputNameHash: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint OutputNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gain: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float Gain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainSendPlugin: 'SoundGraphPluginRef' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison.<br/>
		/// </remarks>
		ISoundGraphPluginRef MainSendPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VuPlugin: 'SoundGraphPluginRef' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison.<br/>
		/// </remarks>
		ISoundGraphPluginRef VuPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Solo: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool Solo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
