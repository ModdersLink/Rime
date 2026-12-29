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
	/// AmplitudeEntry, declared in Excalibur, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Morrison.<br/>
	/// </remarks>
	public interface IAmplitudeEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// Amplitude: 'AudioGraphNodePort' in Excalibur, Morrison.<br/>
		/// Flags: Blittable in Excalibur, Morrison.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Morrison.<br/>
		/// </remarks>
		IAudioGraphNodePort Amplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
