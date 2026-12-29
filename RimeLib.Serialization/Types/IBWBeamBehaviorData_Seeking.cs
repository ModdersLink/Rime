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
	/// BWBeamBehaviorData_Seeking, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// Default of BWBeamBehaviorData.MaximumRayCasts: 8 in Beyond, Morrison, 100 in Contact.<br/>
	/// </remarks>
	public interface IBWBeamBehaviorData_Seeking :
		IBWBeamBehaviorData_StraightBeam
	{
		/// <remarks>
		/// LinearDistanceTraveledPerSimulationStepSquared: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0.0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float LinearDistanceTraveledPerSimulationStepSquared
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpiralRatio: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0.5 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float SpiralRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeamSimulationSpeed: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 14.0 in Beyond, Morrison.<br/>
		/// </remarks>
		float BeamSimulationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationTimePerTick: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0.03333 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float SimulationTimePerTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFromTargetToStopSimulatingSquared: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 1.0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float DistanceFromTargetToStopSimulatingSquared
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaunchRotationRatio: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: -1.0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float LaunchRotationRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumLaunchRotation: 'Float32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 20.0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		float MaximumLaunchRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicksPerSimulationStep: 'UInt8' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 1 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		byte TicksPerSimulationStep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileSimulationSpeed: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 14.0 in Contact.<br/>
		/// </remarks>
		float ProjectileSimulationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
