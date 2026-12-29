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
	/// CrossTalkCancellationNodeData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ICrossTalkCancellationNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// IrAssetR: 'ZeroLatencyImpulseResponseAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IZeroLatencyImpulseResponseAsset? IrAssetR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IrAssetL: 'ZeroLatencyImpulseResponseAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IZeroLatencyImpulseResponseAsset? IrAssetL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BinauralSourceNodes: 'AudioGraphNodeData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IAudioGraphNodeData?> BinauralSourceNodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalIrAssetR: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalIrAssetR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalIrAssetL: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalIrAssetL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxIrLength: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float MaxIrLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IrRPlugin: 'SoundGraphPluginRef' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur.<br/>
		/// </remarks>
		ISoundGraphPluginRef IrRPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IrLPlugin: 'SoundGraphPluginRef' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur.<br/>
		/// </remarks>
		ISoundGraphPluginRef IrLPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiChannelGainPlugin: 'SoundGraphPluginRef' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur.<br/>
		/// </remarks>
		ISoundGraphPluginRef MultiChannelGainPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
