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
	/// OctanePlayerNodeData, declared in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
	/// </remarks>
	public interface IOctanePlayerNodeData :
		IAudioGraphNodeData
	{
		/// <summary>
		/// The type of OctanePlayerNodeData.CrossFadeTime, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Casablanca, Contact, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// IAudioGraphNodePort: 'AudioGraphNodePort' from Excalibur.<br/>
		/// </remarks>
		public union CrossFadeTimeUnion(float, IAudioGraphNodePort);

		/// <summary>
		/// The type of OctanePlayerNodeData.PitchSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// IOutputNodeData?: 'OutputNodeData' from Casablanca, Contact, Genesis, Tunguska.<br/>
		/// IAudioGraphNodeData?: 'AudioGraphNodeData' from Excalibur, Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		public union PitchSourceUnion(IOutputNodeData?, IAudioGraphNodeData?);

		/// <remarks>
		/// ExternalAsset: 'AudioGraphNodePort' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort ExternalAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trigger: 'AudioGraphNodePort' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort Trigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Release: 'AudioGraphNodePort' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort Release
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gain: 'AudioGraphNodePort' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Excalibur, Genesis, Roboto, Tunguska, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Gain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'AudioGraphNodePort' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Excalibur, Genesis, Roboto, Tunguska, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rpm: 'AudioGraphNodePort' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Excalibur, Genesis, Roboto, Tunguska, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Glacier, Kingston.<br/>
		/// </remarks>
		IAudioGraphNodePort Rpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemapMinimumRpm: 'AudioGraphNodePort' in Casablanca, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort RemapMinimumRpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemapMaximumRpm: 'AudioGraphNodePort' in Casablanca, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort RemapMaximumRpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumRpm: 'AudioGraphNodePort' in Casablanca, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort MinimumRpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumRpm: 'AudioGraphNodePort' in Casablanca, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Casablanca, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IAudioGraphNodePort MaximumRpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'OctaneAsset' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: none in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		IOctaneAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayMode: 'OctanePlayerPlayMode' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Excalibur, Genesis, Kingston, Roboto, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		OctanePlayerPlayMode PlayMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowSizeLowRpm: 'Int32' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Excalibur, Genesis, Kingston, Roboto, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		int WindowSizeLowRpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowSizeHighRpm: 'Int32' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Excalibur, Genesis, Kingston, Roboto, Tunguska, Blittable in Glacier.<br/>
		/// Default: 5 in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		int WindowSizeHighRpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Voice1Gain: 'Float32' in Casablanca, Contact, Genesis, Roboto, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Roboto, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Contact, Genesis, Roboto, Tunguska.<br/>
		/// </remarks>
		float Voice1Gain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Voice2Gain: 'Float32' in Casablanca, Contact, Genesis, Roboto, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Roboto, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Contact, Genesis, Roboto, Tunguska.<br/>
		/// </remarks>
		float Voice2Gain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossFadeType: 'OctanePlayerCrossFadeType' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Excalibur, Genesis, Kingston, Roboto, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		OctanePlayerCrossFadeType CrossFadeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossFadeTime: 'Float32' in Casablanca, Contact, Genesis, Glacier, Kingston, Roboto, Tunguska, 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Kingston, Roboto, Tunguska, Blittable in Excalibur, Glacier.<br/>
		/// Default: 10.0 in Casablanca, Contact, Genesis, Glacier, Kingston, Roboto, Tunguska, { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		CrossFadeTimeUnion CrossFadeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossFadeTimeRandomization: 'Float32' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Excalibur, Genesis, Kingston, Roboto, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		float CrossFadeTimeRandomization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrossFadeTimeUnits: 'OctanePlayerTimeUnits' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Excalibur, Genesis, Kingston, Roboto, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		OctanePlayerTimeUnits CrossFadeTimeUnits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSource: 'OutputNodeData' in Casablanca, Contact, Genesis, Tunguska, 'AudioGraphNodeData' in Excalibur, Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// </remarks>
		PitchSourceUnion PitchSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OctanePlayerNodeDebug: 'OctanePlayerNodeDebugData' in Casablanca, Excalibur, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Excalibur, Glacier, Kingston.<br/>
		/// </remarks>
		IOctanePlayerNodeDebugData? OctanePlayerNodeDebug
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shuffled: 'Boolean' in Casablanca, Contact, Genesis, Roboto, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Roboto, Tunguska.<br/>
		/// Default: false in Casablanca, Contact, Genesis, Roboto, Tunguska.<br/>
		/// </remarks>
		bool Shuffled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OctanePlugin: 'SoundGraphPluginRef' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, Contact, Genesis, Tunguska, { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur, Glacier, Kingston, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef OctanePlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResamplePlugin: 'SoundGraphPluginRef' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, Contact, Genesis, Tunguska, { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur, Glacier, Kingston, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef ResamplePlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GainPlugin: 'SoundGraphPluginRef' in Casablanca, Contact, Excalibur, Genesis, Glacier, Kingston, Roboto, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Roboto, Blittable in Contact, Excalibur, Genesis, Glacier, Kingston, Tunguska.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Casablanca, Contact, Genesis, Tunguska, { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur, Glacier, Kingston, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef GainPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelMode: 'AudioGraphNodePort' in Excalibur, Glacier, Kingston, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Glacier, Kingston, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort ChannelMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrainSize: 'AudioGraphNodePort' in Excalibur, Glacier.<br/>
		/// Flags: Blittable in Excalibur, Glacier.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, { UnconnectedValue: 1.0, ValueIndex: 0, IsConnected: false } in Glacier.<br/>
		/// </remarks>
		IAudioGraphNodePort GrainSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoiseVoiceCount: 'OctanePlayerNoiseVoiceCount' in Excalibur, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Kingston, Blittable in Glacier.<br/>
		/// Default: 0 in Excalibur, Glacier, Kingston.<br/>
		/// </remarks>
		OctanePlayerNoiseVoiceCount NoiseVoiceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShuffleMode: 'OctanePlayerShuffleMode' in Excalibur, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Kingston, Blittable in Glacier.<br/>
		/// Default: 1 in Excalibur, Glacier, Kingston.<br/>
		/// </remarks>
		OctanePlayerShuffleMode ShuffleMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowSize: 'Int32' in Excalibur, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Blittable in Glacier.<br/>
		/// Default: 0 in Excalibur, Glacier.<br/>
		/// </remarks>
		int WindowSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
