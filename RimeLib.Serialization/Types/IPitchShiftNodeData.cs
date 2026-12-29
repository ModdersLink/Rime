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
	/// PitchShiftNodeData, declared in Excalibur, Genesis, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IPitchShiftNodeData :
		IAudioGraphNodeData
	{
		/// <summary>
		/// The type of PitchShiftNodeData.PitchSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioGraphNodeData?: 'AudioGraphNodeData' from Excalibur, Morrison, Roboto.<br/>
		/// IOutputNodeData?: 'OutputNodeData' from Genesis.<br/>
		/// </remarks>
		public union PitchSourceUnion(IAudioGraphNodeData?, IOutputNodeData?);

		/// <remarks>
		/// PitchSource: 'AudioGraphNodeData' in Excalibur, Morrison, Roboto, 'OutputNodeData' in Genesis.<br/>
		/// Flags: none in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		PitchSourceUnion PitchSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DelayTime: 'AudioGraphNodePort' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort DelayTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'AudioGraphNodePort' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Feedback: 'AudioGraphNodePort' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Feedback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackingAccuracy: 'PitchShiftTrackingAccuracy' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 1 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		PitchShiftTrackingAccuracy TrackingAccuracy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindowSize: 'PitchShiftWindowSize' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 2 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		PitchShiftWindowSize WindowSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDelayTime: 'Float32' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		float MaxDelayTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiChannelMode: 'PitchShiftMultiChannelMode' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 1 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		PitchShiftMultiChannelMode MultiChannelMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResampleQuality: 'PitchShiftResampleQuality' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// </remarks>
		PitchShiftResampleQuality ResampleQuality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in Excalibur, Genesis, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur, { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Genesis, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison, Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
