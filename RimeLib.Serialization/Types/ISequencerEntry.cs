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
	/// SequencerEntry, declared in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface ISequencerEntry :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// Event: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Event
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Delay: 'AudioGraphNodePort' in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Havana, Jupiter, Morrison, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Excalibur, Genesis, Havana, Jupiter, Morrison, NFS12, PVZGW2, PVZGW3, Roboto.<br/>
		/// </remarks>
		IAudioGraphNodePort Delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
