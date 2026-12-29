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
	/// EventCombinerEntry, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IEventCombinerEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// In: 'AudioGraphNodePort' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
