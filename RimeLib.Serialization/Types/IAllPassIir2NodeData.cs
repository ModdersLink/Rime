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
	/// AllPassIir2NodeData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IAllPassIir2NodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Frequency: 'AudioGraphNodePort' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Frequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bandwidth: 'AudioGraphNodePort' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Bandwidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur, { PluginIndex: 0, VoiceIndex: 0, IsValid: false } in Roboto.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
