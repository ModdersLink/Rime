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
	/// MultiTapParamDelayEntry, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IMultiTapParamDelayEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// DelayIndex: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort DelayIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tap: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort Tap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
