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
	/// QuatTransformStruct, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IQuatTransformStruct
	{
		/// <remarks>
		/// TransAndScale: 'Vec4' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Casablanca, { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 TransAndScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotation: 'Quat' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Casablanca, { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IQuat Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
