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
	/// CompressorLimiterNodeState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICompressorLimiterNodeState
	{
		/// <remarks>
		/// KernelState: 'DrcKernelState' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { LookAheadDelayState: { TapInfo: null, DelayLineBuffers: 0, ChannelCount: 0, DelaySamplesMax: 0, WriteIndex: 0, IsProcessing: false, IsOn: false }, EnvelopeFollowerFilterHistory: null, GainSmootherFilterHistory: null, GainSmootherFilterCoefficients: { B0Release: 0.0, A1Attack: 0.0, B0Attack: 0.0, A1Release: 0.0 }, Threshold: 1000.0, LookAheadDelaySamples: 0, ReleaseSamples: -1, EnvelopeFollowerPole: 0.0, AttackSamples: -1, MakeupGain: 1.0, GainExponent: 0.0, GroupChannels: true } in Beyond, Excalibur, Kingston, Talladega, { LookAheadDelayState: { DelayLineBuffers: 0, TapInfo: null, ChannelCount: 0, DelaySamplesMax: 0, WriteIndex: 0, IsOn: false, IsProcessing: false }, EnvelopeFollowerFilterHistory: null, GainSmootherFilterHistory: null, GainSmootherFilterCoefficients: { B0Attack: 0.0, B0Release: 0.0, A1Release: 0.0, A1Attack: 0.0 }, ReleaseSamples: -1, MakeupGain: 1.0, AttackSamples: -1, Threshold: 1000.0, LookAheadDelaySamples: 0, GainExponent: 0.0, EnvelopeFollowerPole: 0.0, GroupChannels: true } in Morrison, { LookAheadDelayState: { ChannelBuffer: null, TapInfo: null, WriteIndex: 0, IsOn: false }, GainSmootherFilterHistory: null, EnvelopeFollowerFilterHistory: null, GainSmootherFilterCoefficients: { A1Attack: 0.0, B0Attack: 0.0, A1Release: 0.0, B0Release: 0.0 }, EnvelopeFollowerPole: 0.0, MakeupGain: 1.0, Threshold: 1000.0, LookAheadDelaySamples: 0, ReleaseSamples: -1, GainExponent: 0.0, AttackSamples: -1, GroupChannels: true } in PVZGW3, { LookAheadDelayState: { TapInfo: null, ChannelBuffer: null, WriteIndex: 0, IsOn: false }, GainSmootherFilterHistory: null, EnvelopeFollowerFilterHistory: null, GainSmootherFilterCoefficients: { B0Release: 0.0, B0Attack: 0.0, A1Release: 0.0, A1Attack: 0.0 }, ReleaseSamples: -1, Threshold: 1000.0, MakeupGain: 1.0, GainExponent: 0.0, EnvelopeFollowerPole: 0.0, LookAheadDelaySamples: 0, AttackSamples: -1, GroupChannels: true } in Roboto.<br/>
		/// </remarks>
		IDrcKernelState KernelState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignalFormat: 'AudioSignalFormat' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		AudioSignalFormat SignalFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadDelay: 'Float32' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 0.0 in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		float LookAheadDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ratio: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float Ratio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadMode: 'DrcLookAheadMode' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		DrcLookAheadMode LookAheadMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SidechainFormat: 'AudioSignalFormat' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		AudioSignalFormat SidechainFormat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MakeupGain: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Excalibur, Kingston, Morrison, Talladega, -1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float MakeupGain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReleaseTime: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float ReleaseTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackTime: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: -1.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float AttackTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadDelaySamplesMaximum: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		int LookAheadDelaySamplesMaximum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemainingDecaySampleCount: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		uint RemainingDecaySampleCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadDelaySamples: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, -1 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int LookAheadDelaySamples
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelMode: 'DrcChannelMode' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 1 in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		DrcChannelMode ChannelMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Threshold: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1000.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		float Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrcIsOn: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool DrcIsOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupChannels: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool GroupChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SidechainEnabled: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool SidechainEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadDelayEnabled: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		bool LookAheadDelayEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrcKernel: 'UInt64' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ulong DrcKernel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackTimeMaximum: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float AttackTimeMaximum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc0c6839c: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xc0c6839c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf81769fa: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xf81769fa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x255ab26f: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x255ab26f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MakeupGainInternal: 'Float32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 1.0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		float MakeupGainInternal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadDelayMode: 'DrcLookAheadDelayMode' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		DrcLookAheadDelayMode LookAheadDelayMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadDelayEnabledInternal: 'Boolean' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: false in PVZGW3, Roboto.<br/>
		/// </remarks>
		bool LookAheadDelayEnabledInternal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
