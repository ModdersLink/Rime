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
	/// AmbisonicPannerNodeData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IAmbisonicPannerNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// In: 'AudioGraphNodePort' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Azimuth: 'AudioGraphNodePort' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort Azimuth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Elevation: 'AudioGraphNodePort' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort Elevation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelFormat: 'AmbisonicChannelFormat' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 4 in Whiteshark.<br/>
		/// </remarks>
		AmbisonicChannelFormat ChannelFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Whiteshark.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
