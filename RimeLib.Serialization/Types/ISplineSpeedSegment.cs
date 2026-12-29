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
	/// SplineSpeedSegment, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface ISplineSpeedSegment :
		IDataContainer
	{
		/// <summary>
		/// The type of SplineSpeedSegment.Spline, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDistanceMappedCubicBezier: 'DistanceMappedCubicBezier' from Excalibur, Roboto.<br/>
		/// IDistanceMappedCubicBezierData: 'DistanceMappedCubicBezierData' from Genesis.<br/>
		/// </remarks>
		public union SplineUnion(IDistanceMappedCubicBezier, IDistanceMappedCubicBezierData);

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
		/// DesiredSpeed: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float DesiredSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spline: 'DistanceMappedCubicBezier' in Excalibur, Roboto, 'DistanceMappedCubicBezierData' in Genesis.<br/>
		/// Flags: Blittable in Excalibur, none in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { MatrixForm: { Matrix: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } }, T0: 0.0, T1: 0.0, T2: 0.0, T3: 0.0, T4: 0.0, T5: 0.0, T6: 0.0, T7: 0.0 } in Excalibur, Roboto, { MatrixFormData: { BaseData: { P0: { x: 0.0, y: 0.0, z: 0.0 }, P1: { x: 0.0, y: 0.0, z: 0.0 }, P2: { x: 0.0, y: 0.0, z: 0.0 }, P3: { x: 0.0, y: 0.0, z: 0.0 } }, Matrix: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } }, SegmentPoints: null, SegmentEndTime: null, SegmentEndDistance: null } in Genesis.<br/>
		/// </remarks>
		SplineUnion Spline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredHandBrake: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float DesiredHandBrake
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredThrottle: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float DesiredThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredBrake: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float DesiredBrake
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredUseNos: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool DesiredUseNos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
