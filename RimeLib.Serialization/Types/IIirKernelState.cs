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
	/// IirKernelState, declared in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IIirKernelState
	{
		/// <remarks>
		/// ChannelHistory: 'IirKernelHistory[]' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IIirKernelHistory> ChannelHistory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Coefficients: 'IirKernelCoefficients' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Excalibur, Kingston, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { B3: 0.0, A4: 0.0, A1: 0.0, B2: 0.0, B0: 1.0, B4: 0.0, A2: 0.0, A3: 0.0, B1: 0.0 } in Beyond, Excalibur, Kingston, Talladega, { B3: 0.0, B4: 0.0, B2: 0.0, B0: 1.0, A2: 0.0, A4: 0.0, A3: 0.0, B1: 0.0, A1: 0.0 } in Morrison, { A2: 0.0, A3: 0.0, B2: 0.0, A1: 0.0, A4: 0.0, B0: 1.0, B1: 0.0, B3: 0.0, B4: 0.0 } in PVZGW3, { B2: 0.0, B1: 0.0, A3: 0.0, A2: 0.0, B0: 1.0, B4: 0.0, A4: 0.0, B3: 0.0, A1: 0.0 } in Roboto.<br/>
		/// </remarks>
		IIirKernelCoefficients Coefficients
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsProcessing: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		bool IsProcessing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOn: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool IsOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
