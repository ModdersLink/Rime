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
	/// OdometerMECameraInputStrategyData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IOdometerMECameraInputStrategyData :
		IOdometerStrategyData
	{
		/// <remarks>
		/// ProportionalSpeedSpline: 'ProportionalSpeedSplineData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { PolynomalMax: 0.8, QuadraticCoefficient: 180.0, PolynomalDegree: 2.0 } in Contact.<br/>
		/// </remarks>
		IProportionalSpeedSplineData ProportionalSpeedSpline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearSpeedSpline: 'LinearSpeedSplineData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Acceleration: 2.0, MaximumSpeed: 1.0 } in Contact.<br/>
		/// </remarks>
		ILinearSpeedSplineData LinearSpeedSpline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecelerationInterpolator: 'ValueInterpolatorData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IValueInterpolatorData? DecelerationInterpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
