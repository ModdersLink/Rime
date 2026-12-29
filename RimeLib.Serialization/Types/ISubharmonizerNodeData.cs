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
	/// SubharmonizerNodeData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface ISubharmonizerNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// In: 'AudioGraphNodePort' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interval: 'AudioGraphNodePort' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Jupiter.<br/>
		/// </remarks>
		IAudioGraphNodePort Interval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Plugin: 'SoundGraphPluginRef' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { IsValid: false, VoiceIndex: 0, PluginIndex: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		ISoundGraphPluginRef Plugin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
