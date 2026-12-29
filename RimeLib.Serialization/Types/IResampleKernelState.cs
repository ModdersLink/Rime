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
	/// ResampleKernelState, declared in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IResampleKernelState
	{
		/// <remarks>
		/// BiquadLowPassState: 'IirKernelState' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { ChannelHistory: null, Coefficients: { B3: 0.0, A4: 0.0, A1: 0.0, B2: 0.0, B0: 1.0, B4: 0.0, A2: 0.0, A3: 0.0, B1: 0.0 }, IsProcessing: false, IsOn: false } in Beyond, Excalibur, Kingston, Talladega, { ChannelHistory: null, Coefficients: { B3: 0.0, B4: 0.0, B2: 0.0, B0: 1.0, A2: 0.0, A4: 0.0, A3: 0.0, B1: 0.0, A1: 0.0 }, IsProcessing: false, IsOn: false } in Morrison, { ChannelHistory: null, Coefficients: { A2: 0.0, A3: 0.0, B2: 0.0, A1: 0.0, A4: 0.0, B0: 1.0, B1: 0.0, B3: 0.0, B4: 0.0 }, IsOn: false } in PVZGW3, { ChannelHistory: null, Coefficients: { B2: 0.0, B1: 0.0, A3: 0.0, A2: 0.0, B0: 1.0, B4: 0.0, A4: 0.0, B3: 0.0, A1: 0.0 }, IsOn: false } in Roboto.<br/>
		/// </remarks>
		IIirKernelState BiquadLowPassState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpState: 'InterpolateKernelState' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { ChannelHistory: null, BaseState: { TimeIncrement: 0, SourceIndex: 0, Time: 0 }, IsEndOfAsset: false } in Beyond, Excalibur, Kingston, Talladega, { ChannelHistory: null, BaseState: { TimeIncrement: 0, Time: 0, SourceIndex: 0 }, IsEndOfAsset: false } in Morrison, Roboto, { ChannelHistory: null, BaseState: { SourceIndex: 0, Time: 0, TimeIncrement: 0 }, IsEndOfAsset: false } in PVZGW3.<br/>
		/// </remarks>
		IInterpolateKernelState InterpState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'ResampleKernelMode' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		ResampleKernelMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpHistoryCount: 'UInt32' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		uint InterpHistoryCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalizedCutoffFrequency: 'Float32' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 96000.0 in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float NormalizedCutoffFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PassCoeffsToFilter: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool PassCoeffsToFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnabled: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool IsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDone: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool IsDone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DoStop: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool DoStop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpSample: 'Boolean' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool UpSample
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
