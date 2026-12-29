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
	/// SinWave, declared in DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in DAI, Morrison.<br/>
	/// </remarks>
	public interface ISinWave
	{
		/// <summary>
		/// The type of SinWave.Seed, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from DAI.<br/>
		/// uint: 'UInt32' from Morrison.<br/>
		/// </remarks>
		public union SeedUnion(int, uint);

		/// <remarks>
		/// TaperCoefficients: 'Vec4' in DAI, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in DAI, Morrison.<br/>
		/// </remarks>
		IVec4 TaperCoefficients
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Axis: 'TiledVisualEffectAxis' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 0 in DAI, Morrison.<br/>
		/// </remarks>
		TiledVisualEffectAxis Axis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinMagnitude: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 1.0 in DAI, Morrison.<br/>
		/// </remarks>
		float MinMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxMagnitude: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 1.0 in DAI, Morrison.<br/>
		/// </remarks>
		float MaxMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTemporalFrequency: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 3.0 in DAI, Morrison.<br/>
		/// </remarks>
		float MinTemporalFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTemporalFrequency: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 3.0 in DAI, Morrison.<br/>
		/// </remarks>
		float MaxTemporalFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPhaseOffset: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 0.0 in DAI, Morrison.<br/>
		/// </remarks>
		float MinPhaseOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPhaseOffset: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 1.0 in DAI, Morrison.<br/>
		/// </remarks>
		float MaxPhaseOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomizationOverTime: 'TiledVisualEffectRandomizationOverTimeMode' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 0 in DAI, Morrison.<br/>
		/// </remarks>
		TiledVisualEffectRandomizationOverTimeMode RandomizationOverTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRandomizationPeriod: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 1.0 in DAI, Morrison.<br/>
		/// </remarks>
		float MinRandomizationPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRandomizationPeriod: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 1.0 in DAI, Morrison.<br/>
		/// </remarks>
		float MaxRandomizationPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSpatialFrequency: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 1.0 in DAI, Morrison.<br/>
		/// </remarks>
		float MinSpatialFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpatialFrequency: 'Float32' in DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 1.0 in DAI, Morrison.<br/>
		/// </remarks>
		float MaxSpatialFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Seed: 'Int32' in DAI, 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Morrison.<br/>
		/// Default: 0 in DAI, Morrison.<br/>
		/// </remarks>
		SeedUnion Seed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
