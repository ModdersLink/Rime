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
	/// DistanceMappedCubicBezierData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Genesis.<br/>
	/// </remarks>
	public interface IDistanceMappedCubicBezierData
	{
		/// <remarks>
		/// MatrixFormData: 'MatrixFormCubicBezierData' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { BaseData: { P0: { x: 0.0, y: 0.0, z: 0.0 }, P1: { x: 0.0, y: 0.0, z: 0.0 }, P2: { x: 0.0, y: 0.0, z: 0.0 }, P3: { x: 0.0, y: 0.0, z: 0.0 } }, Matrix: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } } in Genesis.<br/>
		/// </remarks>
		IMatrixFormCubicBezierData MatrixFormData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SegmentPoints: 'Vec3[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IVec3> SegmentPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SegmentEndTime: 'Float32[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<float> SegmentEndTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SegmentEndDistance: 'Float32[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<float> SegmentEndDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
