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
	/// RetriggerGroup, declared in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1.<br/>
	/// </remarks>
	public interface IRetriggerGroup :
		IAudioGraphNodePortGroup
	{
		/// <remarks>
		/// TriggerOut: 'AudioGraphNodePort' in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Morrison, PVZGW1, none in NFS12.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Beyond, Contact, DAI, Morrison, NFS12, PVZGW1.<br/>
		/// </remarks>
		IAudioGraphNodePort TriggerOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
