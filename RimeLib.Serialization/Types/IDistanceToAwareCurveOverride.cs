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
	/// DistanceToAwareCurveOverride, declared in Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IDistanceToAwareCurveOverride :
		IDataContainer
	{
		/// <remarks>
		/// DistanceToAwareTimeCurveCentral: 'TinyPiecewiseLinearCurve' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ITinyPiecewiseLinearCurve DistanceToAwareTimeCurveCentral
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToAwareTimeCurvePeripheral: 'TinyPiecewiseLinearCurve' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 } in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ITinyPiecewiseLinearCurve DistanceToAwareTimeCurvePeripheral
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
