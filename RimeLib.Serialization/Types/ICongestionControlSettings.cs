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
	/// CongestionControlSettings, declared in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Havana, Tunguska, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ICongestionControlSettings
	{
		/// <remarks>
		/// LatencyMsMax: 'Float32' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 200.0 in Casablanca, Havana, Tunguska, Warsaw, 500.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float LatencyMsMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PacketLossMin: 'Float32' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.03 in Casablanca, Tunguska, 0.01 in Havana, Incom, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float PacketLossMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PacketLossMax: 'Float32' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.1 in Casablanca, Tunguska, 0.05 in Havana, Incom, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float PacketLossMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatencyIncrPercMax: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 0.2 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float LatencyIncrPercMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatencyIncrJitter: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 5.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float LatencyIncrJitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatencyIncrThreshold: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 50.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float LatencyIncrThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectionGradeGood: 'Float32' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.6 in Casablanca, Havana, Tunguska, Warsaw, 0.75 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ConnectionGradeGood
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectionGradeBad: 'Float32' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.4 in Casablanca, Havana, Tunguska, Warsaw, 0.5 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ConnectionGradeBad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreqDistScaleMax: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float FreqDistScaleMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdaptionStepCount: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 5.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float AdaptionStepCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFrequencyDivider: 'Int32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 3 in Casablanca, Tunguska.<br/>
		/// </remarks>
		int MaxFrequencyDivider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxBwUtilForIncrease: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 0.85 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MaxBwUtilForIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveFrequencyDividerBest: 'UInt32' in Casablanca, Havana, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska.<br/>
		/// Default: 2 in Casablanca, Havana, Tunguska.<br/>
		/// </remarks>
		uint MoveFrequencyDividerBest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveFrequencyDividerWorst: 'UInt32' in Casablanca, Havana, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska.<br/>
		/// Default: 5 in Casablanca, Havana, Tunguska.<br/>
		/// </remarks>
		uint MoveFrequencyDividerWorst
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Havana, Tunguska, Warsaw, false in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreqDistScaleHFMax: 'Float32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 3.0 in Havana, Warsaw.<br/>
		/// </remarks>
		float FreqDistScaleHFMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreqDistScaleBaseMax: 'Float32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 1.8 in Havana, Warsaw.<br/>
		/// </remarks>
		float FreqDistScaleBaseMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatencySampleCount: 'UInt32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 10 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint LatencySampleCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatencyMsMin: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 100.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float LatencyMsMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatencyIncrMsMin: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 10.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float LatencyIncrMsMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatencyIncrMsMax: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 50.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float LatencyIncrMsMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectionGradeBest: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.9 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float ConnectionGradeBest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreqChangeStepScale: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.2 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float FreqChangeStepScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreqDistScaleMin: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.4 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float FreqDistScaleMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreqDistBiasMax: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.2 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float FreqDistBiasMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
