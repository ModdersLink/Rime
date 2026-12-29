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
	/// NarPlanarOutputNodeData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INarPlanarOutputNodeData :
		IAudioGraphNodeData
	{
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
		/// ChannelCountOverride: 'AudioGraphNodePort' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur.<br/>
		/// </remarks>
		IAudioGraphNodePort ChannelCountOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputPlugin: 'SoundGraphPluginRef' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur.<br/>
		/// </remarks>
		ISoundGraphPluginRef OutputPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VuPlugin: 'SoundGraphPluginRef' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { PluginIndex: 0, IsValid: false, VoiceIndex: 0 } in Excalibur.<br/>
		/// </remarks>
		ISoundGraphPluginRef VuPlugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
