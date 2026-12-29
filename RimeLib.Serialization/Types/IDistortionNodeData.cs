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
	/// DistortionNodeData, declared in Excalibur, Genesis, Jupiter, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
	/// </remarks>
	public interface IDistortionNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// In: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Distortion: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Distortion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistortionType: 'AudioGraphNodePort' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort DistortionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoudnessCompensationReferenceGain: 'Int32' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison, Roboto.<br/>
		/// Default: -30 in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		int LoudnessCompensationReferenceGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in Excalibur, Genesis, Jupiter, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur, { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Genesis, Jupiter, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison, Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableLoudnessCompensation: 'Boolean' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison, Roboto.<br/>
		/// Default: true in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		bool EnableLoudnessCompensation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
