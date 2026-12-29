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
	/// PlayerKernelState, declared in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IPlayerKernelState
	{
		/// <remarks>
		/// RuntimeState: 'UInt64' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Excalibur, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		ulong RuntimeState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConcurrentPlayMax: 'UInt32' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Excalibur, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		uint ConcurrentPlayMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignalFormat: 'AudioSignalFormat' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Excalibur, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		AudioSignalFormat SignalFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResampleMode: 'ResampleKernelMode' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Excalibur, Kingston, Morrison, PVZGW3, Roboto.<br/>
		/// </remarks>
		ResampleKernelMode ResampleMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InsertMode: 'PlayerKernelInsertMode' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		PlayerKernelInsertMode InsertMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
