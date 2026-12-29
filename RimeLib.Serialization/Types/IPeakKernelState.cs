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
	/// PeakKernelState, declared in Beyond, Excalibur, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IPeakKernelState
	{
		/// <remarks>
		/// FilterPhase3State: 'FirKernelState' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { ChannelHistory: null, Coefficients: { ReverseValues: null }, Order: 64, IsProcessing: false, IsOn: false } in Beyond, Excalibur, Kingston, { Coefficients: { ReverseValues: null }, ChannelHistory: null, Order: 64, IsOn: false, IsProcessing: false } in Morrison.<br/>
		/// </remarks>
		IFirKernelState FilterPhase3State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterPhase2State: 'FirKernelState' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { ChannelHistory: null, Coefficients: { ReverseValues: null }, Order: 64, IsProcessing: false, IsOn: false } in Beyond, Excalibur, Kingston, { Coefficients: { ReverseValues: null }, ChannelHistory: null, Order: 64, IsOn: false, IsProcessing: false } in Morrison.<br/>
		/// </remarks>
		IFirKernelState FilterPhase2State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterPhase0State: 'FirKernelState' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { ChannelHistory: null, Coefficients: { ReverseValues: null }, Order: 64, IsProcessing: false, IsOn: false } in Beyond, Excalibur, Kingston, { Coefficients: { ReverseValues: null }, ChannelHistory: null, Order: 64, IsOn: false, IsProcessing: false } in Morrison.<br/>
		/// </remarks>
		IFirKernelState FilterPhase0State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Outputs: 'PeakOutputs' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { WindowedPeaks: null, MaximumPeaks: null, FinalChannelCount: 0, SampleCount: 0 } in Beyond, Excalibur, Kingston, { MaximumPeaks: null, WindowedPeaks: null, FinalChannelCount: 0, SampleCount: 0 } in Morrison.<br/>
		/// </remarks>
		IPeakOutputs Outputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterPhase1State: 'FirKernelState' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { ChannelHistory: null, Coefficients: { ReverseValues: null }, Order: 64, IsProcessing: false, IsOn: false } in Beyond, Excalibur, Kingston, { Coefficients: { ReverseValues: null }, ChannelHistory: null, Order: 64, IsOn: false, IsProcessing: false } in Morrison.<br/>
		/// </remarks>
		IFirKernelState FilterPhase1State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverflowPeakAccumulationBlock: 'PeakAccumulationBlock' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { WindowedPeaks: null, SampleCounts: null } in Beyond, Excalibur, Kingston, { SampleCounts: null, WindowedPeaks: null } in Morrison.<br/>
		/// </remarks>
		IPeakAccumulationBlock OverflowPeakAccumulationBlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeakAccumulationBlocks: 'PeakAccumulationBlock[]' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		IList<IPeakAccumulationBlock> PeakAccumulationBlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TruePeakFilterOrder: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 67 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint TruePeakFilterOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockSampleCount: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint BlockSampleCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PolyPhaseFilterOrder: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 16 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint PolyPhaseFilterOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SampleRate: 'Float32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		float SampleRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTruePeak: 'Boolean' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: true in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		bool EnableTruePeak
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
