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
	/// TurnSignalSegment, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface ITurnSignalSegment :
		IDataContainer
	{
		/// <remarks>
		/// SegmentId: 'Int32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: -1 in Excalibur, Roboto.<br/>
		/// </remarks>
		int SegmentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftTurnSignalOn: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool LeftTurnSignalOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightTurnSignalOn: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool RightTurnSignalOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spline: 'DistanceMappedCubicBezier' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { MatrixForm: { Matrix: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } }, T0: 0.0, T1: 0.0, T2: 0.0, T3: 0.0, T4: 0.0, T5: 0.0, T6: 0.0, T7: 0.0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IDistanceMappedCubicBezier Spline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
