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
	/// AmbientWaveSettings, declared in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
	/// </remarks>
	public interface IAmbientWaveSettings
	{
		/// <remarks>
		/// WindDistribution: 'SplineCurve' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { XValues0: { x: 0.0, y: 0.25, z: 0.5, w: 0.75 }, XValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues3: { x: 0.0, y: 1.0, z: 0.0, w: 0.0 }, GValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues3: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues4: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues5: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, SplineType: 5 } in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		ISplineCurve WindDistribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaveAmplitude: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 0.1 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float WaveAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindSpeed: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 15.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float WindSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindAngle: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 10.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float WindAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinWavelength: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 0.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float MinWavelength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LargeWaveReduction: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 8.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float LargeWaveReduction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamHalfLife: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 0.5 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float FoamHalfLife
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamThreshold: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 0.5 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float FoamThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamMaxValue: 'Float32' in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: 1.0 in Contact, DAI, Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		float FoamMaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
