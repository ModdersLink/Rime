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
	/// TempPlayerNodeState, declared in PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface ITempPlayerNodeState
	{
		/// <remarks>
		/// PlayerKernelState: 'PlayerKernelState' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { RuntimeState: 0, ConcurrentPlayMax: 0, SignalFormat: 0, InsertMode: 0, ResampleMode: 0 } in PVZGW3, { RuntimeState: 0, InsertMode: 0, SignalFormat: 0, ResampleMode: 0, ConcurrentPlayMax: 0 } in Roboto.<br/>
		/// </remarks>
		IPlayerKernelState PlayerKernelState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputFormat: 'AudioSignalFormat' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		AudioSignalFormat OutputFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
