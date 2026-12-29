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
	/// SignalGeneratorNodeData, declared in Excalibur, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Morrison, Roboto.<br/>
	/// </remarks>
	public interface ISignalGeneratorNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stop: 'AudioGraphNodePort' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Stop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Start: 'AudioGraphNodePort' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Frequency: 'AudioGraphNodePort' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Frequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'SignalGeneratorMode' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		SignalGeneratorMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Morrison, Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
