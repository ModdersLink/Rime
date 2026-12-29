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
	/// InterpolateKernelState, declared in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IInterpolateKernelState
	{
		/// <remarks>
		/// ChannelHistory: 'InterpolateKernelHistory[]' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IInterpolateKernelHistory> ChannelHistory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseState: 'InterpolateKernelBaseState' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { TimeIncrement: 0, SourceIndex: 0, Time: 0 } in Beyond, Excalibur, Kingston, Talladega, { TimeIncrement: 0, Time: 0, SourceIndex: 0 } in Morrison, Roboto, { SourceIndex: 0, Time: 0, TimeIncrement: 0 } in PVZGW3.<br/>
		/// </remarks>
		IInterpolateKernelBaseState BaseState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEndOfAsset: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool IsEndOfAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
