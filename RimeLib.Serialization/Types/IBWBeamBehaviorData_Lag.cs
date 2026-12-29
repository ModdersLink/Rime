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
	/// BWBeamBehaviorData_Lag, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// Default of BWBeamBehaviorData.MaximumRayCasts: 10 in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWBeamBehaviorData_Lag :
		IBWBeamBehaviorData
	{
		/// <remarks>
		/// StraightBeamLagSpeed: 'SplineCurve' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { XValues0: { x: 0.0, y: 0.25, z: 0.5, w: 0.75 }, XValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues3: { x: 0.0, y: 1.0, z: 0.0, w: 0.0 }, GValues5: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues4: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues3: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, SplineType: 5 } in Beyond, { XValues0: { x: 0.0, y: 0.25, z: 0.5, w: 0.75 }, XValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues3: { x: 0.0, y: 1.0, z: 0.0, w: 0.0 }, GValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues3: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues4: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues5: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, SplineType: 5 } in Contact, { GValues3: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues3: { x: 0.0, y: 1.0, z: 0.0, w: 0.0 }, YValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XValues0: { x: 0.0, y: 0.25, z: 0.5, w: 0.75 }, GValues5: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues4: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, SplineType: 5 } in Morrison.<br/>
		/// </remarks>
		ISplineCurve StraightBeamLagSpeed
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

		/// <remarks>
		/// StraightLineControlPointCount: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 100 in Contact.<br/>
		/// </remarks>
		uint StraightLineControlPointCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
