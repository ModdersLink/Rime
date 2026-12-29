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
	/// CameraViewInfo, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC26.<br/>
	/// </remarks>
	public interface ICameraViewInfo
	{
		/// <remarks>
		/// ViewProjMatrix: 'Mat4' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } in FC26.<br/>
		/// </remarks>
		IMat4 ViewProjMatrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in FC26.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Screen: 'Vec2' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0 } in FC26.<br/>
		/// </remarks>
		IVec2 Screen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
