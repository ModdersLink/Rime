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
	/// LoudnessKernelState, declared in Beyond, Excalibur, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison.<br/>
	/// </remarks>
	public interface ILoudnessKernelState
	{
		/// <remarks>
		/// RmsStateMomentary: 'RmsKernelState' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { OutputBlock: { RootMeanSquares: null, SummedSquares: null, MeanSquares: null, MaximumRootMeanSquares: null, FinalChannelCount: 0, SampleCount: 0 }, OverflowAccumulationBlock: { SummedSquares: null, SampleCounts: null }, AccumulationBlocks: null, BlockSampleCount: 0 } in Beyond, Excalibur, Kingston, { OutputBlock: { RootMeanSquares: null, MeanSquares: null, MaximumRootMeanSquares: null, SummedSquares: null, FinalChannelCount: 0, SampleCount: 0 }, OverflowAccumulationBlock: { SampleCounts: null, SummedSquares: null }, AccumulationBlocks: null, BlockSampleCount: 0 } in Morrison.<br/>
		/// </remarks>
		IRmsKernelState RmsStateMomentary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RmsStateShortTerm: 'RmsKernelState' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { OutputBlock: { RootMeanSquares: null, SummedSquares: null, MeanSquares: null, MaximumRootMeanSquares: null, FinalChannelCount: 0, SampleCount: 0 }, OverflowAccumulationBlock: { SummedSquares: null, SampleCounts: null }, AccumulationBlocks: null, BlockSampleCount: 0 } in Beyond, Excalibur, Kingston, { OutputBlock: { RootMeanSquares: null, MeanSquares: null, MaximumRootMeanSquares: null, SummedSquares: null, FinalChannelCount: 0, SampleCount: 0 }, OverflowAccumulationBlock: { SampleCounts: null, SummedSquares: null }, AccumulationBlocks: null, BlockSampleCount: 0 } in Morrison.<br/>
		/// </remarks>
		IRmsKernelState RmsStateShortTerm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stage2FilterState: 'IirKernelState' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { ChannelHistory: null, Coefficients: { B3: 0.0, A4: 0.0, A1: 0.0, B2: 0.0, B0: 1.0, B4: 0.0, A2: 0.0, A3: 0.0, B1: 0.0 }, IsProcessing: false, IsOn: false } in Beyond, Excalibur, Kingston, { ChannelHistory: null, Coefficients: { B3: 0.0, B4: 0.0, B2: 0.0, B0: 1.0, A2: 0.0, A4: 0.0, A3: 0.0, B1: 0.0, A1: 0.0 }, IsProcessing: false, IsOn: false } in Morrison.<br/>
		/// </remarks>
		IIirKernelState Stage2FilterState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stage1FilterState: 'IirKernelState' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { ChannelHistory: null, Coefficients: { B3: 0.0, A4: 0.0, A1: 0.0, B2: 0.0, B0: 1.0, B4: 0.0, A2: 0.0, A3: 0.0, B1: 0.0 }, IsProcessing: false, IsOn: false } in Beyond, Excalibur, Kingston, { ChannelHistory: null, Coefficients: { B3: 0.0, B4: 0.0, B2: 0.0, B0: 1.0, A2: 0.0, A4: 0.0, A3: 0.0, B1: 0.0, A1: 0.0 }, IsProcessing: false, IsOn: false } in Morrison.<br/>
		/// </remarks>
		IIirKernelState Stage1FilterState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HistoryBlocks: 'UInt64' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		ulong HistoryBlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockHistoryCountMax: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint BlockHistoryCountMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntegrationTime: 'Float32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		float IntegrationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockHistoryCount: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint BlockHistoryCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelCountMax: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint ChannelCountMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockHistoryWriteIndex: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint BlockHistoryWriteIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoudnessBlockSamplesMaxMomentary: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint LoudnessBlockSamplesMaxMomentary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignalFormat: 'AudioSignalFormat' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		AudioSignalFormat SignalFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MomentaryLoudness: 'Float32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		float MomentaryLoudness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntegratedLoudness: 'Float32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		float IntegratedLoudness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumShortTermLoudness: 'Float32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		float MaximumShortTermLoudness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumMomentaryLoudness: 'Float32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		float MaximumMomentaryLoudness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverlappedBlocksMomentary: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint OverlappedBlocksMomentary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoudnessBlockSamplesMaxShortTerm: 'UInt32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		uint LoudnessBlockSamplesMaxShortTerm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShortTermLoudness: 'Float32' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		float ShortTermLoudness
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
	}
}
