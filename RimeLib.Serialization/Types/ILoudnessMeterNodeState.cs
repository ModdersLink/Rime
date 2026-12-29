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
	/// LoudnessMeterNodeState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison, Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ILoudnessMeterNodeState
	{
		/// <remarks>
		/// LoudnessState: 'LoudnessKernelState' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: { RmsStateMomentary: { OutputBlock: { RootMeanSquares: null, SummedSquares: null, MeanSquares: null, MaximumRootMeanSquares: null, FinalChannelCount: 0, SampleCount: 0 }, OverflowAccumulationBlock: { SummedSquares: null, SampleCounts: null }, AccumulationBlocks: null, BlockSampleCount: 0 }, RmsStateShortTerm: { OutputBlock: { RootMeanSquares: null, SummedSquares: null, MeanSquares: null, MaximumRootMeanSquares: null, FinalChannelCount: 0, SampleCount: 0 }, OverflowAccumulationBlock: { SummedSquares: null, SampleCounts: null }, AccumulationBlocks: null, BlockSampleCount: 0 }, Stage2FilterState: { ChannelHistory: null, Coefficients: { B3: 0.0, A4: 0.0, A1: 0.0, B2: 0.0, B0: 1.0, B4: 0.0, A2: 0.0, A3: 0.0, B1: 0.0 }, IsProcessing: false, IsOn: false }, Stage1FilterState: { ChannelHistory: null, Coefficients: { B3: 0.0, A4: 0.0, A1: 0.0, B2: 0.0, B0: 1.0, B4: 0.0, A2: 0.0, A3: 0.0, B1: 0.0 }, IsProcessing: false, IsOn: false }, HistoryBlocks: 0, BlockHistoryCountMax: 0, IntegrationTime: 0.0, BlockHistoryCount: 0, ChannelCountMax: 0, BlockHistoryWriteIndex: 0, LoudnessBlockSamplesMaxMomentary: 0, SignalFormat: 0, MomentaryLoudness: 0.0, IntegratedLoudness: 0.0, MaximumShortTermLoudness: 0.0, MaximumMomentaryLoudness: 0.0, OverlappedBlocksMomentary: 0, LoudnessBlockSamplesMaxShortTerm: 0, ShortTermLoudness: 0.0, SampleRate: 0.0 } in Beyond, Excalibur, Kingston, { RmsStateShortTerm: { OutputBlock: { RootMeanSquares: null, MeanSquares: null, MaximumRootMeanSquares: null, SummedSquares: null, FinalChannelCount: 0, SampleCount: 0 }, OverflowAccumulationBlock: { SampleCounts: null, SummedSquares: null }, AccumulationBlocks: null, BlockSampleCount: 0 }, RmsStateMomentary: { OutputBlock: { RootMeanSquares: null, MeanSquares: null, MaximumRootMeanSquares: null, SummedSquares: null, FinalChannelCount: 0, SampleCount: 0 }, OverflowAccumulationBlock: { SampleCounts: null, SummedSquares: null }, AccumulationBlocks: null, BlockSampleCount: 0 }, Stage2FilterState: { ChannelHistory: null, Coefficients: { B3: 0.0, B4: 0.0, B2: 0.0, B0: 1.0, A2: 0.0, A4: 0.0, A3: 0.0, B1: 0.0, A1: 0.0 }, IsProcessing: false, IsOn: false }, Stage1FilterState: { ChannelHistory: null, Coefficients: { B3: 0.0, B4: 0.0, B2: 0.0, B0: 1.0, A2: 0.0, A4: 0.0, A3: 0.0, B1: 0.0, A1: 0.0 }, IsProcessing: false, IsOn: false }, HistoryBlocks: 0, MaximumShortTermLoudness: 0.0, BlockHistoryWriteIndex: 0, ShortTermLoudness: 0.0, SampleRate: 0.0, LoudnessBlockSamplesMaxMomentary: 0, LoudnessBlockSamplesMaxShortTerm: 0, IntegratedLoudness: 0.0, BlockHistoryCountMax: 0, OverlappedBlocksMomentary: 0, BlockHistoryCount: 0, IntegrationTime: 0.0, MaximumMomentaryLoudness: 0.0, SignalFormat: 0, MomentaryLoudness: 0.0, ChannelCountMax: 0 } in Morrison.<br/>
		/// </remarks>
		ILoudnessKernelState LoudnessState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignalFormat: 'AudioSignalFormat' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		AudioSignalFormat SignalFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemainingDecaySampleCount: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint RemainingDecaySampleCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntegrationTime: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float IntegrationTime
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
		/// ChannelCountMax: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint ChannelCountMax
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
		/// UpdateRate: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 10 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint UpdateRate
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
		/// ClampLoudness: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool ClampLoudness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousEnable: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool PreviousEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// Default: true in Beyond, Excalibur, Kingston, Morrison.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoudnessKernel: 'UInt64' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ulong LoudnessKernel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
