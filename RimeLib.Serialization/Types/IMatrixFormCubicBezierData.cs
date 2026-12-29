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
	/// MatrixFormCubicBezierData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Genesis.<br/>
	/// </remarks>
	public interface IMatrixFormCubicBezierData
	{
		/// <remarks>
		/// BaseData: 'BaseCubicBezierData' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { P0: { x: 0.0, y: 0.0, z: 0.0 }, P1: { x: 0.0, y: 0.0, z: 0.0 }, P2: { x: 0.0, y: 0.0, z: 0.0 }, P3: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis.<br/>
		/// </remarks>
		IBaseCubicBezierData BaseData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Matrix: 'Mat4' in Genesis.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis.<br/>
		/// Default: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } in Genesis.<br/>
		/// </remarks>
		IMat4 Matrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
