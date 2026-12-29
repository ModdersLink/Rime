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
	/// RetriggerEntry, declared in Havana, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IRetriggerEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// TriggerOut: 'AudioGraphNodePort' in Havana, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Havana, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort TriggerOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
