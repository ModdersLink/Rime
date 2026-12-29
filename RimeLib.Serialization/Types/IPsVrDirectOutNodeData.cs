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
	/// PsVrDirectOutNodeData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IPsVrDirectOutNodeData :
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
		/// AmplitudeOut: 'AudioGraphNodePort' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort AmplitudeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmplitudeThru: 'AudioGraphNodePort' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort AmplitudeThru
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmplitudeOutTvMixBoost: 'Float32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0.35 in Whiteshark.<br/>
		/// </remarks>
		float AmplitudeOutTvMixBoost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Thru: 'AudioGraphNodePort' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort Thru
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadphonesConnected: 'AudioGraphNodePort' in Whiteshark.<br/>
		/// Flags: Blittable in Whiteshark.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Whiteshark.<br/>
		/// </remarks>
		IAudioGraphNodePort HeadphonesConnected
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
