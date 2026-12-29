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
	/// GolfFlightInputs, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Talladega.<br/>
	/// </remarks>
	public interface IGolfFlightInputs
	{
		/// <remarks>
		/// WindFlightData: 'GolfBallWindFlightData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { WindVector: { x: 0.0, y: 0.0, z: 0.0 }, WindCoefficient: 1.4 } in Talladega.<br/>
		/// </remarks>
		IGolfBallWindFlightData WindFlightData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagnusFlightData: 'GolfBallMagnusFlightData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { DragCoefficientMultiplier: 0.025, LiftForce: 500.0, LiftCurveRatio: 1.0, SpinDecay: 0.9989 } in Talladega.<br/>
		/// </remarks>
		IGolfBallMagnusFlightData MagnusFlightData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirFlightData: 'GolfBallAirFlightData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Density: 1.2754, Viscosity: 1.983e-05 } in Talladega.<br/>
		/// </remarks>
		IGolfBallAirFlightData AirFlightData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
