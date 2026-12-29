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
	/// AudioWheelLogicEntityData, declared in Casablanca, Kingston, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IAudioWheelLogicEntityData :
		IEntityData
	{
		/// <remarks>
		/// DeltaThresholdForHeavyImpact: 'Float32' in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float DeltaThresholdForHeavyImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaThresholdForLightImpact: 'Float32' in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.25 in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float DeltaThresholdForLightImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSurfaceWaveData: 'WheelSurfaceWaveData' in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Default: { EnterOneShot: null, SlowLoop: null, MediumLoop: null, FastLoop: null, WheelSpinLoop: null, DriftLoop: null, SurfaceAmplitude: 1.0 } in Casablanca, Tunguska, Walrus, { EnterOneShot: null, DriftLoop: null, FastLoop: null, SlowLoop: null, MediumLoop: null, WheelSpinLoop: null, SurfaceAmplitude: 1.0 } in Kingston.<br/>
		/// </remarks>
		IWheelSurfaceWaveData DefaultSurfaceWaveData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeOnSurfaceThreshold: 'Float32' in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Default: 0.15 in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float TimeOnSurfaceThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSpinningThreshold: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0.2 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float IsSpinningThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMovingThreshold: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float IsMovingThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingDistance: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 40.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float CullingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableImpactEventsOnCreation: 'Boolean' in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Default: true in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableImpactEventsOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputSurfaceLoops: 'Boolean' in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		bool OutputSurfaceLoops
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
