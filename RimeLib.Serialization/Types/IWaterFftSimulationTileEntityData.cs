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
	/// WaterFftSimulationTileEntityData, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// </remarks>
	public interface IWaterFftSimulationTileEntityData :
		IWaterSimulationEntityData
	{
		/// <remarks>
		/// WindDistribution: 'SplineCurve' in Tunguska.<br/>
		/// Flags: Blittable in Tunguska.<br/>
		/// Default: { XValues0: { x: 0.0, y: 0.25, z: 0.5, w: 0.75 }, XValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues3: { x: 0.0, y: 1.0, z: 0.0, w: 0.0 }, GValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues3: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues4: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues5: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, SplineType: 5 } in Tunguska.<br/>
		/// </remarks>
		ISplineCurve WindDistribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Resolution: 'PlatformScalableInt' in Tunguska.<br/>
		/// Flags: Blittable in Tunguska.<br/>
		/// Default: { Default: 64, Xenon: 32, Ps3: 32, Gen4a: 64, Gen4b: 64, Android: 32, iOS: 32, OSX: 64, Linux: 64 } in Tunguska.<br/>
		/// </remarks>
		IPlatformScalableInt Resolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileDimension: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 64.0 in Tunguska.<br/>
		/// </remarks>
		float TileDimension
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Choppiness: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 1.0 in Tunguska.<br/>
		/// </remarks>
		float Choppiness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaveAmplitude: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.1 in Tunguska.<br/>
		/// </remarks>
		float WaveAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindSpeed: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 10.0 in Tunguska.<br/>
		/// </remarks>
		float WindSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindAngle: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 10.0 in Tunguska.<br/>
		/// </remarks>
		float WindAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LowPassFilter: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 1.0 in Tunguska.<br/>
		/// </remarks>
		float LowPassFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighPassFilter: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.0 in Tunguska.<br/>
		/// </remarks>
		float HighPassFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamHalfLife: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.5 in Tunguska.<br/>
		/// </remarks>
		float FoamHalfLife
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamThreshold: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.5 in Tunguska.<br/>
		/// </remarks>
		float FoamThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamMaxValue: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 1.0 in Tunguska.<br/>
		/// </remarks>
		float FoamMaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsSimulationEnabled: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: false in Tunguska.<br/>
		/// </remarks>
		bool PhysicsSimulationEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFoam: 'Boolean' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: true in Tunguska.<br/>
		/// </remarks>
		bool EnableFoam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
